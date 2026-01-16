namespace CTNetTypes
{
	public class CheckNameResponse : HLNetSerializableObject
	{
		public enum CheckFlags
		{
			Exists = 1,
			Profanity = 2
		}

		private int m_status;

		private int m_result;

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

		public int Result
		{
			get
			{
				return m_result;
			}
			set
			{
				m_result = value;
			}
		}

		public CheckNameResponse()
		{
			m_status = 0;
			m_result = 0;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("result", m_result, false))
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
			if (!objectMap.deserialize("result", out m_result, false))
			{
				return false;
			}
			return true;
		}

		public static CheckNameResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			CheckNameResponse checkNameResponse = new CheckNameResponse();
			if (!checkNameResponse.deserialize(objectMap))
			{
				return null;
			}
			return checkNameResponse;
		}
	}
}
