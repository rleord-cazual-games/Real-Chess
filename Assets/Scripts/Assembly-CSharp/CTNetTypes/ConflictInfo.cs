namespace CTNetTypes
{
	public class ConflictInfo : HLNetSerializableObject
	{
		private int m_xp;

		private long m_primaryCurrency;

		private long m_secondaryCurrency;

		private string m_deviceName;

		private long m_lastPlayed;

		public int Xp
		{
			get
			{
				return m_xp;
			}
			set
			{
				m_xp = value;
			}
		}

		public long PrimaryCurrency
		{
			get
			{
				return m_primaryCurrency;
			}
			set
			{
				m_primaryCurrency = value;
			}
		}

		public long SecondaryCurrency
		{
			get
			{
				return m_secondaryCurrency;
			}
			set
			{
				m_secondaryCurrency = value;
			}
		}

		public string DeviceName
		{
			get
			{
				return m_deviceName;
			}
			set
			{
				m_deviceName = value;
			}
		}

		public long LastPlayed
		{
			get
			{
				return m_lastPlayed;
			}
			set
			{
				m_lastPlayed = value;
			}
		}

		public ConflictInfo()
		{
			m_xp = 0;
			m_primaryCurrency = 0L;
			m_secondaryCurrency = 0L;
			m_deviceName = null;
			m_lastPlayed = 0L;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("xp", m_xp, false))
			{
				return false;
			}
			if (!objectMap.serialize("primaryCurrency", m_primaryCurrency, false))
			{
				return false;
			}
			if (!objectMap.serialize("secondaryCurrency", m_secondaryCurrency, false))
			{
				return false;
			}
			if (!objectMap.serialize("deviceName", m_deviceName, false))
			{
				return false;
			}
			if (!objectMap.serialize("lastPlayed", m_lastPlayed, false))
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
			if (!objectMap.deserialize("xp", out m_xp, false))
			{
				return false;
			}
			if (!objectMap.deserialize("primaryCurrency", out m_primaryCurrency, false))
			{
				return false;
			}
			if (!objectMap.deserialize("secondaryCurrency", out m_secondaryCurrency, false))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceName", out m_deviceName, false))
			{
				return false;
			}
			if (!objectMap.deserialize("lastPlayed", out m_lastPlayed, false))
			{
				return false;
			}
			return true;
		}

		public static ConflictInfo fromObject(HLNetObjectMapInterface objectMap)
		{
			ConflictInfo conflictInfo = new ConflictInfo();
			if (!conflictInfo.deserialize(objectMap))
			{
				return null;
			}
			return conflictInfo;
		}
	}
}
