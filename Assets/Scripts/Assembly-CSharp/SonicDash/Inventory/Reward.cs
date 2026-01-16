using UnityEngine;

namespace SonicDash.Inventory
{
	public class Reward : MonoBehaviour
	{
		[SerializeField]
		private string m_productId;

		[SerializeField]
		private int m_integer;

		public string ProductID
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

		public int RewardInteger
		{
			get
			{
				return m_integer;
			}
			set
			{
				m_integer = value;
			}
		}

		public void Award(bool popup)
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("Reward Award"))
			{
				Award(popup, writer);
			}
		}

		public void Award(bool popup, PlayerStateWriter writer)
		{
			MonoSingleton<PrizeManager>.Instance.AwardPrize(ProductID, m_integer, popup, writer);
		}
	}
}
