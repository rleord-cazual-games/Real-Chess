using UnityEngine;

namespace SonicDash.Sprites
{
	public class SpriteSellPrices : MonoBehaviour
	{
		[SerializeField]
		private int[] m_durableSellPrices;

		[SerializeField]
		private int[] m_consumableSellPrices;

		public int GetDurableSellPrice(int level)
		{
			if (level < m_durableSellPrices.Length)
			{
				return m_durableSellPrices[level];
			}
			if (m_durableSellPrices.Length > 0)
			{
				return m_durableSellPrices[0];
			}
			return 0;
		}

		public int GetConsumableSellPrice(int rank)
		{
			if (rank < m_consumableSellPrices.Length)
			{
				return m_consumableSellPrices[rank];
			}
			if (m_consumableSellPrices.Length > 0)
			{
				return m_consumableSellPrices[0];
			}
			return 0;
		}
	}
}
