namespace CTNetTypes
{
	public class PostPlayerStateRequest : HLNetSerializableObject
	{
		private long m_requestMarker;

		private int m_baseStateVersion;

		private PlayerStateDataTransaction[] m_transactionList;

		private long m_lastFetchedMessageId;

		public long RequestMarker
		{
			get
			{
				return m_requestMarker;
			}
			set
			{
				m_requestMarker = value;
			}
		}

		public int BaseStateVersion
		{
			get
			{
				return m_baseStateVersion;
			}
			set
			{
				m_baseStateVersion = value;
			}
		}

		public PlayerStateDataTransaction[] TransactionList
		{
			get
			{
				return m_transactionList;
			}
			set
			{
				m_transactionList = value;
			}
		}

		public long LastFetchedMessageId
		{
			get
			{
				return m_lastFetchedMessageId;
			}
			set
			{
				m_lastFetchedMessageId = value;
			}
		}

		public PostPlayerStateRequest()
		{
			m_requestMarker = 0L;
			m_baseStateVersion = 0;
			m_transactionList = null;
			m_lastFetchedMessageId = 0L;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("requestMarker", m_requestMarker, false))
			{
				return false;
			}
			if (!objectMap.serialize("baseStateVersion", m_baseStateVersion, false))
			{
				return false;
			}
			if (!objectMap.serialize("transactionList", m_transactionList, false))
			{
				return false;
			}
			if (!objectMap.serialize("lastFetchedMessageId", m_lastFetchedMessageId, false))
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
			if (!objectMap.deserialize("requestMarker", out m_requestMarker, false))
			{
				return false;
			}
			if (!objectMap.deserialize("baseStateVersion", out m_baseStateVersion, false))
			{
				return false;
			}
			if (!objectMap.deserialize("transactionList", out m_transactionList, false))
			{
				return false;
			}
			if (!objectMap.deserialize("lastFetchedMessageId", out m_lastFetchedMessageId, false))
			{
				return false;
			}
			return true;
		}

		public static PostPlayerStateRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			PostPlayerStateRequest postPlayerStateRequest = new PostPlayerStateRequest();
			if (!postPlayerStateRequest.deserialize(objectMap))
			{
				return null;
			}
			return postPlayerStateRequest;
		}
	}
}
