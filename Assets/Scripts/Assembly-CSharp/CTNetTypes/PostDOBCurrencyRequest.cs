namespace CTNetTypes
{
	public class PostDOBCurrencyRequest : HLNetSerializableObject
	{
		private long m_dateOfBirth;

		private long m_dateCurrencyStart;

		private long m_dateCurrencyEnd;

		public long DateOfBirth
		{
			get
			{
				return m_dateOfBirth;
			}
			set
			{
				m_dateOfBirth = value;
			}
		}

		public long DateCurrencyStart
		{
			get
			{
				return m_dateCurrencyStart;
			}
			set
			{
				m_dateCurrencyStart = value;
			}
		}

		public long DateCurrencyEnd
		{
			get
			{
				return m_dateCurrencyEnd;
			}
			set
			{
				m_dateCurrencyEnd = value;
			}
		}

		public PostDOBCurrencyRequest()
		{
			m_dateOfBirth = 0L;
			m_dateCurrencyStart = 0L;
			m_dateCurrencyEnd = 0L;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("dateOfBirth", m_dateOfBirth, false))
			{
				return false;
			}
			if (!objectMap.serialize("dateCurrencyStart", m_dateCurrencyStart, false))
			{
				return false;
			}
			if (!objectMap.serialize("dateCurrencyEnd", m_dateCurrencyEnd, false))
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
			if (!objectMap.deserialize("dateOfBirth", out m_dateOfBirth, false))
			{
				return false;
			}
			if (!objectMap.deserialize("dateCurrencyStart", out m_dateCurrencyStart, false))
			{
				return false;
			}
			if (!objectMap.deserialize("dateCurrencyEnd", out m_dateCurrencyEnd, false))
			{
				return false;
			}
			return true;
		}

		public static PostDOBCurrencyRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			PostDOBCurrencyRequest postDOBCurrencyRequest = new PostDOBCurrencyRequest();
			if (!postDOBCurrencyRequest.deserialize(objectMap))
			{
				return null;
			}
			return postDOBCurrencyRequest;
		}
	}
}
