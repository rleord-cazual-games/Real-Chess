namespace CTNetTypes
{
	public class CustomFriendRequest : HLNetSerializableObject
	{
		public enum FriendAction
		{
			Add = 1,
			Remove = 2
		}

		private int m_action;

		private string m_friendCode;

		private long m_friendId;

		public int Action
		{
			get
			{
				return m_action;
			}
			set
			{
				m_action = value;
			}
		}

		public string FriendCode
		{
			get
			{
				return m_friendCode;
			}
			set
			{
				m_friendCode = value;
			}
		}

		public long FriendId
		{
			get
			{
				return m_friendId;
			}
			set
			{
				m_friendId = value;
			}
		}

		public CustomFriendRequest()
		{
			m_action = 0;
			m_friendCode = null;
			m_friendId = 0L;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("action", m_action, false))
			{
				return false;
			}
			if (!objectMap.serialize("friendCode", m_friendCode, false))
			{
				return false;
			}
			if (!objectMap.serialize("friendId", m_friendId, false))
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
			if (!objectMap.deserialize("action", out m_action, false))
			{
				return false;
			}
			if (!objectMap.deserialize("friendCode", out m_friendCode, false))
			{
				return false;
			}
			if (!objectMap.deserialize("friendId", out m_friendId, false))
			{
				return false;
			}
			return true;
		}

		public static CustomFriendRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			CustomFriendRequest customFriendRequest = new CustomFriendRequest();
			if (!customFriendRequest.deserialize(objectMap))
			{
				return null;
			}
			return customFriendRequest;
		}
	}
}
