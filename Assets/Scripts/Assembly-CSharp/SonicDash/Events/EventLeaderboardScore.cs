using CTNetTypes;
using SonicDash.Constants;

namespace SonicDash.Events
{
	public class EventLeaderboardScore
	{
		public enum LeaderboardEntryType
		{
			Player = 0,
			Friend = 1,
			FakeFriend = 2,
			Request = 3
		}

		private long m_playerId;

		private long m_score;

		private string m_name;

		private int m_rank;

		private long m_playerData1;

		private long m_playerData2;

		private TeamSnapshot m_teamSnapShot;

		public int Rank
		{
			get
			{
				return m_rank;
			}
			set
			{
				m_rank = value;
			}
		}

		public bool Vip
		{
			get
			{
				if (m_teamSnapShot != null)
				{
					return m_teamSnapShot.HasVip;
				}
				return false;
			}
		}

		public long Score
		{
			get
			{
				return m_score;
			}
			set
			{
				m_score = value;
			}
		}

		public long PlayerId
		{
			get
			{
				return m_playerId;
			}
		}

		public string Name
		{
			get
			{
				return m_name;
			}
		}

		public long PlayerData1
		{
			get
			{
				return m_playerData1;
			}
		}

		public long PlayerData2
		{
			get
			{
				return m_playerData2;
			}
		}

		public LeaderboardEntryType EntryType { get; private set; }

		public FriendRequestManager.RequestStatus RequestStatus { get; private set; }

		public EventLeaderboardScore(EventLeaderboardEntry serverData)
		{
			m_score = serverData.Score;
			m_name = serverData.Name;
			m_playerId = serverData.PlayerId;
			m_rank = serverData.PlayerRating;
			if (serverData.Snapshot != null)
			{
				m_playerData1 = serverData.Snapshot.PlayerData1;
				m_playerData2 = serverData.Snapshot.PlayerData2;
			}
			RefreshTeamSnapShot();
			if (m_playerId == ServerDispatch.LocalPlayerID)
			{
				EntryType = LeaderboardEntryType.Player;
			}
			else
			{
				EntryType = LeaderboardEntryType.Friend;
			}
		}

		public EventLeaderboardScore(FakeFriendsInfo.FakeFriend fakeFriend)
		{
			m_score = fakeFriend.m_score;
			m_name = fakeFriend.m_name;
			m_playerId = fakeFriend.m_playerId;
			EntryType = LeaderboardEntryType.FakeFriend;
		}

		public EventLeaderboardScore(FriendRequestManager.PendingFriendRequest request)
		{
			m_score = 0L;
			m_name = request.FriendCode;
			m_playerId = request.RequestId;
			EntryType = LeaderboardEntryType.Request;
			RequestStatus = request.RequestCurrentStatus;
		}

		public void RemoveRequest()
		{
			if (EntryType == LeaderboardEntryType.Request)
			{
				MonoSingleton<FriendRequestManager>.Instance.ChangeRequestStatus(m_name, FriendRequestManager.RequestStatus.Deleted);
				RequestStatus = FriendRequestManager.RequestStatus.Deleted;
			}
		}

		public CharacterDefines.Type GetCharacter(int slot)
		{
			if (m_teamSnapShot != null)
			{
				return m_teamSnapShot.CharacterForSlot(slot);
			}
			return CharacterDefines.Type.None;
		}

		public int GetSprite(int slot)
		{
			if (m_teamSnapShot != null)
			{
				return m_teamSnapShot.SpriteForSlot(slot);
			}
			return -1;
		}

		public int GetSpriteLevel(int slot)
		{
			if (m_teamSnapShot != null)
			{
				return m_teamSnapShot.SpriteLevelForSlot(slot);
			}
			return -1;
		}

		public int GetXPLevel(int slot)
		{
			if (m_teamSnapShot != null)
			{
				return m_teamSnapShot.XP;
			}
			return -1;
		}

		public void UpdatePlayerData(long playerData1, long playerData2)
		{
			m_playerData1 = playerData1;
			m_playerData2 = playerData2;
			RefreshTeamSnapShot();
		}

		public void UpdateEntryTypeAndStatus(LeaderboardEntryType type, FriendRequestManager.RequestStatus status)
		{
			EntryType = type;
			RequestStatus = status;
		}

		private void RefreshTeamSnapShot()
		{
			PlayerSnapshot playerSnapshot = new PlayerSnapshot();
			playerSnapshot.PlayerData1 = m_playerData1;
			playerSnapshot.PlayerData2 = m_playerData2;
			m_teamSnapShot = TeamSnapshot.fromServerSnapshot(playerSnapshot);
		}
	}
}
