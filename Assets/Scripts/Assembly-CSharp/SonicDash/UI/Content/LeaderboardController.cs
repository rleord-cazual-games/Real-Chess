using System;
using System.Collections.Generic;
using CTNetTypes;
using Hardlight.Localisation;
using SonicDash.Events;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class LeaderboardController : MonoSingleton<LeaderboardController>
	{
		private EventLeaderboard m_scoreLeaderboard = new EventLeaderboard();

		private DateTime m_lastFetch;

		private static string SaveProperty_LeaderboardsMenu_Leaderboard = "LeaderboardsMenu_Leaderboard";

		public EventLeaderboard ScoreLeaderboard
		{
			get
			{
				return m_scoreLeaderboard;
			}
		}

		public void RequestFetchFriendsLeaderboard(float waitTime)
		{
			TryToFetchFriendsLeaderboard(waitTime);
		}

		public void LocalRefresh()
		{
			m_scoreLeaderboard.LocalRefresh();
		}

		public static void LoadRankIcon(Image theIcon, int leagueRank)
		{
			if (leagueRank < 0)
			{
				leagueRank = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank;
			}
			if (leagueRank >= 0)
			{
				if (leagueRank >= EventsController.MaxRankIcons)
				{
					leagueRank = EventsController.MaxRankIcons - 1;
				}
				theIcon.sprite = MonoSingleton<EventsController>.Instance.m_rankDisplayData[leagueRank].m_sprite;
			}
		}

		public void AddLocalScore()
		{
			m_scoreLeaderboard.UpdateScore(ServerDispatch.SafeLocalPlayerID, PlayerState.Instance.BestScore, ServerDispatch.CustomName);
			m_scoreLeaderboard.UpdateRank(ServerDispatch.SafeLocalPlayerID, MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank);
			m_scoreLeaderboard.UpdatePlayerData(ServerDispatch.SafeLocalPlayerID, PlayerState.Instance.BestScoreSnapShotPlayerData1, PlayerState.Instance.BestScoreSnapShotPlayerData2);
			m_scoreLeaderboard.UpdateEntryTypeAndStatus(ServerDispatch.SafeLocalPlayerID, EventLeaderboardScore.LeaderboardEntryType.Player, FriendRequestManager.RequestStatus.Pending);
			m_scoreLeaderboard.Sort(false);
		}

		protected override void Awake()
		{
			base.Awake();
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("FriendLeaderboardResponse", this);
			HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
			HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
		}

		private void Event_StartRunning()
		{
			TryToFetchFriendsLeaderboard(0f);
		}

		private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
		{
			EventLeaderboard.OnPropertyStoreSave(m_scoreLeaderboard, propertyList, SaveProperty_LeaderboardsMenu_Leaderboard);
		}

		private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
		{
			m_scoreLeaderboard = EventLeaderboard.OnPropertyStoreLoad(propertyList, SaveProperty_LeaderboardsMenu_Leaderboard);
			if (m_scoreLeaderboard == null)
			{
				m_scoreLeaderboard = new EventLeaderboard();
			}
		}

		private void TryToFetchFriendsLeaderboard(float minTime)
		{
			bool flag = false;
			if (m_lastFetch.CompareTo(DateTime.MinValue) == 0)
			{
				flag = true;
			}
			else
			{
				float num = (float)DateTime.Now.Subtract(m_lastFetch).TotalSeconds;
				if (num > minTime)
				{
					flag = true;
				}
			}
			if (flag)
			{
				m_lastFetch = DateTime.Now;
				MonoSingleton<ServerDispatch>.Instance.FetchFriendsLeaderboard();
			}
		}

		private void Event_FriendLeaderboardResponse(GetFriendLeaderboardResponse response)
		{
			EventLeaderboardScore[] leaderboardScoresAboveId = m_scoreLeaderboard.GetLeaderboardScoresAboveId(ServerDispatch.SafeLocalPlayerID);
			m_scoreLeaderboard.CreateFromFriendLeaderboardResponse(response);
			AddLocalScore();
			EventLeaderboardScore[] leaderboardScoresBelowId = m_scoreLeaderboard.GetLeaderboardScoresBelowId(ServerDispatch.SafeLocalPlayerID);
			if (leaderboardScoresAboveId == null || leaderboardScoresBelowId == null)
			{
				return;
			}
			long[] notifyIds = new long[leaderboardScoresAboveId.Length];
			int num = 0;
			for (int i = 0; i < leaderboardScoresAboveId.Length; i++)
			{
				long oldScorePlayerId = leaderboardScoresAboveId[i].PlayerId;
				if (Array.Exists(leaderboardScoresBelowId, (EventLeaderboardScore newScore) => newScore.PlayerId == oldScorePlayerId))
				{
					notifyIds[num] = oldScorePlayerId;
					num++;
				}
			}
			if (num <= 0)
			{
				return;
			}
			List<PostNotificationMessage> notificationList = new List<PostNotificationMessage>();
			ServerDispatch.FriendsDispatch.SplitFriendsIntoSocialGroups(notifyIds, delegate(SLSocialNetworkType type, long[] ids)
			{
				PostNotificationMessage postNotificationMessage = new PostNotificationMessage();
				SLSocialUser sLSocialUser = SLPluginSocial.LocalUser(type);
				if (sLSocialUser != null)
				{
					postNotificationMessage.Message = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.NOTIFICATION_FRIEND_LEADERBOARD_OVERTAKE), sLSocialUser.name);
				}
				else
				{
					postNotificationMessage.Message = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.NOTIFICATION_FRIEND_LEADERBOARD_OVERTAKE), ServerDispatch.CustomName);
				}
				postNotificationMessage.RecipientIds = notifyIds;
				notificationList.Add(postNotificationMessage);
			});
			PostNotificationMessage[] messages = notificationList.ToArray();
			MonoSingleton<ServerDispatch>.Instance.DoPostNotification(messages, null);
		}
	}
}
