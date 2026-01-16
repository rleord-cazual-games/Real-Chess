using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class InboxPrizeIcon : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_goldRingIcon;

		[SerializeField]
		private GameObject m_redRingIcon;

		[SerializeField]
		private GameObject m_customIcon;

		[SerializeField]
		private Image m_customImage;

		[SerializeField]
		private GameObject m_xpIcon;

		[SerializeField]
		private GameObject m_vipIcon;

		[SerializeField]
		private Text m_prizeLabel;

		public Sprite CustomSprite { get; set; }

		public VendorProduct.ProductCategory PrizeType { get; set; }

		public string PrizeText { get; set; }

		private void OnEnable()
		{
			if (PrizeType == VendorProduct.ProductCategory.XP)
			{
				HLEventDispatch.GenerateEvent("OnPauseXP", false);
			}
		}

		public void Refresh()
		{
			m_goldRingIcon.SetActive(false);
			m_redRingIcon.SetActive(false);
			m_customIcon.SetActive(false);
			m_xpIcon.SetActive(false);
			m_vipIcon.SetActive(false);
			switch (PrizeType)
			{
			case VendorProduct.ProductCategory.GoldRing:
				ActivateAndSetLabel(m_goldRingIcon, PrizeText);
				break;
			case VendorProduct.ProductCategory.RedRing:
				ActivateAndSetLabel(m_redRingIcon, PrizeText);
				break;
			case VendorProduct.ProductCategory.Character:
				m_customImage.sprite = CustomSprite;
				ActivateAndSetLabel(m_customIcon, PrizeText);
				break;
			case VendorProduct.ProductCategory.Sprite:
				m_customImage.sprite = CustomSprite;
				ActivateAndSetLabel(m_customIcon, PrizeText);
				break;
			case VendorProduct.ProductCategory.XP:
				ActivateAndSetLabel(m_xpIcon, PrizeText);
				break;
			case VendorProduct.ProductCategory.VIP:
				ActivateAndSetLabel(m_vipIcon, PrizeText);
				break;
			case VendorProduct.ProductCategory.PrizeBox:
				break;
			}
		}

		private void ActivateAndSetLabel(GameObject icon, string text)
		{
			icon.SetActive(true);
			if (m_prizeLabel != null)
			{
				m_prizeLabel.text = text;
			}
		}
	}
}
