namespace CTNetTypes
{
	public class PostDOBCurrencyResponse : HLNetSerializableObject
	{
		private int m_status;

		private string m_authenticationToken;

		public int Status
		{
			get
			{
				return m_status;
			}
			set
			{
				m_status = value;
			}
		}

		public string AuthenticationToken
		{
			get
			{
				return m_authenticationToken;
			}
			set
			{
				m_authenticationToken = value;
			}
		}

		public PostDOBCurrencyResponse()
		{
			m_status = 0;
			m_authenticationToken = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("authenticationToken", m_authenticationToken, false))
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
			if (!objectMap.deserialize("status", out m_status, false))
			{
				return false;
			}
			if (!objectMap.deserialize("authenticationToken", out m_authenticationToken, false))
			{
				return false;
			}
			return true;
		}

		public static PostDOBCurrencyResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			PostDOBCurrencyResponse postDOBCurrencyResponse = new PostDOBCurrencyResponse();
			if (!postDOBCurrencyResponse.deserialize(objectMap))
			{
				return null;
			}
			return postDOBCurrencyResponse;
		}
	}
}
