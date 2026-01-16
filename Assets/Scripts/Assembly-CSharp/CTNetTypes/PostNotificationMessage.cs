namespace CTNetTypes
{
	public class PostNotificationMessage : HLNetSerializableObject
	{
		private long[] m_recipientIds;

		private string m_message;

		public long[] RecipientIds
		{
			get
			{
				return m_recipientIds;
			}
			set
			{
				m_recipientIds = value;
			}
		}

		public string Message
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

		public PostNotificationMessage()
		{
			m_recipientIds = null;
			m_message = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("recipientIds", m_recipientIds, false))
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
			if (!objectMap.deserialize("recipientIds", out m_recipientIds, false))
			{
				return false;
			}
			if (!objectMap.deserialize("message", out m_message, false))
			{
				return false;
			}
			return true;
		}

		public static PostNotificationMessage fromObject(HLNetObjectMapInterface objectMap)
		{
			PostNotificationMessage postNotificationMessage = new PostNotificationMessage();
			if (!postNotificationMessage.deserialize(objectMap))
			{
				return null;
			}
			return postNotificationMessage;
		}
	}
}
