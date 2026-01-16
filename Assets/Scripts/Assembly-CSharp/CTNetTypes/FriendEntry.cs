namespace CTNetTypes
{
	public class FriendEntry : HLNetSerializableObject
	{
		public enum FriendType
		{
			Facebook = 0,
			Gamecenter = 1
		}

		private int m_type;

		private string m_friendId;

		public int Type
		{
			get
			{
				return m_type;
			}
			set
			{
				m_type = value;
			}
		}

		public string FriendId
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

		public FriendEntry()
		{
			m_type = 0;
			m_friendId = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("type", m_type, false))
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
			if (!objectMap.deserialize("type", out m_type, false))
			{
				return false;
			}
			if (!objectMap.deserialize("friendId", out m_friendId, false))
			{
				return false;
			}
			return true;
		}

		public static FriendEntry fromObject(HLNetObjectMapInterface objectMap)
		{
			FriendEntry friendEntry = new FriendEntry();
			if (!friendEntry.deserialize(objectMap))
			{
				return null;
			}
			return friendEntry;
		}
	}
}
