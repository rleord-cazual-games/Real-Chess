namespace CTNetTypes
{
	public class RewardDef : HLNetSerializableObject
	{
		private string m_productId;

		private int m_quantity;

		public string ProductId
		{
			get
			{
				return m_productId;
			}
			set
			{
				m_productId = value;
			}
		}

		public int Quantity
		{
			get
			{
				return m_quantity;
			}
			set
			{
				m_quantity = value;
			}
		}

		public RewardDef()
		{
			m_productId = null;
			m_quantity = 0;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("productId", m_productId, false))
			{
				return false;
			}
			if (!objectMap.serialize("quantity", m_quantity, false))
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
			if (!objectMap.deserialize("productId", out m_productId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("quantity", out m_quantity, false))
			{
				return false;
			}
			return true;
		}

		public static RewardDef fromObject(HLNetObjectMapInterface objectMap)
		{
			RewardDef rewardDef = new RewardDef();
			if (!rewardDef.deserialize(objectMap))
			{
				return null;
			}
			return rewardDef;
		}
	}
}
