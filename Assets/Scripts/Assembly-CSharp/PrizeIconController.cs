using UnityEngine;

public class PrizeIconController : MonoBehaviour
{
	[SerializeField]
	private GameObject m_goldRingIcon;

	[SerializeField]
	private GameObject m_redRingIcon;

	[SerializeField]
	private GameObject m_xpIcon;

	[SerializeField]
	private GameObject m_vipIcon;

	public void RefreshImageWithType(VendorProduct.ProductCategory PrizeType)
	{
		if (m_goldRingIcon != null && m_redRingIcon != null && m_xpIcon != null && m_vipIcon != null)
		{
			m_goldRingIcon.SetActive(false);
			m_redRingIcon.SetActive(false);
			m_xpIcon.SetActive(false);
			m_vipIcon.SetActive(false);
			switch (PrizeType)
			{
			case VendorProduct.ProductCategory.GoldRing:
				m_goldRingIcon.SetActive(true);
				break;
			case VendorProduct.ProductCategory.RedRing:
				m_redRingIcon.SetActive(true);
				break;
			case VendorProduct.ProductCategory.XP:
				m_xpIcon.SetActive(true);
				break;
			case VendorProduct.ProductCategory.VIP:
				m_vipIcon.SetActive(true);
				break;
			case VendorProduct.ProductCategory.Sprite:
			case VendorProduct.ProductCategory.PrizeBox:
				break;
			}
		}
	}
}
