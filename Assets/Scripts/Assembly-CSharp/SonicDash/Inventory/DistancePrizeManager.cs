using UnityEngine;

namespace SonicDash.Inventory
{
	public class DistancePrizeManager : MonoSingleton<DistancePrizeManager>
	{
		[SerializeField]
		private Reward[] m_distancePrizes;

		[SerializeField]
		private int[] m_distanceThresholds;

		public Reward GetDistancePrize(int index)
		{
			if (m_distancePrizes == null)
			{
				return null;
			}
			if (index < m_distancePrizes.Length)
			{
				return m_distancePrizes[index];
			}
			return null;
		}

		public int CalcNextDistancePrizeLevelStart(int currentDistance)
		{
			int result = 0;
			for (int i = 0; i < m_distancePrizes.Length; i++)
			{
				if (m_distanceThresholds[i] > currentDistance)
				{
					return result;
				}
				result = m_distanceThresholds[i];
			}
			return 0;
		}

		public int CalcNextDistancePrizeLevel(int currentDistance)
		{
			for (int i = 0; i < m_distancePrizes.Length; i++)
			{
				if (m_distanceThresholds[i] > currentDistance)
				{
					return m_distanceThresholds[i];
				}
			}
			return 0;
		}

		public Reward GetDistancePrizeForTarget(int target)
		{
			for (int i = 0; i < m_distancePrizes.Length; i++)
			{
				if (m_distanceThresholds[i] == target)
				{
					return m_distancePrizes[i];
				}
			}
			return null;
		}

		public Reward[] GetPrizesForTotalDistance(int from, int to)
		{
			int num = 0;
			for (int i = 0; i < m_distancePrizes.Length; i++)
			{
				if (m_distanceThresholds[i] >= from && m_distanceThresholds[i] <= to)
				{
					num++;
				}
			}
			Reward[] array = new Reward[num];
			num = 0;
			for (int j = 0; j < m_distancePrizes.Length; j++)
			{
				if (m_distanceThresholds[j] >= from && m_distanceThresholds[j] <= to)
				{
					array[num++] = m_distancePrizes[j];
				}
			}
			return array;
		}
	}
}
