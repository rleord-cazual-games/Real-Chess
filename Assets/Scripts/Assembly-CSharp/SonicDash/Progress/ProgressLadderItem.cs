using System;
using System.Collections.Generic;

namespace SonicDash.Progress
{
	[Serializable]
	public class ProgressLadderItem
	{
		public int m_xpThreshold;

		public int m_levelXpMin;

		public int m_levelXpMax;

		public float m_levelMultiplier;

		public List<ProgressLadderReward> m_levelRewardList = new List<ProgressLadderReward>();

		public ProgressLadderManager.RewardType GetHighestPriorityReward(int level)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			for (int i = 0; i < m_levelRewardList.Count; i++)
			{
				if (m_levelRewardList[i].m_rewardType == ProgressLadderManager.RewardType.Feature)
				{
					flag = true;
				}
				if (m_levelRewardList[i].m_rewardType == ProgressLadderManager.RewardType.CharacterAvailability)
				{
					flag2 = true;
				}
				if (m_levelRewardList[i].m_rewardType == ProgressLadderManager.RewardType.PrizeBox)
				{
					flag3 = true;
				}
			}
			if (flag)
			{
				return ProgressLadderManager.RewardType.Feature;
			}
			if (flag2)
			{
				return ProgressLadderManager.RewardType.CharacterAvailability;
			}
			if (flag3)
			{
				return ProgressLadderManager.RewardType.PrizeBox;
			}
			return ProgressLadderManager.RewardType.None;
		}
	}
}
