namespace CTNetTypes
{
	public class EventLeaderboardEntry : HLNetSerializableObject
	{
		private long m_score;

		private long m_playerId;

		private string m_name;

		private int m_playerRating;

		private PlayerSnapshot m_snapshot;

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
			set
			{
				m_playerId = value;
			}
		}

		public string Name
		{
			get
			{
				return m_name;
			}
			set
			{
				m_name = value;
			}
		}

		public int PlayerRating
		{
			get
			{
				return m_playerRating;
			}
			set
			{
				m_playerRating = value;
			}
		}

		public PlayerSnapshot Snapshot
		{
			get
			{
				return m_snapshot;
			}
			set
			{
				m_snapshot = value;
			}
		}

		public EventLeaderboardEntry()
		{
			m_score = 0L;
			m_playerId = 0L;
			m_name = null;
			m_playerRating = 0;
			m_snapshot = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("score", m_score, false))
			{
				return false;
			}
			if (!objectMap.serialize("playerId", m_playerId, false))
			{
				return false;
			}
			if (!objectMap.serialize("name", m_name, false))
			{
				return false;
			}
			if (!objectMap.serialize("playerRating", m_playerRating, false))
			{
				return false;
			}
			if (!objectMap.serialize("snapshot", m_snapshot, false))
			{
				return false;
			}
			return true;
		}

		public HLNetObjectMap toObject()
		{
			HLNetObjectMap hLNetObjectMap = new HLNetObjectMap();
			if (!serialize(hLNetObjectMap))
			{
				return null;
			}
			return hLNetObjectMap;
		}

		public bool deserialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.deserialize("score", out m_score, false))
			{
				return false;
			}
			if (!objectMap.deserialize("playerId", out m_playerId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("name", out m_name, false))
			{
				return false;
			}
			if (!objectMap.deserialize("playerRating", out m_playerRating, false))
			{
				return false;
			}
			if (!objectMap.deserialize("snapshot", out m_snapshot, false))
			{
				return false;
			}
			return true;
		}

		public static EventLeaderboardEntry fromObject(HLNetObjectMapInterface objectMap)
		{
			EventLeaderboardEntry eventLeaderboardEntry = new EventLeaderboardEntry();
			if (!eventLeaderboardEntry.deserialize(objectMap))
			{
				return null;
			}
			return eventLeaderboardEntry;
		}
	}
}
