namespace CTNetTypes
{
	public class UpdateFriendsResponse : HLNetSerializableObject
	{
		private int m_status;

		private ActiveFriend[] m_activeFriends;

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

		public ActiveFriend[] ActiveFriends
		{
			get
			{
				return m_activeFriends;
			}
			set
			{
				m_activeFriends = value;
			}
		}

		public UpdateFriendsResponse()
		{
			m_status = 0;
			m_activeFriends = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("activeFriends", m_activeFriends, false))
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
			if (!objectMap.deserialize("activeFriends", out m_activeFriends, false))
			{
				return false;
			}
			return true;
		}

		public static UpdateFriendsResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			UpdateFriendsResponse updateFriendsResponse = new UpdateFriendsResponse();
			if (!updateFriendsResponse.deserialize(objectMap))
			{
				return null;
			}
			return updateFriendsResponse;
		}
	}
}
