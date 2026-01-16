namespace CTNetTypes
{
	public class UpdateFriendsRequest : HLNetSerializableObject
	{
		private long m_friendListsHash;

		private FriendEntry[] m_socialFriends;

		public long FriendListsHash
		{
			get
			{
				return m_friendListsHash;
			}
			set
			{
				m_friendListsHash = value;
			}
		}

		public FriendEntry[] SocialFriends
		{
			get
			{
				return m_socialFriends;
			}
			set
			{
				m_socialFriends = value;
			}
		}

		public UpdateFriendsRequest()
		{
			m_friendListsHash = 0L;
			m_socialFriends = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("friendListsHash", m_friendListsHash, false))
			{
				return false;
			}
			if (!objectMap.serialize("socialFriends", m_socialFriends, false))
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
			if (!objectMap.deserialize("friendListsHash", out m_friendListsHash, false))
			{
				return false;
			}
			if (!objectMap.deserialize("socialFriends", out m_socialFriends, false))
			{
				return false;
			}
			return true;
		}

		public static UpdateFriendsRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			UpdateFriendsRequest updateFriendsRequest = new UpdateFriendsRequest();
			if (!updateFriendsRequest.deserialize(objectMap))
			{
				return null;
			}
			return updateFriendsRequest;
		}
	}
}
