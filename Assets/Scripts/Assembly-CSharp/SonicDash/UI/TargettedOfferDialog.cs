using Hardlight.Localisation;
using SonicDash.Analytics;
using UnityEngine;

namespace SonicDash.UI
{
	public class TargettedOfferDialog : DialogPage
	{
		[DefaultPropertyValue("SPECIAL OFFER!")]
		public string Title { get; private set; }

		public string ProductId { get; private set; }

		[DefaultPropertyValue("Product Name")]
		public string ProductName { get; private set; }

		[DefaultPropertyValue("Product Description")]
		public string ProductDescription { get; private set; }

		public bool IsRedRingPurchase { get; private set; }

		[DefaultPropertyValue("$99.99")]
		public string PurchaseCostString { get; private set; }

		public Sprite BannerImage { get; private set; }

		public bool HasBonus { get; private set; }

		[DefaultPropertyValue("99%")]
		public string BonusText { get; private set; }

		protected override void Awake()
		{
			base.Awake();
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			int num = 0;
			TargettedOfferManager.Offer currentOffer = MonoSingleton<TargettedOfferManager>.Instance.CurrentOffer;
			if (currentOffer != null)
			{
				ProductId = currentOffer.ProductId;
				num = currentOffer.Discount;
			}
			Title = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TIMED_OFFERS_TITLE);
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(ProductId);
			BannerImage = product.StoreImage;
			PurchaseCostString = product.GetFormattedCost();
			IsRedRingPurchase = !product.IsAppStoreProduct();
			ProductName = HLLanguage.Strings.GetString(product.StoreDescription);
			HasBonus = num != 0;
			if (HasBonus)
			{
				BonusText = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.BONUS_DISCOUNT_AMOUNT), num);
			}
			int quantityOfItem = product.GetQuantityOfItem("GoldRings");
			int quantityOfItem2 = product.GetQuantityOfItem("RedStarRings");
			if (quantityOfItem > 0 && quantityOfItem2 == 0)
			{
				ProductDescription = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.STORE_BUNDLE_DESCRIPTION_GOLD), quantityOfItem);
			}
			else if (quantityOfItem == 0 && quantityOfItem2 > 0)
			{
				ProductDescription = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.STORE_BUNDLE_DESCRIPTION_RSR), quantityOfItem2);
			}
			else if (quantityOfItem > 0 && quantityOfItem2 > 0)
			{
				ProductDescription = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.STORE_BUNDLE_DESCRIPTION_MIXED), quantityOfItem2, quantityOfItem);
			}
			else
			{
				ProductDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.STORE_BUNDLE_DESCRIPTION_GENERIC);
			}
		}

		public override void Hide()
		{
			base.Hide();
		}

		protected override void HideComplete()
		{
			base.HideComplete();
		}

		public void OnCancelButtonPressed()
		{
			TargettedOfferManager.Offer currentOffer = MonoSingleton<TargettedOfferManager>.Instance.CurrentOffer;
			Telemetry.A28_TargettedOfferAction("Offer Dismissed", currentOffer.ProductId, currentOffer.isBlank);
			Close();
		}

		public void OnBuyButtonPressed()
		{
			TargettedOfferManager.Offer currentOffer = MonoSingleton<TargettedOfferManager>.Instance.CurrentOffer;
			Telemetry.A28_TargettedOfferAction("Offer Accepted", currentOffer.ProductId, currentOffer.isBlank);
			Close();
			MonoSingleton<Vendor>.Instance.AttemptPurchase(currentOffer.ProductId, 0, true, PurchaseCallback);
		}

		private bool PurchaseCallback(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success)
			{
				writer.PlayerState.IncreaseTargettedOfferPurchaseHistory(MonoSingleton<TargettedOfferManager>.Instance.CurrentOffer.ProductId);
			}
			return true;
		}
	}
}
