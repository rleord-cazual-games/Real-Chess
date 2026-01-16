namespace CTNetTypes
{
	public class PlayerStateDataTransaction : HLNetSerializableObject
	{
		private string m_transactionName;

		private PlayerStateDataPairArray m_additions;

		private PlayerStateDataPairArray m_removals;

		private PlayerStateDataPairArray m_updates;

		private long m_checksum;

		private int m_redStarRingsFreeDelta;

		private int m_redStarRingsPurchasedDelta;

		private int m_goldRingsDelta;

		private int m_conflictLocalBaseVersion;

		private IAPTransactionInfo m_iapInfo;

		private EventScoreReport m_eventScore;

		private HiScoreReport m_hiScore;

		private MessageClaim m_messageClaim;

		public string TransactionName
		{
			get
			{
				return m_transactionName;
			}
			set
			{
				m_transactionName = value;
			}
		}

		public PlayerStateDataPairArray Additions
		{
			get
			{
				return m_additions;
			}
			set
			{
				m_additions = value;
			}
		}

		public PlayerStateDataPairArray Removals
		{
			get
			{
				return m_removals;
			}
			set
			{
				m_removals = value;
			}
		}

		public PlayerStateDataPairArray Updates
		{
			get
			{
				return m_updates;
			}
			set
			{
				m_updates = value;
			}
		}

		public long Checksum
		{
			get
			{
				return m_checksum;
			}
			set
			{
				m_checksum = value;
			}
		}

		public int RedStarRingsFreeDelta
		{
			get
			{
				return m_redStarRingsFreeDelta;
			}
			set
			{
				m_redStarRingsFreeDelta = value;
			}
		}

		public int RedStarRingsPurchasedDelta
		{
			get
			{
				return m_redStarRingsPurchasedDelta;
			}
			set
			{
				m_redStarRingsPurchasedDelta = value;
			}
		}

		public int GoldRingsDelta
		{
			get
			{
				return m_goldRingsDelta;
			}
			set
			{
				m_goldRingsDelta = value;
			}
		}

		public int ConflictLocalBaseVersion
		{
			get
			{
				return m_conflictLocalBaseVersion;
			}
			set
			{
				m_conflictLocalBaseVersion = value;
			}
		}

		public IAPTransactionInfo IapInfo
		{
			get
			{
				return m_iapInfo;
			}
			set
			{
				m_iapInfo = value;
			}
		}

		public EventScoreReport EventScore
		{
			get
			{
				return m_eventScore;
			}
			set
			{
				m_eventScore = value;
			}
		}

		public HiScoreReport HiScore
		{
			get
			{
				return m_hiScore;
			}
			set
			{
				m_hiScore = value;
			}
		}

		public MessageClaim MessageClaim
		{
			get
			{
				return m_messageClaim;
			}
			set
			{
				m_messageClaim = value;
			}
		}

		public PlayerStateDataTransaction()
		{
			m_transactionName = null;
			m_additions = null;
			m_removals = null;
			m_updates = null;
			m_checksum = 0L;
			m_redStarRingsFreeDelta = 0;
			m_redStarRingsPurchasedDelta = 0;
			m_goldRingsDelta = 0;
			m_conflictLocalBaseVersion = 0;
			m_iapInfo = null;
			m_eventScore = null;
			m_hiScore = null;
			m_messageClaim = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("transactionName", m_transactionName, false))
			{
				return false;
			}
			if (!objectMap.serialize("additions", m_additions, false))
			{
				return false;
			}
			if (!objectMap.serialize("removals", m_removals, false))
			{
				return false;
			}
			if (!objectMap.serialize("updates", m_updates, false))
			{
				return false;
			}
			if (!objectMap.serialize("checksum", m_checksum, false))
			{
				return false;
			}
			if (!objectMap.serialize("redStarRingsFreeDelta", m_redStarRingsFreeDelta, false))
			{
				return false;
			}
			if (!objectMap.serialize("redStarRingsPurchasedDelta", m_redStarRingsPurchasedDelta, false))
			{
				return false;
			}
			if (!objectMap.serialize("goldRingsDelta", m_goldRingsDelta, false))
			{
				return false;
			}
			if (!objectMap.serialize("conflictLocalBaseVersion", m_conflictLocalBaseVersion, false))
			{
				return false;
			}
			if (!objectMap.serialize("iapInfo", m_iapInfo, true))
			{
				return false;
			}
			if (!objectMap.serialize("eventScore", m_eventScore, true))
			{
				return false;
			}
			if (!objectMap.serialize("hiScore", m_hiScore, true))
			{
				return false;
			}
			if (!objectMap.serialize("messageClaim", m_messageClaim, true))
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
			if (!objectMap.deserialize("transactionName", out m_transactionName, false))
			{
				return false;
			}
			if (!objectMap.deserialize("additions", out m_additions, false))
			{
				return false;
			}
			if (!objectMap.deserialize("removals", out m_removals, false))
			{
				return false;
			}
			if (!objectMap.deserialize("updates", out m_updates, false))
			{
				return false;
			}
			if (!objectMap.deserialize("checksum", out m_checksum, false))
			{
				return false;
			}
			if (!objectMap.deserialize("redStarRingsFreeDelta", out m_redStarRingsFreeDelta, false))
			{
				return false;
			}
			if (!objectMap.deserialize("redStarRingsPurchasedDelta", out m_redStarRingsPurchasedDelta, false))
			{
				return false;
			}
			if (!objectMap.deserialize("goldRingsDelta", out m_goldRingsDelta, false))
			{
				return false;
			}
			if (!objectMap.deserialize("conflictLocalBaseVersion", out m_conflictLocalBaseVersion, false))
			{
				return false;
			}
			if (!objectMap.deserialize("iapInfo", out m_iapInfo, true))
			{
				return false;
			}
			if (!objectMap.deserialize("eventScore", out m_eventScore, true))
			{
				return false;
			}
			if (!objectMap.deserialize("hiScore", out m_hiScore, true))
			{
				return false;
			}
			if (!objectMap.deserialize("messageClaim", out m_messageClaim, true))
			{
				return false;
			}
			return true;
		}

		public static PlayerStateDataTransaction fromObject(HLNetObjectMapInterface objectMap)
		{
			PlayerStateDataTransaction playerStateDataTransaction = new PlayerStateDataTransaction();
			if (!playerStateDataTransaction.deserialize(objectMap))
			{
				return null;
			}
			return playerStateDataTransaction;
		}
	}
}
