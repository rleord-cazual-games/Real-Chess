using CTNetTypes;

namespace SonicDash.Events
{
	public class EventReward
	{
		private static string SaveProperty_RewardThreshold = "Reward_Threshold";

		private static string SaveProperty_RewardNumRewards = "Reward_NumRewards";

		private static string SaveProperty_RewardType = "Reward_Type";

		private static string SaveProperty_RewardQuantity = "Reward_Quantity";

		private int m_threshold;

		private string[] m_rewards;

		private int[] m_rewardQuanities;

		public int Threshold
		{
			get
			{
				return m_threshold;
			}
		}

		public int NumRewards
		{
			get
			{
				return m_rewards.Length;
			}
		}

		public string GetReward(int index)
		{
			if (index >= 0 && index < m_rewards.Length)
			{
				return m_rewards[index];
			}
			return "GoldRing";
		}

		public int GetRewardQuantity(int index)
		{
			if (index >= 0 && index < m_rewardQuanities.Length)
			{
				return m_rewardQuanities[index];
			}
			return 0;
		}

		public void GetTopPrize(out string theType, out int quantity)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 1; i < m_rewards.Length; i++)
			{
				VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(m_rewards[i]);
				if ((int)product.Category > num2)
				{
					num2 = (int)product.Category;
					num = i;
				}
			}
			if (num >= 0 && num < m_rewards.Length)
			{
				theType = m_rewards[num];
				quantity = m_rewardQuanities[num];
			}
			else
			{
				theType = "GoldRing";
				quantity = 0;
			}
		}

		public void CreateFromServerData(EventRewardDef rewards)
		{
			m_threshold = rewards.Threshold;
			int num = rewards.RewardList.Length;
			m_rewards = new string[num];
			m_rewardQuanities = new int[num];
			for (int i = 0; i < num; i++)
			{
				m_rewards[i] = rewards.RewardList[i].ProductId;
				m_rewardQuanities[i] = rewards.RewardList[i].Quantity;
			}
		}

		public void OnPropertyStoreSave(HLPropertyList propertyList, string rewardName)
		{
			propertyList.AddProperty(rewardName + SaveProperty_RewardThreshold, m_threshold);
			propertyList.AddProperty(rewardName + SaveProperty_RewardNumRewards, m_rewards.Length);
			for (int i = 0; i < m_rewards.Length; i++)
			{
				propertyList.AddProperty(rewardName + SaveProperty_RewardType + i, m_rewards[i]);
				propertyList.AddProperty(rewardName + SaveProperty_RewardQuantity + i, m_rewardQuanities[i]);
			}
		}

		public void OnPropertyStoreLoad(HLPropertyList propertyList, string rewardName)
		{
			if (propertyList.PropertyValid(rewardName + SaveProperty_RewardThreshold))
			{
				m_threshold = propertyList.AsInt(rewardName + SaveProperty_RewardThreshold);
			}
			if (!propertyList.PropertyValid(rewardName + SaveProperty_RewardNumRewards))
			{
				return;
			}
			int num = propertyList.AsInt(rewardName + SaveProperty_RewardNumRewards);
			m_rewards = new string[num];
			m_rewardQuanities = new int[num];
			for (int i = 0; i < num; i++)
			{
				if (propertyList.PropertyValid(rewardName + SaveProperty_RewardType + i))
				{
					m_rewards[i] = propertyList.AsString(rewardName + SaveProperty_RewardType + i);
				}
				if (propertyList.PropertyValid(rewardName + SaveProperty_RewardQuantity + i))
				{
					m_rewardQuanities[i] = propertyList.AsInt(rewardName + SaveProperty_RewardQuantity + i);
				}
			}
		}
	}
}
