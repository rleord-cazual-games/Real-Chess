using Hardlight.Localisation;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class CurrencyShortfallDialog : DialogPage
	{
		public delegate void OnCurrencyShortfallComplete(bool success);

		private VendorProduct m_product;

		private OnCurrencyShortfallComplete m_callback;

		private LanguageStringIdentifier m_descriptionId;

		private bool m_bBuyingRedRings;

		[SerializeField]
		private GameObject m_buyWithRedRings;

		[SerializeField]
		private GameObject m_buyWithMoney;

		[SerializeField]
		private Text m_titleText;

		[SerializeField]
		private Text m_infoText;

		[SerializeField]
		private Image m_productIcon;

		public int RedRings
		{
			get
			{
				if (m_product != null)
				{
					return m_product.GetQuantityOfItem("RedStarRings");
				}
				return 0;
			}
			set
			{
			}
		}

		public int Rings
		{
			get
			{
				if (m_product != null)
				{
					return m_product.GetQuantityOfItem("GoldRings");
				}
				return 0;
			}
			set
			{
			}
		}

		public string Price
		{
			get
			{
				if (m_product != null)
				{
					return m_product.GetFormattedCost();
				}
				return "Boom";
			}
			set
			{
			}
		}

		public string Description
		{
			get
			{
				if (m_descriptionId != LanguageStringIdentifier.None && HLLanguage.Strings != null)
				{
					return HLLanguage.Strings.GetString(m_descriptionId);
				}
				return string.Empty;
			}
			set
			{
			}
		}

		public string Contents
		{
			get
			{
				if (HLLanguage.Strings != null)
				{
					string format = HLLanguage.Strings.GetString((!m_bBuyingRedRings) ? LanguageStringIdentifier.LABEL_CONTENTS_RING_BUNDLE : LanguageStringIdentifier.LABEL_CONTENTS_RED_STAR_RING_BUNDLE);
					int quantityOfItem = m_product.GetQuantityOfItem((!m_bBuyingRedRings) ? "GoldRings" : "RedStarRings");
					return string.Format(format, quantityOfItem);
				}
				return "11 Red Rings";
			}
			set
			{
			}
		}

		public void SetPurchase(VendorProduct product, OnCurrencyShortfallComplete callback)
		{
			m_product = product;
			m_callback = callback;
			if (m_buyWithRedRings != null)
			{
				bool active = false;
				if (m_product.PurchaseType == VendorProduct.ProductType.InGame)
				{
					int cost;
					VendorProduct.ProductCost.Type type;
					m_product.CalculateCost(0, out cost, out type);
					if (type == VendorProduct.ProductCost.Type.RedStarRings)
					{
						active = true;
					}
				}
				m_buyWithRedRings.SetActive(active);
			}
			if (m_buyWithMoney != null)
			{
				m_buyWithMoney.SetActive(m_product.PurchaseType == VendorProduct.ProductType.InAppPurchase);
			}
			m_descriptionId = product.StoreDescription;
			m_productIcon.sprite = product.StoreImage;
			m_bBuyingRedRings = false;
			if (m_product.ContainsItems("RedStarRings", 1))
			{
				m_bBuyingRedRings = true;
			}
			if (m_titleText != null)
			{
				if (m_bBuyingRedRings)
				{
					m_titleText.text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_NOT_ENOUGH_RED_STAR_RINGS);
				}
				else
				{
					m_titleText.text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_NOT_ENOUGH_RINGS);
				}
			}
			if (m_infoText != null)
			{
				if (m_bBuyingRedRings)
				{
					m_infoText.text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_BUY_RED_STAR_RING_PACK);
				}
				else
				{
					m_infoText.text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_BUY_RING_PACK);
				}
			}
		}

		public void ConfirmPurchase()
		{
			Close();
			if (!(m_product != null))
			{
				return;
			}
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext(m_product.ProductID);
			purchaseContext.IsAutoSuggestedPurchase = true;
			purchaseContext.PromptWhenShortOfFunds = true;
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, delegate(bool success, PlayerStateWriter w, Vendor.VendorContext vendorContext)
			{
				if (vendorContext.ProductID == m_product.ProductID && m_callback != null)
				{
					m_callback(success);
				}
				return true;
			});
		}

		public void CancelPurchase()
		{
			Close();
			if (m_callback != null)
			{
				m_callback(false);
			}
		}
	}
}
