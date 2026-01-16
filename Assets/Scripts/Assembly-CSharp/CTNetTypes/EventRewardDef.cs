namespace CTNetTypes
{
	public class EventRewardDef : HLNetSerializableObject
	{
		private int m_threshold;

		private RewardDef[] m_rewardList;

		public int Threshold
		{
			get
			{
				return m_threshold;
			}
			set
			{
				m_threshold = value;
			}
		}

		public RewardDef[] RewardList
		{
			get
			{
				return m_rewardList;
			}
			set
			{
				m_rewardList = value;
			}
		}

		public EventRewardDef()
		{
			m_threshold = 0;
			m_rewardList = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("threshold", m_threshold, false))
			{
				return false;
			}
			if (!objectMap.serialize("rewardList", m_rewardList, false))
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
			if (!objectMap.deserialize("threshold", out m_threshold, false))
			{
				return false;
			}
			if (!objectMap.deserialize("rewardList", out m_rewardList, false))
			{
				return false;
			}
			return true;
		}

		public static EventRewardDef fromObject(HLNetObjectMapInterface objectMap)
		{
			EventRewardDef eventRewardDef = new EventRewardDef();
			if (!eventRewardDef.deserialize(objectMap))
			{
				return null;
			}
			return eventRewardDef;
		}
	}
}
