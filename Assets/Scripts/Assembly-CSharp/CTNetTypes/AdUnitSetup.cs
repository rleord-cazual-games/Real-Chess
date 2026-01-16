namespace CTNetTypes
{
	public class AdUnitSetup : HLNetSerializableObject
	{
		private string m_phone;

		private string m_tablet;

		public string Phone
		{
			get
			{
				return m_phone;
			}
			set
			{
				m_phone = value;
			}
		}

		public string Tablet
		{
			get
			{
				return m_tablet;
			}
			set
			{
				m_tablet = value;
			}
		}

		public AdUnitSetup()
		{
			m_phone = null;
			m_tablet = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("phone", m_phone, false))
			{
				return false;
			}
			if (!objectMap.serialize("tablet", m_tablet, false))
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
			if (!objectMap.deserialize("phone", out m_phone, false))
			{
				return false;
			}
			if (!objectMap.deserialize("tablet", out m_tablet, false))
			{
				return false;
			}
			return true;
		}

		public static AdUnitSetup fromObject(HLNetObjectMapInterface objectMap)
		{
			AdUnitSetup adUnitSetup = new AdUnitSetup();
			if (!adUnitSetup.deserialize(objectMap))
			{
				return null;
			}
			return adUnitSetup;
		}
	}
}
