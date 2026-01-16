namespace CTNetTypes
{
	public class PlayerSnapshot : HLNetSerializableObject
	{
		private long m_playerData1;

		private long m_playerData2;

		public long PlayerData1
		{
			get
			{
				return m_playerData1;
			}
			set
			{
				m_playerData1 = value;
			}
		}

		public long PlayerData2
		{
			get
			{
				return m_playerData2;
			}
			set
			{
				m_playerData2 = value;
			}
		}

		public PlayerSnapshot()
		{
			m_playerData1 = 0L;
			m_playerData2 = 0L;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("playerData1", m_playerData1, false))
			{
				return false;
			}
			if (!objectMap.serialize("playerData2", m_playerData2, false))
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
			if (!objectMap.deserialize("playerData1", out m_playerData1, false))
			{
				return false;
			}
			if (!objectMap.deserialize("playerData2", out m_playerData2, false))
			{
				return false;
			}
			return true;
		}

		public static PlayerSnapshot fromObject(HLNetObjectMapInterface objectMap)
		{
			PlayerSnapshot playerSnapshot = new PlayerSnapshot();
			if (!playerSnapshot.deserialize(objectMap))
			{
				return null;
			}
			return playerSnapshot;
		}
	}
}
