namespace CTNetTypes
{
	public class MessageItem : HLNetSerializableObject
	{
		public enum Flags
		{
			IsLocalised = 1,
			Bulletin = 2,
			Refund = 4
		}

		public enum Types
		{
			Admin = 1,
			EventRank = 2,
			EventRewardProgress = 3,
			EventRewardFinal = 4,
			OfferReward = 5,
			PromoReward = 6
		}

		private long m_messageId;

		private long m_fromId;

		private long m_toId;

		private int m_messageType;

		private int m_messageFlags;

		private string m_giftProductId;

		private int m_giftQuantity;

		private string m_messageCaption;

		private string m_messageBody;

		private long m_messageMarker;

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

		public long FromId
		{
			get
			{
				return m_fromId;
			}
			set
			{
				m_fromId = value;
			}
		}

		public long ToId
		{
			get
			{
				return m_toId;
			}
			set
			{
				m_toId = value;
			}
		}

		public int MessageType
		{
			get
			{
				return m_messageType;
			}
			set
			{
				m_messageType = value;
			}
		}

		public int MessageFlags
		{
			get
			{
				return m_messageFlags;
			}
			set
			{
				m_messageFlags = value;
			}
		}

		public string GiftProductId
		{
			get
			{
				return m_giftProductId;
			}
			set
			{
				m_giftProductId = value;
			}
		}

		public int GiftQuantity
		{
			get
			{
				return m_giftQuantity;
			}
			set
			{
				m_giftQuantity = value;
			}
		}

		public string MessageCaption
		{
			get
			{
				return m_messageCaption;
			}
			set
			{
				m_messageCaption = value;
			}
		}

		public string MessageBody
		{
			get
			{
				return m_messageBody;
			}
			set
			{
				m_messageBody = value;
			}
		}

		public long MessageMarker
		{
			get
			{
				return m_messageMarker;
			}
			set
			{
				m_messageMarker = value;
			}
		}

		public MessageItem()
		{
			m_messageId = 0L;
			m_fromId = 0L;
			m_toId = 0L;
			m_messageType = 0;
			m_messageFlags = 0;
			m_giftProductId = null;
			m_giftQuantity = 0;
			m_messageCaption = null;
			m_messageBody = null;
			m_messageMarker = 0L;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("messageId", m_messageId, false))
			{
				return false;
			}
			if (!objectMap.serialize("fromId", m_fromId, false))
			{
				return false;
			}
			if (!objectMap.serialize("toId", m_toId, false))
			{
				return false;
			}
			if (!objectMap.serialize("messageType", m_messageType, false))
			{
				return false;
			}
			if (!objectMap.serialize("messageFlags", m_messageFlags, false))
			{
				return false;
			}
			if (!objectMap.serialize("giftProductId", m_giftProductId, true))
			{
				return false;
			}
			if (!objectMap.serialize("giftQuantity", m_giftQuantity, false))
			{
				return false;
			}
			if (!objectMap.serialize("messageCaption", m_messageCaption, false))
			{
				return false;
			}
			if (!objectMap.serialize("messageBody", m_messageBody, false))
			{
				return false;
			}
			if (!objectMap.serialize("messageMarker", m_messageMarker, false))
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
			if (!objectMap.deserialize("fromId", out m_fromId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("toId", out m_toId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("messageType", out m_messageType, false))
			{
				return false;
			}
			if (!objectMap.deserialize("messageFlags", out m_messageFlags, false))
			{
				return false;
			}
			if (!objectMap.deserialize("giftProductId", out m_giftProductId, true))
			{
				return false;
			}
			if (!objectMap.deserialize("giftQuantity", out m_giftQuantity, false))
			{
				return false;
			}
			if (!objectMap.deserialize("messageCaption", out m_messageCaption, false))
			{
				return false;
			}
			if (!objectMap.deserialize("messageBody", out m_messageBody, false))
			{
				return false;
			}
			if (!objectMap.deserialize("messageMarker", out m_messageMarker, false))
			{
				return false;
			}
			return true;
		}

		public static MessageItem fromObject(HLNetObjectMapInterface objectMap)
		{
			MessageItem messageItem = new MessageItem();
			if (!messageItem.deserialize(objectMap))
			{
				return null;
			}
			return messageItem;
		}
	}
}
