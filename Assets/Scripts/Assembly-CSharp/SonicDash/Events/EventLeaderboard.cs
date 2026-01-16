using System;
using System.Collections.Generic;
using CTNetTypes;
using Hardlight.Localisation;
using SonicDash.Constants;
using UnityEngine;

namespace SonicDash.Events
{
	public class EventLeaderboard
	{
		private static string SaveProperty_EventLeaderboardSize = "Event_LeaderboardSize";

		private static string SaveProperty_EventLeaderboardPlayerId = "Event_LeaderboardPlayerId";

		private static string SaveProperty_EventLeaderboardPlayerName = "Event_LeaderboardName";

		private static string SaveProperty_EventLeaderboardPlayerScore = "Event_LeaderboardScore";

		private static string SaveProperty_EventLeaderboardPlayerRank = "Event_LeaderboardRank";

		private static string SaveProperty_EventLeaderboardPlayerPlayerData1 = "Event_LeaderboardPlayerData1";

		private static string SaveProperty_EventLeaderboardPlayerPlayerData2 = "Event_LeaderboardPlayerData2";

		private static string SaveProperty_EventLeaderboardRankUp = "Event_LeaderboardRankUp";

		private static string SaveProperty_EventLeaderboardEntryType = "Event_LeaderboardEntryType";

		private static string SaveProperty_EventLeaderboardRequestStatus = "Event_LeaderboardRequestStatus";

		private List<EventLeaderboardScore> m_leaderboard;

		private int m_promotionRank = 4;

		public void CreateFromServerData(EventLeaderboardEntry[] entries, int rankUpThreshold)
		{
			if (entries != null && entries.Length > 0)
			{
				m_leaderboard = new List<EventLeaderboardScore>();
				foreach (EventLeaderboardEntry serverEntry in entries)
				{
					EventLeaderboardScore eventLeaderboardScore = m_leaderboard.Find((EventLeaderboardScore x) => x.PlayerId == serverEntry.PlayerId);
					if (eventLeaderboardScore == null)
					{
						EventLeaderboardScore item = new EventLeaderboardScore(serverEntry);
						m_leaderboard.Add(item);
					}
					else
					{
						eventLeaderboardScore.Score = Math.Max(eventLeaderboardScore.Score, (int)serverEntry.Score);
					}
				}
				m_promotionRank = rankUpThreshold;
				m_leaderboard.Sort(SortLeaderboard);
			}
			else
			{
				m_leaderboard = null;
			}
		}

		public void CreateFromFriendLeaderboardResponse(GetFriendLeaderboardResponse response)
		{
			m_leaderboard = new List<EventLeaderboardScore>();
			if (response != null && response.Entries.Length > 0)
			{
				for (int i = 0; i < response.Entries.Length; i++)
				{
					EventLeaderboardEntry serverEntry = response.Entries[i];
					EventLeaderboardScore eventLeaderboardScore = m_leaderboard.Find((EventLeaderboardScore x) => x.PlayerId == serverEntry.PlayerId);
					if (eventLeaderboardScore == null)
					{
						EventLeaderboardScore item = new EventLeaderboardScore(serverEntry);
						m_leaderboard.Add(item);
					}
					else
					{
						eventLeaderboardScore.Score = Math.Max(eventLeaderboardScore.Score, (int)serverEntry.Score);
					}
				}
			}
			m_leaderboard.AddRange(MonoSingleton<FakeFriendsInfo>.Instance.GetFakeFriendsScores());
			m_leaderboard.AddRange(MonoSingleton<FriendRequestManager>.Instance.GetRequestsScoresForLeaderboard());
			m_leaderboard.Sort(SortLeaderboard);
		}

		public void LocalRefresh()
		{
			for (int num = m_leaderboard.Count - 1; num >= 0; num--)
			{
				if (m_leaderboard[num].EntryType != EventLeaderboardScore.LeaderboardEntryType.Friend && m_leaderboard[num].EntryType != EventLeaderboardScore.LeaderboardEntryType.Player)
				{
					m_leaderboard.RemoveAt(num);
				}
			}
			m_leaderboard.AddRange(MonoSingleton<FakeFriendsInfo>.Instance.GetFakeFriendsScores());
			m_leaderboard.AddRange(MonoSingleton<FriendRequestManager>.Instance.GetRequestsScoresForLeaderboard());
			m_leaderboard.Sort(SortLeaderboard);
		}

		public void UpdateScore(long playerId, long newScore, string playerName = null)
		{
			if (m_leaderboard == null)
			{
				m_leaderboard = new List<EventLeaderboardScore>();
			}
			EventLeaderboardScore eventLeaderboardScore = m_leaderboard.Find((EventLeaderboardScore x) => x.PlayerId == playerId);
			if (eventLeaderboardScore == null)
			{
				EventLeaderboardEntry eventLeaderboardEntry = new EventLeaderboardEntry();
				eventLeaderboardEntry.Score = newScore;
				eventLeaderboardEntry.PlayerId = playerId;
				eventLeaderboardEntry.Name = playerName;
				EventLeaderboardScore item = new EventLeaderboardScore(eventLeaderboardEntry);
				m_leaderboard.Add(item);
			}
			else
			{
				eventLeaderboardScore.Score = Math.Max(newScore, eventLeaderboardScore.Score);
			}
			m_leaderboard.Sort(SortLeaderboard);
		}

		public void UpdateEntryTypeAndStatus(long playerId, EventLeaderboardScore.LeaderboardEntryType type, FriendRequestManager.RequestStatus status)
		{
			if (m_leaderboard == null)
			{
				m_leaderboard = new List<EventLeaderboardScore>();
			}
			EventLeaderboardScore eventLeaderboardScore = m_leaderboard.Find((EventLeaderboardScore x) => x.PlayerId == playerId);
			if (eventLeaderboardScore != null)
			{
				eventLeaderboardScore.UpdateEntryTypeAndStatus(type, status);
			}
			m_leaderboard.Sort(SortLeaderboard);
		}

		public void UpdateRank(long playerId, int newRank)
		{
			if (m_leaderboard == null)
			{
				m_leaderboard = new List<EventLeaderboardScore>();
			}
			EventLeaderboardScore eventLeaderboardScore = m_leaderboard.Find((EventLeaderboardScore x) => x.PlayerId == playerId);
			if (eventLeaderboardScore != null)
			{
				eventLeaderboardScore.Rank = newRank;
			}
			m_leaderboard.Sort(SortLeaderboard);
		}

		public void UpdatePlayerData(long playerId, long playerData1, long playerData2)
		{
			if (m_leaderboard == null)
			{
				m_leaderboard = new List<EventLeaderboardScore>();
			}
			EventLeaderboardScore eventLeaderboardScore = m_leaderboard.Find((EventLeaderboardScore x) => x.PlayerId == playerId);
			if (eventLeaderboardScore != null)
			{
				eventLeaderboardScore.UpdatePlayerData(playerData1, playerData2);
			}
		}

		public void RemoveEntry(int index)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				m_leaderboard.RemoveAt(index);
			}
		}

		public void Sort(bool sortByRank)
		{
			if (sortByRank)
			{
				m_leaderboard.Sort(SortLeaderboardOnRank);
			}
			else
			{
				m_leaderboard.Sort(SortLeaderboard);
			}
		}

		public int GetRanking(long playerId)
		{
			int num = m_leaderboard.FindIndex((EventLeaderboardScore x) => x.PlayerId == playerId);
			return num + 1;
		}

		public int GetNumEntries()
		{
			if (m_leaderboard == null)
			{
				return 0;
			}
			return m_leaderboard.Count;
		}

		public int GetNumEntriesSafe()
		{
			if (m_leaderboard != null)
			{
				return m_leaderboard.Count;
			}
			return -1;
		}

		public EventLeaderboardScore.LeaderboardEntryType GetEntryType(int index)
		{
			if (m_leaderboard != null)
			{
				return m_leaderboard[index].EntryType;
			}
			return EventLeaderboardScore.LeaderboardEntryType.Player;
		}

		public FriendRequestManager.RequestStatus? GetEntryRequestStatus(int index)
		{
			if (m_leaderboard[index].EntryType != EventLeaderboardScore.LeaderboardEntryType.Request)
			{
				return null;
			}
			return m_leaderboard[index].RequestStatus;
		}

		public void RemoveRequest(int index)
		{
			if (m_leaderboard[index].EntryType == EventLeaderboardScore.LeaderboardEntryType.Request)
			{
				m_leaderboard[index].RemoveRequest();
			}
		}

		public string GetUserName(int index)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				if (m_leaderboard[index].PlayerId == ServerDispatch.SafeLocalPlayerID)
				{
					SLSocialUser me = SLPluginSocial.Me;
					if (me == null)
					{
						string customName = ServerDispatch.CustomName;
						if (customName != "-")
						{
							return customName;
						}
						return HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_YOUR_SCORE);
					}
					return me.name;
				}
				string friendName = ServerDispatch.FriendsDispatch.GetFriendName(m_leaderboard[index].PlayerId);
				if (!friendName.Equals(string.Empty))
				{
					return friendName;
				}
				if (!string.IsNullOrEmpty(m_leaderboard[index].Name) && m_leaderboard[index].Name != "-")
				{
					return m_leaderboard[index].Name;
				}
				return ServerDispatch.FriendsDispatch.GetFakeNameFor(m_leaderboard[index].PlayerId);
			}
			return null;
		}

		public Texture2D GetUserImage(int index)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				Texture2D activeFriendsPicture = ServerDispatch.FriendsDispatch.GetActiveFriendsPicture(m_leaderboard[index].PlayerId);
				if ((bool)activeFriendsPicture)
				{
					return activeFriendsPicture;
				}
			}
			return null;
		}

		public int GetPromotionRank()
		{
			return m_promotionRank;
		}

		public long GetUserScore(int index)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				return m_leaderboard[index].Score;
			}
			return -1L;
		}

		public int GetUserXP(int index)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				return m_leaderboard[index].GetXPLevel(index);
			}
			return -1;
		}

		public long GetPlayerId(int index)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				return m_leaderboard[index].PlayerId;
			}
			return -1L;
		}

		public bool IsUserVip(int index)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				return m_leaderboard[index].Vip;
			}
			return false;
		}

		public int GetUserRank(int index)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				return m_leaderboard[index].Rank;
			}
			return -1;
		}

		public CharacterDefines.Type GetCharacter(int index, int slot)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				return m_leaderboard[index].GetCharacter(slot);
			}
			return CharacterDefines.Type.None;
		}

		public int GetSprite(int index, int slot)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				return m_leaderboard[index].GetSprite(slot);
			}
			return -1;
		}

		public int GetSpriteLevel(int index, int slot)
		{
			if (index >= 0 && index < m_leaderboard.Count)
			{
				return m_leaderboard[index].GetSpriteLevel(slot);
			}
			return -1;
		}

		public EventLeaderboardScore[] GetLeaderboardScoresAboveId(long playerId)
		{
			if (m_leaderboard == null || m_leaderboard.Count == 0)
			{
				return null;
			}
			int num = m_leaderboard.FindIndex((EventLeaderboardScore x) => x.PlayerId == playerId);
			if (num == -1)
			{
				return null;
			}
			int num2 = num;
			if (num2 == 0)
			{
				return null;
			}
			EventLeaderboardScore[] array = new EventLeaderboardScore[num2];
			m_leaderboard.CopyTo(0, array, 0, num2);
			return array;
		}

		public EventLeaderboardScore[] GetLeaderboardScoresBelowId(long playerId)
		{
			if (m_leaderboard == null || m_leaderboard.Count == 0)
			{
				return null;
			}
			int num = m_leaderboard.FindIndex((EventLeaderboardScore x) => x.PlayerId == playerId);
			if (num == -1)
			{
				return null;
			}
			int num2 = m_leaderboard.Count - num - 1;
			if (num2 <= 0)
			{
				return null;
			}
			EventLeaderboardScore[] array = new EventLeaderboardScore[num2];
			m_leaderboard.CopyTo(num + 1, array, 0, num2);
			return array;
		}

		public int GetNextLeaderboardScoreAboveScoreIndex(long score)
		{
			int result = -1;
			if (m_leaderboard == null || m_leaderboard.Count == 0)
			{
				return result;
			}
			for (int i = 0; i < m_leaderboard.Count; i++)
			{
				if (m_leaderboard[i].Score < score)
				{
					return result;
				}
				result = i;
			}
			return result;
		}

		public static void OnPropertyStoreSave(EventLeaderboard newLeaderboard, HLPropertyList propertyList, string eventName)
		{
			if (newLeaderboard != null && newLeaderboard.m_leaderboard != null)
			{
				propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardSize, newLeaderboard.m_leaderboard.Count);
				for (int i = 0; i < newLeaderboard.m_leaderboard.Count; i++)
				{
					EventLeaderboardScore eventLeaderboardScore = newLeaderboard.m_leaderboard[i];
					if (eventLeaderboardScore != null)
					{
						propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardPlayerId + i, eventLeaderboardScore.PlayerId);
						propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardPlayerName + i, eventLeaderboardScore.Name);
						propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardPlayerScore + i, eventLeaderboardScore.Score);
						propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardPlayerRank + i, eventLeaderboardScore.Rank);
						propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardPlayerPlayerData1 + i, eventLeaderboardScore.PlayerData1);
						propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardPlayerPlayerData2 + i, eventLeaderboardScore.PlayerData2);
						propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardEntryType + i, (int)eventLeaderboardScore.EntryType);
						propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardRequestStatus + i, (int)eventLeaderboardScore.RequestStatus);
					}
				}
				propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardRankUp, newLeaderboard.m_promotionRank);
			}
			else
			{
				propertyList.AddProperty(eventName + SaveProperty_EventLeaderboardSize, 0);
			}
		}

		public static EventLeaderboard OnPropertyStoreLoad(HLPropertyList propertyList, string eventName)
		{
			EventLeaderboard eventLeaderboard = null;
			if (propertyList.PropertyValid(eventName + SaveProperty_EventLeaderboardSize))
			{
				int num = 0;
				num = propertyList.AsInt(eventName + SaveProperty_EventLeaderboardSize);
				if (num > 0)
				{
					eventLeaderboard = new EventLeaderboard();
					for (int i = 0; i < num; i++)
					{
						long playerId = 0L;
						long newScore = 0L;
						string playerName = null;
						EventLeaderboardScore.LeaderboardEntryType type = EventLeaderboardScore.LeaderboardEntryType.Friend;
						FriendRequestManager.RequestStatus status = FriendRequestManager.RequestStatus.Pending;
						if (propertyList.PropertyValid(eventName + SaveProperty_EventLeaderboardPlayerId + i))
						{
							playerId = propertyList.AsLong(eventName + SaveProperty_EventLeaderboardPlayerId + i);
						}
						if (propertyList.PropertyValid(eventName + SaveProperty_EventLeaderboardPlayerName + i))
						{
							playerName = propertyList.AsString(eventName + SaveProperty_EventLeaderboardPlayerName + i);
						}
						if (propertyList.PropertyValid(eventName + SaveProperty_EventLeaderboardPlayerScore + i))
						{
							newScore = propertyList.AsLong(eventName + SaveProperty_EventLeaderboardPlayerScore + i);
						}
						if (propertyList.PropertyValid(eventName + SaveProperty_EventLeaderboardEntryType + i))
						{
							type = (EventLeaderboardScore.LeaderboardEntryType)propertyList.AsInt(eventName + SaveProperty_EventLeaderboardEntryType + i);
						}
						if (propertyList.PropertyValid(eventName + SaveProperty_EventLeaderboardRequestStatus + i))
						{
							status = (FriendRequestManager.RequestStatus)propertyList.AsInt(eventName + SaveProperty_EventLeaderboardRequestStatus + i);
						}
						eventLeaderboard.UpdateScore(playerId, newScore, playerName);
						eventLeaderboard.UpdateEntryTypeAndStatus(playerId, type, status);
						int newRank = 0;
						if (propertyList.PropertyValid(eventName + SaveProperty_EventLeaderboardPlayerRank + i))
						{
							newRank = propertyList.AsInt(eventName + SaveProperty_EventLeaderboardPlayerRank + i);
						}
						eventLeaderboard.UpdateRank(playerId, newRank);
						long playerData = 0L;
						long playerData2 = 0L;
						if (propertyList.PropertyValid(eventName + SaveProperty_EventLeaderboardPlayerPlayerData1 + i))
						{
							playerData = propertyList.AsLong(eventName + SaveProperty_EventLeaderboardPlayerScore + i);
						}
						if (propertyList.PropertyValid(eventName + SaveProperty_EventLeaderboardPlayerPlayerData2 + i))
						{
							playerData2 = propertyList.AsLong(eventName + SaveProperty_EventLeaderboardPlayerScore + i);
						}
						eventLeaderboard.UpdatePlayerData(playerId, playerData, playerData2);
					}
				}
			}
			if (eventLeaderboard != null && propertyList.PropertyValid(eventName + SaveProperty_EventLeaderboardRankUp))
			{
				eventLeaderboard.m_promotionRank = propertyList.AsInt(eventName + SaveProperty_EventLeaderboardRankUp);
			}
			return eventLeaderboard;
		}

		private int SortLeaderboard(EventLeaderboardScore scoreA, EventLeaderboardScore scoreB)
		{
			if (scoreA.Score < scoreB.Score)
			{
				return 1;
			}
			if (scoreB.Score < scoreA.Score)
			{
				return -1;
			}
			if (!string.IsNullOrEmpty(scoreA.Name) && !string.IsNullOrEmpty(scoreB.Name))
			{
				return scoreA.Name.CompareTo(scoreB.Name);
			}
			return 0;
		}

		private int SortLeaderboardOnRank(EventLeaderboardScore scoreA, EventLeaderboardScore scoreB)
		{
			if (scoreA.Rank < scoreB.Rank)
			{
				return 1;
			}
			if (scoreB.Rank < scoreA.Rank)
			{
				return -1;
			}
			if (scoreA.Score < scoreB.Score)
			{
				return 1;
			}
			if (scoreB.Score < scoreA.Score)
			{
				return -1;
			}
			if (!string.IsNullOrEmpty(scoreA.Name) && !string.IsNullOrEmpty(scoreB.Name))
			{
				return scoreA.Name.CompareTo(scoreB.Name);
			}
			return 0;
		}
	}
}
