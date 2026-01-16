using SonicDash.Events;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class RankingPrizeBoxEntry : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_redRingsIcon;

		[SerializeField]
		private GameObject m_goldRingsIcon;

		[SerializeField]
		private GameObject m_sprintIcon;

		[SerializeField]
		private PropertyReference m_amountText;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void Setup(SonicDash.Events.Event rankingEvent, int awardIndex)
		{
			EventReward rankingReward = rankingEvent.GetRankingReward(awardIndex);
			string theType = "GoldRing";
			int quantity = 0;
			if (rankingReward != null)
			{
				rankingReward.GetTopPrize(out theType, out quantity);
			}
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(theType);
			switch (product.Category)
			{
			case VendorProduct.ProductCategory.GoldRing:
				if (m_goldRingsIcon != null)
				{
					m_goldRingsIcon.SetActive(true);
				}
				if (m_redRingsIcon != null)
				{
					m_redRingsIcon.SetActive(false);
				}
				if (m_sprintIcon != null)
				{
					m_sprintIcon.SetActive(false);
				}
				break;
			case VendorProduct.ProductCategory.RedRing:
				if (m_goldRingsIcon != null)
				{
					m_goldRingsIcon.SetActive(false);
				}
				if (m_redRingsIcon != null)
				{
					m_redRingsIcon.SetActive(true);
				}
				if (m_sprintIcon != null)
				{
					m_sprintIcon.SetActive(false);
				}
				break;
			case VendorProduct.ProductCategory.Sprite:
				if (m_goldRingsIcon != null)
				{
					m_goldRingsIcon.SetActive(false);
				}
				if (m_redRingsIcon != null)
				{
					m_redRingsIcon.SetActive(false);
				}
				if (m_sprintIcon != null)
				{
					m_sprintIcon.SetActive(true);
				}
				break;
			}
			if (m_amountText != null)
			{
				m_amountText.Set(quantity.ToString());
			}
		}
	}
}
