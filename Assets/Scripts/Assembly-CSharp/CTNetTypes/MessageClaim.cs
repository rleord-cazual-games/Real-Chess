namespace CTNetTypes
{
	public class MessageClaim : HLNetSerializableObject
	{
		private long m_messageId;

		public long MessageId
		{
			get
			{
				return m_messageId;
			}
			set
			{
				m_messageId = value;
			}
		}

		public MessageClaim()
		{
			m_messageId = 0L;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("messageId", m_messageId, false))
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
			if (!objectMap.deserialize("messageId", out m_messageId, false))
			{
				return false;
			}
			return true;
		}

		public static MessageClaim fromObject(HLNetObjectMapInterface objectMap)
		{
			MessageClaim messageClaim = new MessageClaim();
			if (!messageClaim.deserialize(objectMap))
			{
				return null;
			}
			return messageClaim;
		}
	}
}
