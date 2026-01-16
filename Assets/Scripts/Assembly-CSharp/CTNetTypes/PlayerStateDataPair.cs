namespace CTNetTypes
{
	public class PlayerStateDataPair : HLNetSerializableObject
	{
		private string m_k;

		private string m_v;

		public string K
		{
			get
			{
				return m_k;
			}
			set
			{
				m_k = value;
			}
		}

		public string V
		{
			get
			{
				return m_v;
			}
			set
			{
				m_v = value;
			}
		}

		public PlayerStateDataPair()
		{
			m_k = null;
			m_v = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("k", m_k, false))
			{
				return false;
			}
			if (!objectMap.serialize("v", m_v, false))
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
			if (!objectMap.deserialize("k", out m_k, false))
			{
				return false;
			}
			if (!objectMap.deserialize("v", out m_v, false))
			{
				return false;
			}
			return true;
		}

		public static PlayerStateDataPair fromObject(HLNetObjectMapInterface objectMap)
		{
			PlayerStateDataPair playerStateDataPair = new PlayerStateDataPair();
			if (!playerStateDataPair.deserialize(objectMap))
			{
				return null;
			}
			return playerStateDataPair;
		}
	}
}
