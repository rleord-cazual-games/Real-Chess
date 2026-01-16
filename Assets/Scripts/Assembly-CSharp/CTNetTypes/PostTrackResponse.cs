namespace CTNetTypes
{
	public class PostTrackResponse : HLNetSerializableObject
	{
		private int m_status;

		private long m_trackId;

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

		public long TrackId
		{
			get
			{
				return m_trackId;
			}
			set
			{
				m_trackId = value;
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

		public PostTrackResponse()
		{
			m_status = 0;
			m_trackId = 0L;
			m_authenticationToken = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("trackId", m_trackId, false))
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
			if (!objectMap.deserialize("trackId", out m_trackId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("authenticationToken", out m_authenticationToken, false))
			{
				return false;
			}
			return true;
		}

		public static PostTrackResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			PostTrackResponse postTrackResponse = new PostTrackResponse();
			if (!postTrackResponse.deserialize(objectMap))
			{
				return null;
			}
			return postTrackResponse;
		}
	}
}
