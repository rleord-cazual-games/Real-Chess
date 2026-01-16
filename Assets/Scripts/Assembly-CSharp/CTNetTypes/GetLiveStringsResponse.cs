namespace CTNetTypes
{
	public class GetLiveStringsResponse : HLNetSerializableObject
	{
		private int m_status;

		private string m_hash;

		private LiveStringEntry[] m_entries;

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

		public string Hash
		{
			get
			{
				return m_hash;
			}
			set
			{
				m_hash = value;
			}
		}

		public LiveStringEntry[] Entries
		{
			get
			{
				return m_entries;
			}
			set
			{
				m_entries = value;
			}
		}

		public GetLiveStringsResponse()
		{
			m_status = 0;
			m_hash = null;
			m_entries = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("hash", m_hash, false))
			{
				return false;
			}
			if (!objectMap.serialize("entries", m_entries, false))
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
			if (!objectMap.deserialize("hash", out m_hash, false))
			{
				return false;
			}
			if (!objectMap.deserialize("entries", out m_entries, false))
			{
				return false;
			}
			return true;
		}

		public static GetLiveStringsResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			GetLiveStringsResponse getLiveStringsResponse = new GetLiveStringsResponse();
			if (!getLiveStringsResponse.deserialize(objectMap))
			{
				return null;
			}
			return getLiveStringsResponse;
		}
	}
}
