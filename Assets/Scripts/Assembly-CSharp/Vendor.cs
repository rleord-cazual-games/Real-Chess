using System.Collections;
using System.Collections.Generic;
using CTNetTypes;
using HLPlugin;
using Hardlight;
using Hardlight.Localisation;
using SonicDash;
using SonicDash.Analytics;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Sprites;
using SonicDash.UI;
using SonicDash.Vip;
using UnityEngine;

public class Vendor : MonoSingleton<Vendor>
{
	public class ProductNames
	{
		public const string GoldRingProductName = "GoldRing";

		public const string RedStarRingProductName = "RedStarRing";

		public const string SpriteProductName = "Sprite";

		public const string SpecificSpriteProductName = "SpecificSprite";

		public const string SpriteDropProductName = "SpriteDrop";

		public const string VIPModePaidProductName = "VIPModePaid";

		public const string VIPModePaidFirstTimeProductName = "VIPModePaidFirstTime";

		public const string SpriteUpgradeProductName = "SpriteUpgrade";

		public const string SpriteInventorySlotProductName = "SpriteRosterSlot";

		public const string SpriteInventoryRowProductName = "SpriteInventoryRow";

		public const string TicketProductName = "Ticket";

		public const string XPProductName = "XP";

		public const string DurableSpriteProductName = "DurableSprite";

		public const string ConsumeableProductName = "ConsumeableSprite";

		public const string CharacterUpgradeName = "CharacterUpgrade";

		public const string ReviveProductName = "Revive";

		public const string ReviveUsedFreeReviveProductName = "Revive_UsedFreeRevive";

		public const string SkipMission = "SkipMission1";

		public const string TurboCharge = "TurboCharge";

		public const string DoubleRings = "DoubleRings";
	}

	public class ProductItems
	{
		public const string GoldRingsItemName = "GoldRings";

		public const string RedStarRingsItemName = "RedStarRings";

		public const string SpriteItemName = "Sprite";

		public const string SpecificSpriteItemName = "SpecificSprite";

		public const string VIPModeItemName = "VIPMode";

		public const string TicketsItemName = "Tickets";

		public const string PrizeBoxItemName = "PrizeBox";

		public const string XPItemName = "XP";
	}

	public abstract class VendorContext
	{
		public string ProductID { get; private set; }

		public int Quantity { get; set; }

		public object Metadata { get; set; }

		public abstract ProvideContentSource Source { get; }

		public VendorContext(string productID)
		{
			ProductID = productID;
			Quantity = 1;
		}
	}

	public class PurchaseContext : VendorContext
	{
		public bool PromptWhenShortOfFunds { get; set; }

		public int PurchaseIndex { get; set; }

		public float PriceMultiplier { get; set; }

		public bool IsAutoSuggestedPurchase { get; set; }

		public bool PayWithIncentivisedAd { get; set; }

		public bool ShowConfirmDialogForNonIAP { get; set; }

		public override ProvideContentSource Source
		{
			get
			{
				return ProvideContentSource.Purchase;
			}
		}

		public PurchaseContext(string productID)
			: base(productID)
		{
			base.Quantity = 1;
			PromptWhenShortOfFunds = true;
			PurchaseIndex = 0;
			PriceMultiplier = 1f;
			IsAutoSuggestedPurchase = false;
			base.Metadata = null;
			PayWithIncentivisedAd = false;
			ShowConfirmDialogForNonIAP = false;
		}
	}

	public class RewardContext : VendorContext
	{
		public override ProvideContentSource Source
		{
			get
			{
				return ProvideContentSource.Reward;
			}
		}

		public RewardContext(string productID)
			: base(productID)
		{
		}
	}

	private class IAPRecord
	{
		public PurchaseContext Context { get; set; }

		public OnPurchaseComplete Callback { get; set; }

		public string Identifier { get; set; }

		public float Timer { get; set; }
	}

	public delegate bool OnPurchaseComplete(bool success, PlayerStateWriter writer, VendorContext context);

	public const string ProductResourcesPath = "Assets/Dash Assets/Products/";

	private bool m_loaded;

	private Dictionary<string, VendorProduct> m_products = new Dictionary<string, VendorProduct>();

	private IAPRecord m_currentIAPPurchase;

	[SerializeField]
	private float m_maxTimeToHonourChainPurchasesAndBlock = 10f;

	public static bool HasRealMoneyPurchaseBeenMadeThisSession { get; private set; }

	private void Start()
	{
		HLEventDispatch.RegisterInterest("ProvideContent", this);
		HLEventDispatch.RegisterInterest("PaymentFailed", this);
		Load();
		HasRealMoneyPurchaseBeenMadeThisSession = false;
	}

	private void Load()
	{
		m_loaded = false;
		VendorProduct[] componentsInChildren = base.gameObject.GetComponentsInChildren<VendorProduct>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].IsAppStoreProduct())
			{
				Store.GetProductState(componentsInChildren[i].AppStoreID);
			}
			m_products.Add(componentsInChildren[i].ProductID, componentsInChildren[i]);
		}
		m_loaded = true;
	}

	public bool AreAllItemsRewardable(string productId)
	{
		VendorProduct product = GetProduct(productId);
		if (product == null)
		{
			return false;
		}
		VendorProduct.ProductCategory category = product.Category;
		if (category == VendorProduct.ProductCategory.Character)
		{
			VendorProduct.ProductItem productItem = product.InventoryItems[0];
			CharacterDefines.Type characterTypeFromString = CharacterDefines.GetCharacterTypeFromString(productItem.InventoryId);
			return !MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(characterTypeFromString);
		}
		return true;
	}

	public VendorProduct GetProduct(string id)
	{
		VendorProduct value;
		if (m_products.TryGetValue(id, out value))
		{
			return value;
		}
		return null;
	}

	public VendorProduct GetProductFromAppStoreID(string appStoreID)
	{
		foreach (KeyValuePair<string, VendorProduct> product in m_products)
		{
			if (product.Value.AppStoreID == appStoreID)
			{
				return product.Value;
			}
		}
		return null;
	}

	public bool CanPurchaseWithIncentivisedAd()
	{
		if (SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.Ads))
		{
			return Ads.IsRewardedReady();
		}
		return false;
	}

	public void RequestIncentivisedAd()
	{
		if (SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.Ads))
		{
			Ads.RequestRewardedVideo();
		}
	}

	private void Update()
	{
		if (m_currentIAPPurchase == null)
		{
			return;
		}
		m_currentIAPPurchase.Timer -= Time.deltaTime;
		if (m_currentIAPPurchase.Timer <= 0f)
		{
			if (m_currentIAPPurchase.Callback != null)
			{
				m_currentIAPPurchase.Callback(false, null, m_currentIAPPurchase.Context);
			}
			ClearCurrentIAPPurchase();
		}
	}

	private void ClearCurrentIAPPurchase()
	{
		if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.purchase_blocker))
		{
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.purchase_blocker);
		}
		m_currentIAPPurchase = null;
	}

	public void AttemptPurchase(string productId, int priceIndex, bool showFundsPrompt, OnPurchaseComplete callback)
	{
		PurchaseContext purchaseContext = new PurchaseContext(productId);
		purchaseContext.PromptWhenShortOfFunds = showFundsPrompt;
		purchaseContext.PurchaseIndex = priceIndex;
		AttemptPurchase(purchaseContext, callback);
	}

	public void AttemptPurchase(PurchaseContext context, OnPurchaseComplete callback)
	{
		StartCoroutine(AttemptPurchaseCoroutine(context, callback));
	}

	private IEnumerator AttemptPurchaseCoroutine(PurchaseContext context, OnPurchaseComplete callback)
	{
		while (!m_loaded)
		{
			yield return null;
		}
		if (context.PayWithIncentivisedAd)
		{
			AttemptPurchaseWithAd(context, callback);
		}
		else
		{
			yield return StartCoroutine(AttemptPurchaseWithCurrencyCoroutine(context, callback));
		}
	}

	private void AttemptPurchaseWithAd(PurchaseContext context, OnPurchaseComplete callback)
	{
		VendorProduct product = GetProduct(context.ProductID);
		if (!(product != null))
		{
			return;
		}
		if (CanPurchaseWithIncentivisedAd())
		{
			Ads.ShowRewarded(delegate(bool success, string provider)
			{
				if (success)
				{
					StartCoroutine(CompleteIncentiviseAdPurchase(product, context.Quantity, context, callback, provider));
				}
				else if (callback != null)
				{
					callback(false, null, context);
				}
			});
		}
		else if (callback != null)
		{
			callback(false, null, context);
		}
	}

	private IEnumerator AttemptPurchaseWithCurrencyCoroutine(PurchaseContext context, OnPurchaseComplete callback)
	{
		VendorProduct product = GetProduct(context.ProductID);
		if (!(product != null))
		{
			yield break;
		}
		if (product.PurchaseType == VendorProduct.ProductType.InGame)
		{
			VendorProduct.ProductCost.Type type;
			int cost;
			product.CalculateCost(context, out cost, out type);
			cost *= context.Quantity;
			switch (type)
			{
			case VendorProduct.ProductCost.Type.RedStarRings:
				if (context.PromptWhenShortOfFunds && PlayerState.Instance.RedStarRings < cost)
				{
					PromptForExtraFunds(VendorProduct.ProductCost.Type.RedStarRings, cost - PlayerState.Instance.RedStarRings, context, callback);
				}
				else if (PlayerState.Instance.RedStarRings >= cost)
				{
					yield return StartCoroutine(MonoSingleton<Vendor>.Instance.CompleteRSRPurchase(product, cost, context, callback));
				}
				break;
			case VendorProduct.ProductCost.Type.GoldRings:
				if (context.PromptWhenShortOfFunds && PlayerState.Instance.Rings < cost)
				{
					PromptForExtraFunds(VendorProduct.ProductCost.Type.GoldRings, cost - PlayerState.Instance.Rings, context, callback);
				}
				else if (PlayerState.Instance.Rings >= cost)
				{
					yield return StartCoroutine(CompleteRingPurchase(product, cost, context, callback));
				}
				break;
			}
			yield break;
		}
		if (ConnectionAvailableForIAP() && product.GetFormattedCost() != "??")
		{
			OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.purchase_blocker, delegate
			{
				m_currentIAPPurchase = new IAPRecord();
				m_currentIAPPurchase.Context = context;
				m_currentIAPPurchase.Callback = callback;
				m_currentIAPPurchase.Identifier = Random.Range(int.MinValue, int.MaxValue).ToString();
				m_currentIAPPurchase.Timer = m_maxTimeToHonourChainPurchasesAndBlock;
				Telemetry.RequestNotChangeSessionOnPause = true;
				Store.RequestPayment(product.AppStoreID, context.Quantity, m_currentIAPPurchase.Identifier);
			});
			yield break;
		}
		if (ConnectionAvailableForIAP())
		{
			DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
			displayProperties.m_titleID = LanguageStringIdentifier.IAP_ERROR_UNKNOWN_TITLE;
			displayProperties.m_informationLabelID = LanguageStringIdentifier.IAP_ERROR_UNKNOWN_INFO;
			displayProperties.m_negativeButtonEnabled = false;
			displayProperties.m_closeButtonEnabled = false;
			displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
			displayProperties.m_confirmationLabelID = LanguageStringIdentifier.None;
			displayProperties.m_confirmationCallback = delegate
			{
				if (callback != null)
				{
					callback(false, null, context);
				}
			};
			DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties, true);
			yield break;
		}
		DialogGeneralInformation.DisplayProperties displayProperties2 = new DialogGeneralInformation.DisplayProperties();
		displayProperties2.m_titleID = LanguageStringIdentifier.IAP_ERROR_NO_INTERNET_TITLE;
		displayProperties2.m_informationLabelID = LanguageStringIdentifier.IAP_ERROR_NO_INTERNET_INFO;
		displayProperties2.m_negativeButtonEnabled = false;
		displayProperties2.m_closeButtonEnabled = false;
		displayProperties2.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
		displayProperties2.m_confirmationLabelID = LanguageStringIdentifier.None;
		displayProperties2.m_confirmationCallback = delegate
		{
			if (callback != null)
			{
				callback(false, null, context);
			}
		};
		DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties2, true);
	}

	public IEnumerator CompleteRingPurchase(VendorProduct product, int cost, PurchaseContext context, OnPurchaseComplete callback)
	{
		while (PlayerStateWriter.TransationActive)
		{
			yield return null;
		}
		using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("GoldRingVendorPurchase: " + product.ProductID))
		{
			if (ProvideContent(product, context.Quantity, context, playerStateWriter, ProvideContentSource.Purchase, callback, "ShopPurchase"))
			{
				playerStateWriter.PlayerState.AddRings(-cost);
				TrackingEvent.Send("af_spent_credits", new Dictionary<string, string>
				{
					{
						"af_price",
						cost.ToString()
					},
					{ "af_currency", "rings" },
					{
						"af_content_type",
						product.Category.ToString().ToLowerInvariant()
					},
					{
						"af_content_id",
						product.ProductID.ToString().ToLowerInvariant()
					}
				});
				Telemetry.A3_BenefitUsed(product, context.Quantity, context, "ShopPurchase");
			}
		}
		if (context.ShowConfirmDialogForNonIAP)
		{
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.purchase_confirmed);
		}
	}

	public IEnumerator CompleteRSRPurchase(VendorProduct product, int cost, PurchaseContext context, OnPurchaseComplete callback)
	{
		while (PlayerStateWriter.TransationActive)
		{
			yield return null;
		}
		using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("RSRVendorPurchase: " + product.ProductID))
		{
			if (ProvideContent(product, context.Quantity, context, playerStateWriter, ProvideContentSource.Purchase, callback, "ShopPurchase"))
			{
				playerStateWriter.PlayerState.SpendRedStarRings(cost);
				TrackingEvent.Send("af_spent_credits", new Dictionary<string, string>
				{
					{
						"af_price",
						cost.ToString()
					},
					{ "af_currency", "starrings" },
					{
						"af_content_type",
						product.Category.ToString().ToLowerInvariant()
					},
					{
						"af_content_id",
						product.ProductID.ToString().ToLowerInvariant()
					}
				});
				Telemetry.A3_BenefitUsed(product, context.Quantity, context, "ShopPurchase");
			}
		}
		if (context.ShowConfirmDialogForNonIAP)
		{
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.purchase_confirmed);
		}
	}

	private IEnumerator CompleteInAppPurchase(VendorProduct product, int quantity, ProvideContentSource source, PurchaseContext context, OnPurchaseComplete callback, IAPTransactionInfo iapData)
	{
		while (PlayerStateWriter.TransationActive)
		{
			yield return null;
		}
		using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("IAPPurchase: " + product.ProductID))
		{
			playerStateWriter.AttachIAPData(iapData);
			ProvideContent(product, quantity, context, playerStateWriter, ProvideContentSource.Purchase, callback, "IAP");
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RealMoneyPurchases, 1L);
			HasRealMoneyPurchaseBeenMadeThisSession = true;
			bool isAutoSuggestedPurchase = false;
			if (context != null)
			{
				isAutoSuggestedPurchase = context.IsAutoSuggestedPurchase;
			}
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.purchase_confirmed, source == ProvideContentSource.Restored);
			if (source == ProvideContentSource.Purchase)
			{
				TrackingEvent.Send("af_purchase", new Dictionary<string, string>
				{
					{
						"af_revenue",
						iapData.IapPrice.ToLowerInvariant()
					},
					{
						"af_content_type",
						product.Category.ToString().ToLowerInvariant()
					},
					{
						"af_content_id",
						product.ProductID.ToLowerInvariant()
					},
					{
						"af_price",
						iapData.IapPrice.ToLowerInvariant()
					},
					{
						"af_currency",
						iapData.IapCurrency.ToLowerInvariant()
					},
					{ "af_validated", "false" },
					{
						"af_receipt_id",
						iapData.Receipt.ToLowerInvariant()
					}
				});
			}
			Telemetry.A5_InAppPurchaseCompleted(iapData, isAutoSuggestedPurchase);
		}
	}

	private IEnumerator CompleteIncentiviseAdPurchase(VendorProduct product, int quantity, PurchaseContext context, OnPurchaseComplete callback, string provider)
	{
		while (PlayerStateWriter.TransationActive)
		{
			yield return null;
		}
		using (PlayerStateWriter writer = new PlayerStateWriter("IncentiviseAdPurchase: " + product.ProductID))
		{
			Telemetry.A12_IncentivisedAdRewarded(product, quantity, provider);
			ProvideContent(product, quantity, context, writer, ProvideContentSource.Reward, callback, "IncentivisedAd");
		}
		if (context.ShowConfirmDialogForNonIAP)
		{
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.purchase_confirmed);
		}
	}

	private bool ProvideContent(VendorProduct product, int quantity, VendorContext context, PlayerStateWriter writer, ProvideContentSource source, OnPurchaseComplete callback, string benefitSource)
	{
		for (int i = 0; i < product.InventoryItems.Length; i++)
		{
			VendorProduct.ProductItem productItem = product.InventoryItems[i];
			if (product.Category == VendorProduct.ProductCategory.Character)
			{
				CharacterDefines.Type characterTypeFromString = CharacterDefines.GetCharacterTypeFromString(productItem.InventoryId);
				context.Metadata = characterTypeFromString;
				MonoSingleton<CharacterUnLocks>.Instance.UnLock(characterTypeFromString, writer);
			}
			else if (productItem.InventoryId == "RedStarRings")
			{
				if (source == ProvideContentSource.Purchase)
				{
					writer.PlayerState.AddPurchasedRedStarRings(productItem.Quantity * quantity);
				}
				else
				{
					writer.PlayerState.AddFreeRedStarRings(productItem.Quantity * quantity);
				}
			}
			else if (productItem.InventoryId == "GoldRings")
			{
				writer.PlayerState.AddRings(productItem.Quantity * quantity);
			}
			else if (productItem.InventoryId == "Sprite" || productItem.InventoryId == "SpecificSprite")
			{
				SpriteInstance spriteInstance = null;
				if (productItem.InventoryId == "SpecificSprite")
				{
					SonicDash.Sprites.Sprite spriteByUniqueId = MonoSingleton<SpriteDatabase>.Instance.GetSpriteByUniqueId(quantity);
					if (spriteByUniqueId != null)
					{
						spriteInstance = MonoSingleton<SpriteInventory>.Instance.CreateSpriteInstance(spriteByUniqueId.Definition);
					}
				}
				else if (context.Metadata != null)
				{
					spriteInstance = (SpriteInstance)context.Metadata;
				}
				else if (product.ProductID == "DurableSprite")
				{
					DurableSprite.Level initLevel = (DurableSprite.Level)((quantity != -1) ? quantity : Random.Range(0, 14));
					spriteInstance = MonoSingleton<SpriteInventory>.Instance.CreateRandomDurableSpriteInstance(initLevel);
				}
				else if (product.ProductID == "ConsumeableSprite")
				{
					spriteInstance = ((quantity != -1) ? MonoSingleton<SpriteInventory>.Instance.CreateRandomConsumableSpriteInstance(quantity) : MonoSingleton<SpriteInventory>.Instance.CreateRandomConsumableSpriteInstance());
				}
				else
				{
					spriteInstance = MonoSingleton<SpriteInventory>.Instance.CreateRandomSpriteInstance();
				}
				if (spriteInstance != null)
				{
					Telemetry.A19_SpriteGranted(spriteInstance, benefitSource);
					int cost = 0;
					VendorProduct.ProductCost.Type type = VendorProduct.ProductCost.Type.RedStarRings;
					if (context is PurchaseContext)
					{
						PurchaseContext context2 = (PurchaseContext)context;
						product.CalculateCost(context2, out cost, out type);
					}
					TrackingEvent.Send("sd_gacha", new Dictionary<string, string>
					{
						{
							"af_content_type",
							spriteInstance.Parent.Type.ToString().ToLowerInvariant()
						},
						{
							"af_content_id",
							spriteInstance.Parent.Name.ToLowerInvariant()
						},
						{
							"af_price",
							cost.ToString()
						},
						{
							"af_currency",
							type.ToString().ToLowerInvariant()
						}
					});
					context.Metadata = spriteInstance;
					MonoSingleton<SpriteInventory>.Instance.Add(spriteInstance, writer);
				}
			}
			else if (productItem.InventoryId == "VIPMode")
			{
				MonoSingleton<VipManager>.Instance.PurchaseVipMode(productItem.Quantity * quantity, writer);
			}
			else if (productItem.InventoryId == "Tickets")
			{
				writer.PlayerState.AddTickets(productItem.Quantity * quantity);
			}
			else if (productItem.InventoryId == "PrizeBox")
			{
				MonoSingleton<PrizeBoxManager>.Instance.AwardPrizeBox(product.ProductID, writer, quantity, false);
			}
			else if (productItem.InventoryId == "XP")
			{
				writer.PlayerState.AddXP(productItem.Quantity * quantity);
			}
			else
			{
				writer.PlayerState.AddToInventory(productItem.InventoryId, productItem.Quantity * quantity);
			}
		}
		if (product.Category != VendorProduct.ProductCategory.PrizeBox)
		{
			Telemetry.A2_BenefitGranted(product, quantity, context, source, benefitSource);
		}
		if (product.ProductID == "TurboCharge")
		{
			TrackingEvent.Send("sd_spin", new Dictionary<string, string>
			{
				{
					"af_content_type",
					product.Category.ToString().ToLowerInvariant()
				},
				{
					"af_content_id",
					product.ProductID.ToLowerInvariant()
				}
			});
		}
		if (callback != null)
		{
			return callback(true, writer, context);
		}
		return true;
	}

	public bool RewardContent(RewardContext context, PlayerStateWriter writer, OnPurchaseComplete callback, string benefitsource)
	{
		VendorProduct product = GetProduct(context.ProductID);
		if (product == null)
		{
			return false;
		}
		return ProvideContent(product, context.Quantity, context, writer, ProvideContentSource.Reward, callback, benefitsource);
	}

	private VendorProduct FindProductForShortfall(string inventoryID, int shortfall)
	{
		List<VendorProduct> list = new List<VendorProduct>();
		foreach (KeyValuePair<string, VendorProduct> product in m_products)
		{
			VendorProduct value = product.Value;
			if (value.ConsiderWhenShortOfFunds && value.ContainsItems(inventoryID, shortfall))
			{
				list.Add(value);
			}
		}
		list.Sort(delegate(VendorProduct p1, VendorProduct p2)
		{
			int quantityOfItem = p1.GetQuantityOfItem(inventoryID);
			int quantityOfItem2 = p2.GetQuantityOfItem(inventoryID);
			return quantityOfItem - quantityOfItem2;
		});
		if (list.Count > 0)
		{
			return list[0];
		}
		return null;
	}

	private void PromptForExtraFunds(VendorProduct.ProductCost.Type type, int shortfall, PurchaseContext context, OnPurchaseComplete callback)
	{
		VendorProduct shortfallProduct = FindProductForShortfall((type != VendorProduct.ProductCost.Type.GoldRings) ? "RedStarRings" : "GoldRings", shortfall);
		if (shortfallProduct != null)
		{
			DialogSystem.Instance.EnqueuePageAfterCurrent(DialogPageIdentifier.currency_shortfall, null, delegate(DialogPage page)
			{
				CurrencyShortfallDialog currencyShortfallDialog = (CurrencyShortfallDialog)page;
				currencyShortfallDialog.SetPurchase(shortfallProduct, delegate(bool success)
				{
					if (success)
					{
						AttemptPurchase(context, callback);
					}
					else if (callback != null)
					{
						callback(false, null, context);
					}
				});
			});
		}
		else if (callback != null)
		{
			callback(false, null, context);
		}
	}

	private void Event_ProvideContent(string appstoreId, int quantity, ProvideContentSource source, string identifier, string transactionId, string receiptData, string price, string currency, long timeStamp, string signature)
	{
		VendorProduct productFromAppStoreID = GetProductFromAppStoreID(appstoreId);
		if (!(productFromAppStoreID == null) && (source == ProvideContentSource.Purchase || source == ProvideContentSource.Restored))
		{
			IAPTransactionInfo iAPTransactionInfo = new IAPTransactionInfo();
			iAPTransactionInfo.DeviceId = Utils.GetDeviceIdBackup();
			iAPTransactionInfo.IapPrice = price;
			iAPTransactionInfo.IapCurrency = currency;
			iAPTransactionInfo.Device = SystemInfo.deviceModel;
			iAPTransactionInfo.PurchaseTimestamp = timeStamp;
			iAPTransactionInfo.Platform = ServerDispatch.GetPlatform();
			iAPTransactionInfo.TransactionId = transactionId;
			iAPTransactionInfo.ProductId = appstoreId;
			iAPTransactionInfo.Receipt = receiptData;
			iAPTransactionInfo.Signature = signature;
			iAPTransactionInfo.UserData = string.Empty;
			iAPTransactionInfo.ClientVersion = "1.7.14";
			iAPTransactionInfo.OsVersion = Utils.GetDeviceOS();
			iAPTransactionInfo.Locale = Utils.GetDeviceLocale();
			if (m_currentIAPPurchase != null && identifier == m_currentIAPPurchase.Identifier)
			{
				StartCoroutine(CompleteInAppPurchase(productFromAppStoreID, quantity, source, m_currentIAPPurchase.Context, m_currentIAPPurchase.Callback, iAPTransactionInfo));
				ClearCurrentIAPPurchase();
			}
			else
			{
				StartCoroutine(CompleteInAppPurchase(productFromAppStoreID, quantity, source, null, null, iAPTransactionInfo));
			}
		}
	}

	private void Event_PaymentFailed(string appstoreId, PaymentErrorCode errorCode)
	{
		if (m_currentIAPPurchase == null)
		{
			return;
		}
		VendorProduct product = GetProduct(m_currentIAPPurchase.Context.ProductID);
		if (!(product != null) || !(product.AppStoreID == appstoreId))
		{
			return;
		}
		if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.purchase_blocker))
		{
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.purchase_blocker);
		}
		DialogGeneralInformation.DisplayProperties props = new DialogGeneralInformation.DisplayProperties();
		IAPRecord currentRecord = m_currentIAPPurchase;
		ClearCurrentIAPPurchase();
		props.m_negativeButtonEnabled = false;
		props.m_closeButtonEnabled = false;
		props.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
		props.m_confirmationLabelID = LanguageStringIdentifier.None;
		props.m_confirmationCallback = delegate
		{
			if (currentRecord.Callback != null)
			{
				currentRecord.Callback(false, null, currentRecord.Context);
			}
		};
		ConfigureErrorMessage(errorCode, ref props);
		DialogGeneralInformationHelper.OpenDialogGeneralInformation(props, true);
	}

	private void ConfigureErrorMessage(PaymentErrorCode errorCode, ref DialogGeneralInformation.DisplayProperties props)
	{
		switch (errorCode)
		{
		case PaymentErrorCode.ClientInvalid:
		case PaymentErrorCode.PaymentCancelled:
		case PaymentErrorCode.PaymentInvalid:
		case PaymentErrorCode.PaymentNotAllowed:
		case PaymentErrorCode.InvalidReceipt:
		case PaymentErrorCode.UnverifiedReceipt:
			props.m_titleID = LanguageStringIdentifier.IAP_ERROR_PAYMENT_TITLE;
			props.m_informationLabelID = LanguageStringIdentifier.IAP_ERROR_PAYMENT_INFO;
			break;
		case PaymentErrorCode.HaveReachedSpendingLimit:
			props.m_titleID = LanguageStringIdentifier.IAP_ERROR_REACHED_SPENDING_LIMIT_TITLE;
			props.m_informationLabelID = LanguageStringIdentifier.IAP_ERROR_REACHED_SPENDING_LIMIT_INFO;
			break;
		case PaymentErrorCode.Unknown:
			props.m_titleID = LanguageStringIdentifier.IAP_ERROR_UNKNOWN_TITLE;
			props.m_informationLabelID = LanguageStringIdentifier.IAP_ERROR_UNKNOWN_INFO;
			break;
		}
	}

	private bool ConnectionAvailableForIAP()
	{
		return Application.internetReachability != NetworkReachability.NotReachable;
	}

	public void RestorePurchases()
	{
		Store.RestorePurchases();
	}

	private void Event_PurchasesUpdated()
	{
		MonoSingleton<ServerDispatch>.Instance.TriggerRestorePurchases();
	}

	private void Event_RestorePurchasesComplete(object[] completeParameters)
	{
	}

	private void Event_RestorePurchasesFailed()
	{
	}
}
