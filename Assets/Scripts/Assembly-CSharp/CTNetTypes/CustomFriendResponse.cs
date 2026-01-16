namespace CTNetTypes
{
	public class CustomFriendResponse : HLNetSerializableObject
	{
		public enum FriendResultCode
		{
			OK = 1,
			NotFound = 2,
			FriendsLimitReached = 3,
			FriendAlreadyInList = 4
		}

		private int m_status;

		private int m_result;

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

		public CustomFriendResponse()
		{
			m_status = 0;
			m_result = 0;
			m_activeFriends = null;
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
			if (!objectMap.serialize("activeFriends", m_activeFriends, true))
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
			if (!objectMap.deserialize("activeFriends", out m_activeFriends, true))
			{
				return false;
			}
			return true;
		}

		public static CustomFriendResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			CustomFriendResponse customFriendResponse = new CustomFriendResponse();
			if (!customFriendResponse.deserialize(objectMap))
			{
				return null;
			}
			return customFriendResponse;
		}
	}
}
