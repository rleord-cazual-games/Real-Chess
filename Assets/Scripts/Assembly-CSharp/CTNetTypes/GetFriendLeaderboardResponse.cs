namespace CTNetTypes
{
	public class GetFriendLeaderboardResponse : HLNetSerializableObject
	{
		private int m_status;

		private EventLeaderboardEntry[] m_entries;

		public int Status
		{
			get
			{
				return m_status;
			}
			set
			{
				m_status = value;
			}
		}

		public EventLeaderboardEntry[] Entries
		{
			get
			{
				return m_entries;
			}
			set
			{
				m_entries = value;
			}
		}

		public GetFriendLeaderboardResponse()
		{
			m_status = 0;
			m_entries = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("entries", m_entries, false))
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
			if (!objectMap.deserialize("status", out m_status, false))
			{
				return false;
			}
			if (!objectMap.deserialize("entries", out m_entries, false))
			{
				return false;
			}
			return true;
		}

		public static GetFriendLeaderboardResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			GetFriendLeaderboardResponse getFriendLeaderboardResponse = new GetFriendLeaderboardResponse();
			if (!getFriendLeaderboardResponse.deserialize(objectMap))
			{
				return null;
			}
			return getFriendLeaderboardResponse;
		}
	}
}
