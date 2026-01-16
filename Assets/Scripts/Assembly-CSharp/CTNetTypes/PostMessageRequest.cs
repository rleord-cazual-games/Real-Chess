namespace CTNetTypes
{
	public class PostMessageRequest : HLNetSerializableObject
	{
		private string m_buildType;

		private string m_playerFullName;

		private long m_marker;

		private MessageItem m_message;

		public string BuildType
		{
			get
			{
				return m_buildType;
			}
			set
			{
				m_buildType = value;
			}
		}

		public string PlayerFullName
		{
			get
			{
				return m_playerFullName;
			}
			set
			{
				m_playerFullName = value;
			}
		}

		public long Marker
		{
			get
			{
				return m_marker;
			}
			set
			{
				m_marker = value;
			}
		}

		public MessageItem Message
		{
			get
			{
				return m_message;
			}
			set
			{
				m_message = value;
			}
		}

		public PostMessageRequest()
		{
			m_buildType = null;
			m_playerFullName = null;
			m_marker = 0L;
			m_message = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("buildType", m_buildType, true))
			{
				return false;
			}
			if (!objectMap.serialize("playerFullName", m_playerFullName, false))
			{
				return false;
			}
			if (!objectMap.serialize("marker", m_marker, false))
			{
				return false;
			}
			if (!objectMap.serialize("message", m_message, false))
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
			if (!objectMap.deserialize("buildType", out m_buildType, true))
			{
				return false;
			}
			if (!objectMap.deserialize("playerFullName", out m_playerFullName, false))
			{
				return false;
			}
			if (!objectMap.deserialize("marker", out m_marker, false))
			{
				return false;
			}
			if (!objectMap.deserialize("message", out m_message, false))
			{
				return false;
			}
			return true;
		}

		public static PostMessageRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			PostMessageRequest postMessageRequest = new PostMessageRequest();
			if (!postMessageRequest.deserialize(objectMap))
			{
				return null;
			}
			return postMessageRequest;
		}
	}
}
