namespace CTNetTypes
{
	public class PostNotificationRequest : HLNetSerializableObject
	{
		private string m_buildType;

		private PostNotificationMessage[] m_messages;

		private string m_launch;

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

		public PostNotificationMessage[] Messages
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

		public string Launch
		{
			get
			{
				return m_launch;
			}
			set
			{
				m_launch = value;
			}
		}

		public PostNotificationRequest()
		{
			m_buildType = null;
			m_messages = null;
			m_launch = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("buildType", m_buildType, true))
			{
				return false;
			}
			if (!objectMap.serialize("messages", m_messages, false))
			{
				return false;
			}
			if (!objectMap.serialize("launch", m_launch, true))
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
			if (!objectMap.deserialize("messages", out m_messages, false))
			{
				return false;
			}
			if (!objectMap.deserialize("launch", out m_launch, true))
			{
				return false;
			}
			return true;
		}

		public static PostNotificationRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			PostNotificationRequest postNotificationRequest = new PostNotificationRequest();
			if (!postNotificationRequest.deserialize(objectMap))
			{
				return null;
			}
			return postNotificationRequest;
		}
	}
}
