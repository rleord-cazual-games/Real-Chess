namespace CTNetTypes
{
	public class FirstResponse : HLNetSerializableObject
	{
		private int m_status;

		private int m_version;

		private long m_hshake;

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

		public int Version
		{
			get
			{
				return m_version;
			}
			set
			{
				m_version = value;
			}
		}

		public long Hshake
		{
			get
			{
				return m_hshake;
			}
			set
			{
				m_hshake = value;
			}
		}

		public FirstResponse()
		{
			m_status = 0;
			m_version = 0;
			m_hshake = 0L;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("version", m_version, false))
			{
				return false;
			}
			if (!objectMap.serialize("hshake", m_hshake, false))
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
			if (!objectMap.deserialize("version", out m_version, false))
			{
				return false;
			}
			if (!objectMap.deserialize("hshake", out m_hshake, false))
			{
				return false;
			}
			return true;
		}

		public static FirstResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			FirstResponse firstResponse = new FirstResponse();
			if (!firstResponse.deserialize(objectMap))
			{
				return null;
			}
			return firstResponse;
		}
	}
}
