namespace CTNetTypes
{
	public class PlayerStateDataPairArray : HLNetSerializableObject
	{
		private PlayerStateDataPair[] m_playerStateData;

		public PlayerStateDataPair[] PlayerStateData
		{
			get
			{
				return m_playerStateData;
			}
			set
			{
				m_playerStateData = value;
			}
		}

		public PlayerStateDataPairArray()
		{
			m_playerStateData = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("playerStateData", m_playerStateData, true))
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
			if (!objectMap.deserialize("playerStateData", out m_playerStateData, true))
			{
				return false;
			}
			return true;
		}

		public static PlayerStateDataPairArray fromObject(HLNetObjectMapInterface objectMap)
		{
			PlayerStateDataPairArray playerStateDataPairArray = new PlayerStateDataPairArray();
			if (!playerStateDataPairArray.deserialize(objectMap))
			{
				return null;
			}
			return playerStateDataPairArray;
		}
	}
}
