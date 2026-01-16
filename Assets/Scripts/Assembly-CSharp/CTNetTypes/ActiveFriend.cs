namespace CTNetTypes
{
	public class ActiveFriend : HLNetSerializableObject
	{
		private long m_playerId;

		private string m_facebookId;

		private string m_gamecenterId;

		private int m_type;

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

		public string FacebookId
		{
			get
			{
				return m_facebookId;
			}
			set
			{
				m_facebookId = value;
			}
		}

		public string GamecenterId
		{
			get
			{
				return m_gamecenterId;
			}
			set
			{
				m_gamecenterId = value;
			}
		}

		public int Type
		{
			get
			{
				return m_type;
			}
			set
			{
				m_type = value;
			}
		}

		public ActiveFriend()
		{
			m_playerId = 0L;
			m_facebookId = null;
			m_gamecenterId = null;
			m_type = 0;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("playerId", m_playerId, false))
			{
				return false;
			}
			if (!objectMap.serialize("facebookId", m_facebookId, true))
			{
				return false;
			}
			if (!objectMap.serialize("gamecenterId", m_gamecenterId, true))
			{
				return false;
			}
			if (!objectMap.serialize("type", m_type, false))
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
			if (!objectMap.deserialize("playerId", out m_playerId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("facebookId", out m_facebookId, true))
			{
				return false;
			}
			if (!objectMap.deserialize("gamecenterId", out m_gamecenterId, true))
			{
				return false;
			}
			if (!objectMap.deserialize("type", out m_type, false))
			{
				return false;
			}
			return true;
		}

		public static ActiveFriend fromObject(HLNetObjectMapInterface objectMap)
		{
			ActiveFriend activeFriend = new ActiveFriend();
			if (!activeFriend.deserialize(objectMap))
			{
				return null;
			}
			return activeFriend;
		}
	}
}
