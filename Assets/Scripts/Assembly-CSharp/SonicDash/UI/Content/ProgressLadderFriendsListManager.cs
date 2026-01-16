using System.Collections.Generic;
using CTNetTypes;
using SonicDash.Events;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class ProgressLadderFriendsListManager : MonoSingleton<ProgressLadderFriendsListManager>
	{
		private class FriendsPerLevel
		{
			public int m_levelNumber;

			public int m_friendsCount;

			public FriendsPerLevel(int level, int count)
			{
				m_levelNumber = level;
				m_friendsCount = count;
			}
		}

		private List<FriendsPerLevel> m_friendsPerLevel;

		[SerializeField]
		private int m_maxFriendsPerLevel = 4;

		[SerializeField]
		private GameObject m_friendListItemPrefab;

		[SerializeField]
		private GameObject m_playerItemPrefab;

		[SerializeField]
		private ProgressLadder m_progressLadder;

		private List<ProgressLadderFriendItem> m_friendsList;

		private List<GameObject> m_instancedPrefabs;

		private ProgressLadderFriendItem m_myself;

		private int m_myselfIndex;

		private EventLeaderboard m_scoreLeaderboard = new EventLeaderboard();

		private static string SaveProperty_LeaderboardsMenu_Leaderboard = "LeaderboardsMenu_Leaderboard";

		private static long m_currentPlayerID;

		private void Start()
		{
			m_friendsList = new List<ProgressLadderFriendItem>();
			m_instancedPrefabs = new List<GameObject>();
			m_friendsPerLevel = new List<FriendsPerLevel>();
		}

		protected override void Awake()
		{
			base.Awake();
			HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
			HLEventDispatch.RegisterInterest("FriendLeaderboardResponse", this);
			m_currentPlayerID = ServerDispatch.SafeLocalPlayerID;
		}

		public static void UpdateFriendsList()
		{
			MonoSingleton<ProgressLadderFriendsListManager>.Instance.UpdatePlayerPositionOnLadder();
		}

		public void DevPrintValues()
		{
			int numEntriesSafe = m_scoreLeaderboard.GetNumEntriesSafe();
			for (int i = 0; i < numEntriesSafe; i++)
			{
			}
		}

		public void PopulatePlayerItem()
		{
			m_currentPlayerID = ServerDispatch.SafeLocalPlayerID;
			int numEntriesSafe = m_scoreLeaderboard.GetNumEntriesSafe();
			bool flag = false;
			for (int i = 0; i < numEntriesSafe; i++)
			{
				if (flag)
				{
					break;
				}
				if (m_scoreLeaderboard.GetPlayerId(i) == m_currentPlayerID)
				{
					flag = true;
					GameObject gameObject = Object.Instantiate(m_playerItemPrefab);
					m_myself = gameObject.GetComponent<ProgressLadderFriendItem>();
					m_myselfIndex = i;
					m_myself.XP = PlayerState.Instance.ProgressLadderAnimatedXPAmount;
					int level = 0;
					ProgressLadderDisplayItem displayItemForXP = m_progressLadder.GetDisplayItemForXP(m_myself.XP, out level);
					ProgressLadderDisplayItem displayItemForLevel = m_progressLadder.GetDisplayItemForLevel(level + 1);
					Vector3 positionOnDisplayItemForXP = displayItemForXP.GetPositionOnDisplayItemForXP(m_myself.XP);
					positionOnDisplayItemForXP.y -= displayItemForXP.m_rectTranform.rect.height;
					GameObject friendsContainer = displayItemForLevel.GetFriendsContainer();
					if (friendsContainer != null)
					{
						m_myself.ChangeParent(friendsContainer);
						m_myself.SetPositionRelativeToParent(positionOnDisplayItemForXP);
						m_myself.SetUserLabel(m_scoreLeaderboard.GetUserName(i));
						m_myself.UserImage = m_scoreLeaderboard.GetUserImage(i);
					}
					else
					{
						Object.Destroy(gameObject);
					}
				}
			}
			if (m_scoreLeaderboard != null && flag)
			{
				m_scoreLeaderboard.RemoveEntry(m_myselfIndex);
			}
		}

		public void PopulateFriendsList()
		{
			if (m_scoreLeaderboard != null)
			{
				PopulatePlayerItem();
				ProcessFriendsList();
			}
		}

		public void ProcessFriendsList()
		{
			m_friendsList.Clear();
			CleanFriendsList();
			int numEntriesSafe = m_scoreLeaderboard.GetNumEntriesSafe();
			int num = 0;
			GameObject gameObject = null;
			ProgressLadderFriendItem progressLadderFriendItem = null;
			ProgressLadderDisplayItem progressLadderDisplayItem = null;
			ProgressLadderDisplayItem progressLadderDisplayItem2 = null;
			GameObject gameObject2 = null;
			for (int i = 0; i < numEntriesSafe; i++)
			{
				if (m_currentPlayerID == m_scoreLeaderboard.GetPlayerId(i))
				{
					continue;
				}
				Texture2D userImage = m_scoreLeaderboard.GetUserImage(i);
				num = m_scoreLeaderboard.GetUserXP(i);
				int level = 0;
				progressLadderDisplayItem = m_progressLadder.GetDisplayItemForXP(num, out level);
				progressLadderDisplayItem2 = m_progressLadder.GetDisplayItemForLevel(level + 1);
				if (!CanPlaceFriendOnLevel(level))
				{
					continue;
				}
				gameObject = Object.Instantiate(m_friendListItemPrefab);
				gameObject2 = progressLadderDisplayItem2.GetFriendsContainer();
				if (gameObject2 != null)
				{
					progressLadderFriendItem = gameObject.GetComponent<ProgressLadderFriendItem>();
					progressLadderFriendItem.SetUserLabel(m_scoreLeaderboard.GetUserName(i));
					m_instancedPrefabs.Add(gameObject);
					if (progressLadderFriendItem != null && progressLadderDisplayItem != null)
					{
						Vector3 positionOnDisplayItemForXP = progressLadderDisplayItem.GetPositionOnDisplayItemForXP(num);
						positionOnDisplayItemForXP.y -= progressLadderDisplayItem.m_rectTranform.rect.height / 2f + progressLadderDisplayItem2.m_rectTranform.rect.height / 2f;
						progressLadderFriendItem.ChangeParent(gameObject2);
						progressLadderFriendItem.SetPositionRelativeToParent(positionOnDisplayItemForXP);
						progressLadderFriendItem.UserImage = userImage;
						progressLadderFriendItem.XP = num;
						m_friendsList.Add(progressLadderFriendItem);
					}
				}
				else
				{
					Object.Destroy(gameObject);
				}
			}
		}

		private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
		{
			m_scoreLeaderboard = EventLeaderboard.OnPropertyStoreLoad(propertyList, SaveProperty_LeaderboardsMenu_Leaderboard);
			if (m_scoreLeaderboard == null)
			{
				m_scoreLeaderboard = new EventLeaderboard();
			}
		}

		private void Event_FriendLeaderboardResponse(GetFriendLeaderboardResponse response)
		{
			if (response != null)
			{
				PopulatePlayerItem();
				m_scoreLeaderboard.CreateFromFriendLeaderboardResponse(response);
				PopulateFriendsList();
			}
		}

		private void UpdatePlayerPositionOnLadder()
		{
			if (m_myself != null)
			{
				m_myself.XP = PlayerState.Instance.ProgressLadderAnimatedXPAmount;
				int level = 0;
				ProgressLadderDisplayItem displayItemForXP = m_progressLadder.GetDisplayItemForXP(m_myself.XP, out level);
				ProgressLadderDisplayItem displayItemForLevel = m_progressLadder.GetDisplayItemForLevel(level + 1);
				GameObject friendsContainer = displayItemForLevel.GetFriendsContainer();
				Vector3 positionOnDisplayItemForXP = displayItemForXP.GetPositionOnDisplayItemForXP(m_myself.XP);
				positionOnDisplayItemForXP.y -= displayItemForLevel.m_rectTranform.rect.height / 2f + displayItemForXP.m_rectTranform.rect.height / 2f;
				m_myself.ChangeParent(friendsContainer);
				m_myself.SetPositionRelativeToParent(positionOnDisplayItemForXP);
			}
		}

		private void CleanFriendsList()
		{
			m_friendsPerLevel.Clear();
			for (int i = 0; i < m_instancedPrefabs.Count; i++)
			{
				Object.Destroy(m_instancedPrefabs[i]);
			}
		}

		private bool CanPlaceFriendOnLevel(int level)
		{
			for (int i = 0; i < m_friendsPerLevel.Count; i++)
			{
				if (m_friendsPerLevel[i].m_levelNumber == level)
				{
					if (m_friendsPerLevel[i].m_friendsCount < m_maxFriendsPerLevel)
					{
						m_friendsPerLevel[i].m_friendsCount++;
						return true;
					}
					return false;
				}
			}
			FriendsPerLevel item = new FriendsPerLevel(level, 1);
			m_friendsPerLevel.Add(item);
			return true;
		}

		public void StopUpdatingFriends()
		{
			StopAllCoroutines();
		}
	}
}
