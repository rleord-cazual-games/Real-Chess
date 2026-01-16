namespace CTNetTypes
{
	public class KeepAliveResponse : HLNetSerializableObject
	{
		private int m_status;

		private long m_lastMessageId;

		private long m_serverTime;

		private int m_playerRank;

		private string m_assetsVersions;

		private string m_authenticationToken;

		private string m_eventsHash;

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

		public long LastMessageId
		{
			get
			{
				return m_lastMessageId;
			}
			set
			{
				m_lastMessageId = value;
			}
		}

		public long ServerTime
		{
			get
			{
				return m_serverTime;
			}
			set
			{
				m_serverTime = value;
			}
		}

		public int PlayerRank
		{
			get
			{
				return m_playerRank;
			}
			set
			{
				m_playerRank = value;
			}
		}

		public string AssetsVersions
		{
			get
			{
				return m_assetsVersions;
			}
			set
			{
				m_assetsVersions = value;
			}
		}

		public string AuthenticationToken
		{
			get
			{
				return m_authenticationToken;
			}
			set
			{
				m_authenticationToken = value;
			}
		}

		public string EventsHash
		{
			get
			{
				return m_eventsHash;
			}
			set
			{
				m_eventsHash = value;
			}
		}

		public KeepAliveResponse()
		{
			m_status = 0;
			m_lastMessageId = 0L;
			m_serverTime = 0L;
			m_playerRank = 0;
			m_assetsVersions = null;
			m_authenticationToken = null;
			m_eventsHash = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("lastMessageId", m_lastMessageId, false))
			{
				return false;
			}
			if (!objectMap.serialize("serverTime", m_serverTime, false))
			{
				return false;
			}
			if (!objectMap.serialize("playerRank", m_playerRank, false))
			{
				return false;
			}
			if (!objectMap.serialize("assetsVersions", m_assetsVersions, false))
			{
				return false;
			}
			if (!objectMap.serialize("authenticationToken", m_authenticationToken, false))
			{
				return false;
			}
			if (!objectMap.serialize("eventsHash", m_eventsHash, false))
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
			if (!objectMap.deserialize("lastMessageId", out m_lastMessageId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("serverTime", out m_serverTime, false))
			{
				return false;
			}
			if (!objectMap.deserialize("playerRank", out m_playerRank, false))
			{
				return false;
			}
			if (!objectMap.deserialize("assetsVersions", out m_assetsVersions, false))
			{
				return false;
			}
			if (!objectMap.deserialize("authenticationToken", out m_authenticationToken, false))
			{
				return false;
			}
			if (!objectMap.deserialize("eventsHash", out m_eventsHash, false))
			{
				return false;
			}
			return true;
		}

		public static KeepAliveResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			KeepAliveResponse keepAliveResponse = new KeepAliveResponse();
			if (!keepAliveResponse.deserialize(objectMap))
			{
				return null;
			}
			return keepAliveResponse;
		}
	}
}
