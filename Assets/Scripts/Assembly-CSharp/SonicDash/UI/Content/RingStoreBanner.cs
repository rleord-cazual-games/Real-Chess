using System;
using Hardlight.Localisation;
using Hardlight.UI;
using SonicDash.Vip;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class RingStoreBanner : MonoBehaviour
	{
		[SerializeField]
		public Hardlight.UI.Gradient m_bannerToColour;

		public string ProductId { get; private set; }

		[DefaultPropertyValue("Product Name")]
		public string ProductName { get; private set; }

		[DefaultPropertyValue("Product Description")]
		public string ProductDescription { get; private set; }

		public bool IsRedRingPurchase { get; private set; }

		[DefaultPropertyValue("$XX.XX")]
		public string PurchaseCostString { get; private set; }

		public Sprite BannerImage { get; private set; }

		public bool HasBonus { get; private set; }

		public bool IsGoldRingProduct { get; private set; }

		public bool IsRedRingProduct { get; private set; }

		[DefaultPropertyValue("10% Discount")]
		public string BonusText { get; private set; }

		public bool HasHighlight { get; private set; }

		public string HighlightText { get; private set; }

		public bool IsVipBanner
		{
			get
			{
				if (IsVipProduct)
				{
					return MonoSingleton<VipManager>.Instance.IsVip;
				}
				return false;
			}
			private set
			{
			}
		}

		public bool IsVipProduct
		{
			get
			{
				return ProductId == "VIPModePaid" || ProductId == "VIPModePaidFirstTime";
			}
			private set
			{
			}
		}

		public string VipTimeRemaining
		{
			get
			{
				if (MonoSingleton<VipManager>.Instance != null && MonoSingleton<VipManager>.Instance.IsVip)
				{
					DateTime dateTime = PlayerState.Instance.VipSubscriptionDate.AddHours(PlayerState.Instance.VipDurationHours);
					return (dateTime - DateTime.Now).Days.ToString();
				}
				return "0";
			}
			private set
			{
			}
		}

		public void Setup(string productId, int discount, LanguageStringIdentifier highlightText)
		{
			ProductId = productId;
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(ProductId);
			BannerImage = product.StoreImage;
			PurchaseCostString = product.GetFormattedCost();
			IsRedRingPurchase = !product.IsAppStoreProduct();
			ProductName = HLLanguage.Strings.GetString(product.StoreDescription);
			HasBonus = discount != 0;
			if (HasBonus)
			{
				BonusText = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_STORE_RSR_EXTRA), HLLanguage.Utilities.FormatNumber(discount));
			}
			HasHighlight = highlightText != LanguageStringIdentifier.None;
			if (HasHighlight)
			{
				HighlightText = HLLanguage.Strings.GetString(highlightText);
			}
			int quantityOfItem = product.GetQuantityOfItem("GoldRings");
			int quantityOfItem2 = product.GetQuantityOfItem("RedStarRings");
			IsGoldRingProduct = quantityOfItem > 0;
			IsRedRingProduct = quantityOfItem2 > 0;
			if (product.Category == VendorProduct.ProductCategory.VIP)
			{
				switch (UnityEngine.Random.Range(0, 3))
				{
				case 0:
					ProductDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_VIP_BENEFIT_03_ALT);
					break;
				case 1:
					ProductDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_VIP_BENEFIT_02);
					break;
				default:
					ProductDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_VIP_BENEFIT_01);
					break;
				}
			}
			else if (quantityOfItem > 0 && quantityOfItem2 == 0)
			{
				ProductDescription = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.STORE_BUNDLE_DESCRIPTION_GOLD_ALT), HLLanguage.Utilities.FormatNumber(quantityOfItem));
			}
			else if (quantityOfItem == 0 && quantityOfItem2 > 0)
			{
				ProductDescription = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.STORE_BUNDLE_DESCRIPTION_RSR_ALT), HLLanguage.Utilities.FormatNumber(quantityOfItem2));
			}
			else if (quantityOfItem > 0 && quantityOfItem2 > 0)
			{
				ProductDescription = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.STORE_BUNDLE_DESCRIPTION_MIXED), HLLanguage.Utilities.FormatNumber(quantityOfItem2), HLLanguage.Utilities.FormatNumber(quantityOfItem));
			}
			else
			{
				ProductDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.STORE_BUNDLE_DESCRIPTION_GENERIC);
			}
		}

		public void Buy()
		{
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext(ProductId);
			purchaseContext.PromptWhenShortOfFunds = true;
			purchaseContext.PurchaseIndex = 0;
			purchaseContext.ShowConfirmDialogForNonIAP = true;
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, null);
		}
	}
}
