namespace CTNetTypes
{
	public class PostTrackInviteRequest : HLNetSerializableObject
	{
		private string m_invitedId;

		private long m_timestamp;

		private long m_marker;

		public string InvitedId
		{
			get
			{
				return m_invitedId;
			}
			set
			{
				m_invitedId = value;
			}
		}

		public long Timestamp
		{
			get
			{
				return m_timestamp;
			}
			set
			{
				m_timestamp = value;
			}
		}

		public long Marker
		{
			get
			{
				return m_marker;
			}
			set
			{
				m_marker = value;
			}
		}

		public PostTrackInviteRequest()
		{
			m_invitedId = null;
			m_timestamp = 0L;
			m_marker = 0L;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("invitedId", m_invitedId, false))
			{
				return false;
			}
			if (!objectMap.serialize("timestamp", m_timestamp, false))
			{
				return false;
			}
			if (!objectMap.serialize("marker", m_marker, false))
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
			if (!objectMap.deserialize("invitedId", out m_invitedId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("timestamp", out m_timestamp, false))
			{
				return false;
			}
			if (!objectMap.deserialize("marker", out m_marker, false))
			{
				return false;
			}
			return true;
		}

		public static PostTrackInviteRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			PostTrackInviteRequest postTrackInviteRequest = new PostTrackInviteRequest();
			if (!postTrackInviteRequest.deserialize(objectMap))
			{
				return null;
			}
			return postTrackInviteRequest;
		}
	}
}
