namespace CTNetTypes
{
	public class IAPTransactionInfo : HLNetSerializableObject
	{
		private string m_iapPrice;

		private string m_iapCurrency;

		private string m_deviceId;

		private string m_device;

		private long m_purchaseTimestamp;

		private string m_platform;

		private string m_transactionId;

		private string m_productId;

		private string m_receipt;

		private string m_signature;

		private string m_userData;

		private string m_clientVersion;

		private string m_locale;

		private string m_osVersion;

		public string IapPrice
		{
			get
			{
				return m_iapPrice;
			}
			set
			{
				m_iapPrice = value;
			}
		}

		public string IapCurrency
		{
			get
			{
				return m_iapCurrency;
			}
			set
			{
				m_iapCurrency = value;
			}
		}

		public string DeviceId
		{
			get
			{
				return m_deviceId;
			}
			set
			{
				m_deviceId = value;
			}
		}

		public string Device
		{
			get
			{
				return m_device;
			}
			set
			{
				m_device = value;
			}
		}

		public long PurchaseTimestamp
		{
			get
			{
				return m_purchaseTimestamp;
			}
			set
			{
				m_purchaseTimestamp = value;
			}
		}

		public string Platform
		{
			get
			{
				return m_platform;
			}
			set
			{
				m_platform = value;
			}
		}

		public string TransactionId
		{
			get
			{
				return m_transactionId;
			}
			set
			{
				m_transactionId = value;
			}
		}

		public string ProductId
		{
			get
			{
				return m_productId;
			}
			set
			{
				m_productId = value;
			}
		}

		public string Receipt
		{
			get
			{
				return m_receipt;
			}
			set
			{
				m_receipt = value;
			}
		}

		public string Signature
		{
			get
			{
				return m_signature;
			}
			set
			{
				m_signature = value;
			}
		}

		public string UserData
		{
			get
			{
				return m_userData;
			}
			set
			{
				m_userData = value;
			}
		}

		public string ClientVersion
		{
			get
			{
				return m_clientVersion;
			}
			set
			{
				m_clientVersion = value;
			}
		}

		public string Locale
		{
			get
			{
				return m_locale;
			}
			set
			{
				m_locale = value;
			}
		}

		public string OsVersion
		{
			get
			{
				return m_osVersion;
			}
			set
			{
				m_osVersion = value;
			}
		}

		public IAPTransactionInfo()
		{
			m_iapPrice = null;
			m_iapCurrency = null;
			m_deviceId = null;
			m_device = null;
			m_purchaseTimestamp = 0L;
			m_platform = null;
			m_transactionId = null;
			m_productId = null;
			m_receipt = null;
			m_signature = null;
			m_userData = null;
			m_clientVersion = null;
			m_locale = null;
			m_osVersion = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("iapPrice", m_iapPrice, false))
			{
				return false;
			}
			if (!objectMap.serialize("iapCurrency", m_iapCurrency, false))
			{
				return false;
			}
			if (!objectMap.serialize("deviceId", m_deviceId, false))
			{
				return false;
			}
			if (!objectMap.serialize("device", m_device, false))
			{
				return false;
			}
			if (!objectMap.serialize("purchaseTimestamp", m_purchaseTimestamp, false))
			{
				return false;
			}
			if (!objectMap.serialize("platform", m_platform, false))
			{
				return false;
			}
			if (!objectMap.serialize("transactionId", m_transactionId, false))
			{
				return false;
			}
			if (!objectMap.serialize("productId", m_productId, false))
			{
				return false;
			}
			if (!objectMap.serialize("receipt", m_receipt, false))
			{
				return false;
			}
			if (!objectMap.serialize("signature", m_signature, false))
			{
				return false;
			}
			if (!objectMap.serialize("userData", m_userData, false))
			{
				return false;
			}
			if (!objectMap.serialize("clientVersion", m_clientVersion, false))
			{
				return false;
			}
			if (!objectMap.serialize("locale", m_locale, false))
			{
				return false;
			}
			if (!objectMap.serialize("osVersion", m_osVersion, false))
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
			if (!objectMap.deserialize("iapPrice", out m_iapPrice, false))
			{
				return false;
			}
			if (!objectMap.deserialize("iapCurrency", out m_iapCurrency, false))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceId", out m_deviceId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("device", out m_device, false))
			{
				return false;
			}
			if (!objectMap.deserialize("purchaseTimestamp", out m_purchaseTimestamp, false))
			{
				return false;
			}
			if (!objectMap.deserialize("platform", out m_platform, false))
			{
				return false;
			}
			if (!objectMap.deserialize("transactionId", out m_transactionId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("productId", out m_productId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("receipt", out m_receipt, false))
			{
				return false;
			}
			if (!objectMap.deserialize("signature", out m_signature, false))
			{
				return false;
			}
			if (!objectMap.deserialize("userData", out m_userData, false))
			{
				return false;
			}
			if (!objectMap.deserialize("clientVersion", out m_clientVersion, false))
			{
				return false;
			}
			if (!objectMap.deserialize("locale", out m_locale, false))
			{
				return false;
			}
			if (!objectMap.deserialize("osVersion", out m_osVersion, false))
			{
				return false;
			}
			return true;
		}

		public static IAPTransactionInfo fromObject(HLNetObjectMapInterface objectMap)
		{
			IAPTransactionInfo iAPTransactionInfo = new IAPTransactionInfo();
			if (!iAPTransactionInfo.deserialize(objectMap))
			{
				return null;
			}
			return iAPTransactionInfo;
		}
	}
}
