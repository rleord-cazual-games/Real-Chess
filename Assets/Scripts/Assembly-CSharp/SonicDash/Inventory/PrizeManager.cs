using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.Sprites;
using SonicDash.UI;
using UnityEngine;

namespace SonicDash.Inventory
{
	public class PrizeManager : MonoSingleton<PrizeManager>
	{
		public class PrizeLogItem
		{
			public string ProductId { get; set; }

			public int Quantity { get; set; }

			public Vendor.RewardContext Context { get; set; }
		}

		private List<PrizeLogItem> m_prizeLog = new List<PrizeLogItem>();

		public List<PrizeLogItem> PrizeLog
		{
			get
			{
				return m_prizeLog;
			}
		}

		public void ResetPrizeLog()
		{
			PrizeLog.Clear();
		}

		protected override void Awake()
		{
			base.Awake();
		}

		public void AwardPrize(string productId, int prizeValue, bool show_popup, PlayerStateWriter writer)
		{
			AwardPrizeType(productId, prizeValue, writer, show_popup);
		}

		public UnityEngine.Sprite ProductIdToPrizeImage(string productId)
		{
			return MonoSingleton<PrizeBoxManager>.Instance.GetPrizeBoxSprite(productId);
		}

		public string ProductIdToPrizeText(string productId)
		{
			return MonoSingleton<PrizeBoxManager>.Instance.GetPrizeBoxName(productId);
		}

		public LanguageStringIdentifier ProductIdToPrizeTextIdentifier(string productId)
		{
			return MonoSingleton<PrizeBoxManager>.Instance.GetPrizeBoxNameIdentifier(productId);
		}

		private void AwardPrizeType(string productId, int prizeValue, PlayerStateWriter writer, bool show_popup)
		{
			Vendor.RewardContext rewardContext = null;
			Vendor.OnPurchaseComplete callback = null;
			rewardContext = new Vendor.RewardContext(productId);
			rewardContext.Quantity = prizeValue;
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(productId);
			if (product == null)
			{
				return;
			}
			switch (product.Category)
			{
			case VendorProduct.ProductCategory.Sprite:
				if (show_popup)
				{
					callback = AwardSpritePopup;
				}
				break;
			case VendorProduct.ProductCategory.VIP:
			{
				VendorProduct product2 = MonoSingleton<Vendor>.Instance.GetProduct(productId);
				prizeValue = product2.GetQuantityOfItem("VIPMode");
				break;
			}
			}
			PrizeLogItem prizeLogItem = new PrizeLogItem();
			prizeLogItem.ProductId = productId;
			prizeLogItem.Quantity = prizeValue;
			prizeLogItem.Context = rewardContext;
			m_prizeLog.Add(prizeLogItem);
			if (rewardContext != null)
			{
				MonoSingleton<Vendor>.Instance.RewardContent(rewardContext, writer, callback, "Prize" + productId);
			}
		}

		private bool AwardSpritePopup(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success)
			{
				SpriteDropDialog.SpriteWon = (SpriteInstance)context.Metadata;
				SpriteDropDialog.AwardingFTUESprite = false;
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.sprite_drop_dialog);
			}
			return true;
		}
	}
}
