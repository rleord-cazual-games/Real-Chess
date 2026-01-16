namespace CTNetTypes
{
	public class GetMessagesResponse : HLNetSerializableObject
	{
		private int m_status;

		private MessageItem[] m_messages;

		private string m_authenticationToken;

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

		public MessageItem[] Messages
		{
			get
			{
				return m_messages;
			}
			set
			{
				m_messages = value;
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

		public GetMessagesResponse()
		{
			m_status = 0;
			m_messages = null;
			m_authenticationToken = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("messages", m_messages, false))
			{
				return false;
			}
			if (!objectMap.serialize("authenticationToken", m_authenticationToken, false))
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
			if (!objectMap.deserialize("messages", out m_messages, false))
			{
				return false;
			}
			if (!objectMap.deserialize("authenticationToken", out m_authenticationToken, false))
			{
				return false;
			}
			return true;
		}

		public static GetMessagesResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			GetMessagesResponse getMessagesResponse = new GetMessagesResponse();
			if (!getMessagesResponse.deserialize(objectMap))
			{
				return null;
			}
			return getMessagesResponse;
		}
	}
}
