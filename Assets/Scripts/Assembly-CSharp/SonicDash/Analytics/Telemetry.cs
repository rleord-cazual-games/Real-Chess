using System;
using System.Collections;
using System.Collections.Generic;
using CTNetTypes;
using HLPlugin;
using Hardlight;
using SonicDash.AgeRangeLimit;
using SonicDash.Constants;
using SonicDash.Events;
using SonicDash.FTUE;
using SonicDash.Flow;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.Missions;
using SonicDash.Player;
using SonicDash.Progress;
using SonicDash.Sprites;
using SonicDash.Track;
using SonicDash.UI;
using SonicDash.UI.Content;
using SonicDash.Vip;
using UnityEngine;

namespace SonicDash.Analytics
{
	public class Telemetry : MonoSingleton<Telemetry>
	{
		private struct BenefitData
		{
			public string BenefitType;

			public string BenefitID;

			public string BenefitGrantedLevel;

			public string QuantityGranted;

			public string QuantityTotal;

			public string Source;

			public string Currency;

			public string CurrencyISO;

			public string Price;

			public string CurrencyLeft;

			public string Location;
		}

		public enum A10_SpriteUsedType
		{
			Run = 0,
			Evolve = 1,
			Currency = 2
		}

		private const string c_StepID = "StepID";

		private const string c_StepName = "StepName";

		private const string c_XP = "XP";

		private const string c_PlaysTotal = "PlaysTotal";

		private const string c_MissionsCompletedTotal = "MissionsCompletedTotal";

		private const string c_RunDistanceTotal = "RunDistanceTotal";

		private const string c_RunDurationTotal = "RunDurationTotal";

		private const string c_CurrentLeague = "CurrentLeague";

		private const string c_Location = "Location";

		private const string c_EventPriority = "EventPriority";

		private const string c_FTUEAction = "FTUEAction";

		private const string c_GRBalance = "GRBalance";

		private const string c_RSRBalance = "RSRBalance";

		private const string c_FTUEActionFormat = "FTUEAction_{0}";

		private static List<TelemetryEvent> m_telemetryEvents = new List<TelemetryEvent>(40);

		[SerializeField]
		private int m_ClientEventPriorityLevel;

		[SerializeField]
		private int m_MissionCompletedPriorityLevel = 3;

		private Guid m_currentRunGuid;

		private RunType m_currentRunType;

		private SonicDash.Events.Event m_currentRunEvent;

		private string m_lastCollidedHazard = string.Empty;

		private CharacterDefines.Type[] m_chars = new CharacterDefines.Type[3];

		private CharacterDefines.Type m_characterWhenEnteringTunnel;

		private SpriteInstance[] m_sprites = new SpriteInstance[3];

		private string[] m_spritesLevels = new string[3]
		{
			string.Empty,
			string.Empty,
			string.Empty
		};

		private string[] m_spritesTypes = new string[3]
		{
			string.Empty,
			string.Empty,
			string.Empty
		};

		private int m_startOfRunXP;

		private int m_startOfRunGoldRings;

		private int m_startOfRunRSR;

		private float m_scorePreviousStage;

		private bool m_ftueBootMetricLoaded;

		private string m_deepLinkId = string.Empty;

		[SerializeField]
		private string[] m_acceptedUIScreensForTouchMetrics = new string[0];

		public Mission SkippingMission { get; set; }

		public static bool RequestNotChangeSessionOnPause { get; set; }

		public static bool IsSameSession { get; private set; }

		public bool AllowMissionCompletedTelemetry()
		{
			return m_MissionCompletedPriorityLevel <= m_ClientEventPriorityLevel;
		}

		public bool AllowFTUETelemetry(int priority)
		{
			return priority <= m_ClientEventPriorityLevel;
		}

		private static void AddCommonTelemetryData(TelemetryEvent telemetryEvent)
		{
			string value;
			if (PlayerState.Instance != null)
			{
				value = PlayerState.Instance.XP.ToString();
				telemetryEvent.AddParameter("XP", value);
			}
			if (MonoSingleton<PlayerStats>.Instance != null)
			{
				value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
				telemetryEvent.AddParameter("PlaysTotal", value);
				value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
				telemetryEvent.AddParameter("MissionsCompletedTotal", value);
				value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
				telemetryEvent.AddParameter("RunDistanceTotal", value);
				value = ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile) / 1000f).ToString();
				telemetryEvent.AddParameter("RunDurationTotal", value);
			}
			value = ((!(MonoSingleton<ServerDispatchEvents>.Instance != null)) ? string.Empty : MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank.ToString());
			telemetryEvent.AddParameter("CurrentLeague", value);
		}

		public static void A1_LogBootFTUEEvent()
		{
			if ((bool)MonoSingleton<Telemetry>.Instance && MonoSingleton<Telemetry>.Instance.AllowFTUETelemetry(0))
			{
				string text = "1.005.000";
				string value = "Loading Screen Displayed";
				string value2 = "0";
				if (PlayerState.Instance != null && MonoSingleton<FTUEManager>.Instance != null && !MonoSingleton<FTUEManager>.Instance.HasTelemetryEventBeenSent(text))
				{
					TelemetryEvent telemetryEvent = new TelemetryEvent("FTUEAction");
					telemetryEvent.AddParameter("StepID", text);
					telemetryEvent.AddParameter("StepName", value);
					telemetryEvent.AddParameter("EventPriority", value2);
					MonoSingleton<FTUEManager>.Instance.LogFTUITelemetryEvent(text);
					SendTelemetryEventInternal(telemetryEvent);
				}
			}
		}

		public static void A1_LogDurableSpriteEquippedFTUEEvent()
		{
			if (MonoSingleton<Telemetry>.Instance.AllowFTUETelemetry(0))
			{
				string text = "4.150.000";
				string value = "Durable Sprite Equipped";
				string value2 = "0";
				if (PlayerState.Instance != null && !MonoSingleton<FTUEManager>.Instance.HasTelemetryEventBeenSent(text))
				{
					TelemetryEvent telemetryEvent = new TelemetryEvent("FTUEAction");
					telemetryEvent.AddParameter("StepID", text);
					telemetryEvent.AddParameter("StepName", value);
					telemetryEvent.AddParameter("EventPriority", value2);
					SendTelemetryEventInternal(telemetryEvent);
					MonoSingleton<FTUEManager>.Instance.LogFTUITelemetryEvent(text);
				}
			}
		}

		public static void A1_LogDurableSpriteFirstRunFTUEEvent()
		{
			if (MonoSingleton<Telemetry>.Instance.AllowFTUETelemetry(0))
			{
				string text = "4.160.000";
				string value = "First Run With Durable Sprite";
				string value2 = "0";
				if (PlayerState.Instance != null && !MonoSingleton<FTUEManager>.Instance.HasTelemetryEventBeenSent(text))
				{
					TelemetryEvent telemetryEvent = new TelemetryEvent("FTUEAction");
					telemetryEvent.AddParameter("StepID", text);
					telemetryEvent.AddParameter("StepName", value);
					telemetryEvent.AddParameter("EventPriority", value2);
					MonoSingleton<FTUEManager>.Instance.LogFTUITelemetryEvent(text);
					SendTelemetryEventInternal(telemetryEvent);
				}
			}
		}

		public static void A1_LogVIPBuyButtonClicked()
		{
			if (MonoSingleton<Telemetry>.Instance.AllowFTUETelemetry(0))
			{
				string text = "5.070.000";
				string value = "VIP Buy Button Clicked";
				string value2 = "0";
				if (PlayerState.Instance != null && !MonoSingleton<FTUEManager>.Instance.HasTelemetryEventBeenSent(text))
				{
					TelemetryEvent telemetryEvent = new TelemetryEvent("FTUEAction");
					telemetryEvent.AddParameter("StepID", text);
					telemetryEvent.AddParameter("StepName", value);
					telemetryEvent.AddParameter("EventPriority", value2);
					SendTelemetryEventInternal(telemetryEvent);
					MonoSingleton<FTUEManager>.Instance.LogFTUITelemetryEvent(text);
				}
			}
		}

		public static void A1_VipModePurchased()
		{
			if (MonoSingleton<Telemetry>.Instance.AllowFTUETelemetry(0))
			{
				string text = "5.075.000";
				string value = "VIP Mode Purchased";
				string value2 = "0";
				if (PlayerState.Instance != null && !MonoSingleton<FTUEManager>.Instance.HasTelemetryEventBeenSent(text))
				{
					TelemetryEvent telemetryEvent = new TelemetryEvent("FTUEAction");
					telemetryEvent.AddParameter("StepID", text);
					telemetryEvent.AddParameter("StepName", value);
					telemetryEvent.AddParameter("EventPriority", value2);
					SendTelemetryEventInternal(telemetryEvent);
					MonoSingleton<FTUEManager>.Instance.LogFTUITelemetryEvent(text);
				}
			}
		}

		public static void A1_LogFTUEEvent(string step_id, string step_name, int priority)
		{
			if (MonoSingleton<Telemetry>.Instance.AllowFTUETelemetry(priority))
			{
				string value = PlayerState.Instance.XP.ToString();
				string value2 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
				string value3 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
				string value4 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
				string value5 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile).ToString();
				string value6 = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank.ToString();
				string value7 = priority.ToString();
				TelemetryEvent telemetryEvent = new TelemetryEvent("FTUEAction");
				telemetryEvent.AddParameter("StepID", step_id);
				telemetryEvent.AddParameter("StepName", step_name);
				telemetryEvent.AddParameter("XP", value);
				telemetryEvent.AddParameter("PlaysTotal", value2);
				telemetryEvent.AddParameter("MissionsCompletedTotal", value3);
				telemetryEvent.AddParameter("RunDistanceTotal", value4);
				telemetryEvent.AddParameter("RunDurationTotal", value5);
				telemetryEvent.AddParameter("CurrentLeague", value6);
				telemetryEvent.AddParameter("EventPriority", value7);
				SendTelemetryEventInternal(telemetryEvent);
			}
		}

		private static int NumBenefitsInProduct(VendorProduct product)
		{
			return Math.Max(1, product.InventoryItems.Length);
		}

		private static BenefitData? ProductToBenefitData(VendorProduct product, int quantity, Vendor.VendorContext context, int benefitIndex, bool isReward)
		{
			if (quantity == 0)
			{
				return null;
			}
			string productID = product.ProductID;
			BenefitData value = new BenefitData
			{
				Location = GetSceneLocationForMetrics()
			};
			int cost = 0;
			value.BenefitGrantedLevel = "0";
			value.QuantityGranted = quantity.ToString();
			value.QuantityTotal = quantity.ToString();
			value.Source = "TODO";
			if (product.IsAppStoreProduct())
			{
				value.Currency = "Real Money";
				value.Price = product.GetCleanCost();
				value.CurrencyLeft = "0";
				value.CurrencyISO = product.GetCurrencyCode();
			}
			else
			{
				value.CurrencyISO = string.Empty;
				if (product.GetCostIndexCount() == 0 || context.GetType() != typeof(Vendor.PurchaseContext) || isReward)
				{
					value.Currency = "Free";
					value.Price = "0";
					value.CurrencyLeft = "0";
				}
				else
				{
					VendorProduct.ProductCost.Type type;
					product.CalculateCost((Vendor.PurchaseContext)context, out cost, out type);
					if (type == VendorProduct.ProductCost.Type.GoldRings)
					{
						value.Currency = "Gold Rings";
						value.CurrencyLeft = PlayerState.Instance.Rings.ToString();
					}
					else
					{
						value.Currency = "Red Star Rings";
						value.CurrencyLeft = PlayerState.Instance.RedStarRings.ToString();
					}
					if (productID == "Ticket")
					{
						value.Price = (cost * quantity).ToString();
					}
					else
					{
						value.Price = cost.ToString();
					}
				}
			}
			switch (product.Category)
			{
			case VendorProduct.ProductCategory.Character:
				value.BenefitType = "Character";
				value.BenefitID = productID;
				return value;
			case VendorProduct.ProductCategory.PrizeBox:
				value.BenefitType = "Mystery Box";
				value.BenefitID = productID;
				value.QuantityTotal = "0";
				return value;
			default:
				switch (productID)
				{
				case "SpriteUpgrade":
					value.BenefitType = "Durable Sprite Upgrade";
					if (SpriteSelectPage.Instance.CurrentUpgradingSprite != null)
					{
						value.BenefitID = SpriteSelectPage.Instance.CurrentUpgradingSprite.Parent.Name;
						value.BenefitGrantedLevel = ((int)(SpriteSelectPage.Instance.CurrentUpgradingSprite.GetLevel() + 2)/*cast due to .constrained prefix*/).ToString();
					}
					return value;
				case "SpriteRosterSlot":
					value.BenefitType = "Slot";
					value.BenefitID = "Run Sprite Slot";
					return value;
				case "SpriteInventoryRow":
					value.BenefitType = "Slot";
					value.BenefitID = "Inventory Sprite Slot";
					return value;
				case "CharacterUpgrade":
					value.BenefitType = "Character Upgrade";
					value.BenefitID = CharacterSelectPage.Instance.m_characterName;
					value.BenefitGrantedLevel = CharacterSelectPage.Instance.SelectedCharacterLevel.ToString();
					return value;
				case "SkipMission1":
					value.BenefitType = "Mission Skip";
					value.BenefitID = MonoSingleton<Telemetry>.Instance.SkippingMission.m_ID.ToString();
					return value;
				case "Revive":
					value.BenefitType = "Revive";
					value.BenefitID = "Revive";
					return value;
				default:
					if (benefitIndex >= product.InventoryItems.Length)
					{
						return null;
					}
					value.QuantityGranted = (product.InventoryItems[benefitIndex].Quantity * quantity).ToString();
					switch (product.InventoryItems[benefitIndex].InventoryId)
					{
					case "GoldRings":
						value.BenefitType = "Currency";
						value.BenefitID = "Gold Rings";
						value.QuantityTotal = PlayerState.Instance.Rings.ToString();
						return value;
					case "RedStarRings":
						value.BenefitType = "Currency";
						value.BenefitID = "Red Star Rings";
						value.QuantityTotal = PlayerState.Instance.RedStarRings.ToString();
						return value;
					case "Sprite":
					{
						SpriteInstance spriteInstance = (SpriteInstance)context.Metadata;
						if (spriteInstance.Parent.Definition.Type == SpriteDefines.SpriteType.Consumable)
						{
							value.BenefitType = "Consumable Sprite";
						}
						else
						{
							value.BenefitType = "Durable Sprite";
						}
						value.BenefitID = spriteInstance.Parent.Definition.Name;
						value.QuantityTotal = MonoSingleton<SpriteInventory>.Instance.GetNumSprites().ToString();
						return value;
					}
					case "VIPMode":
						value.BenefitType = "VIP Mode";
						value.BenefitID = "VIP Mode";
						value.QuantityTotal = "0";
						return value;
					case "Tickets":
						value.BenefitType = "Tickets";
						value.BenefitID = "Event Tickets";
						value.QuantityTotal = PlayerState.Instance.Tickets.ToString();
						return value;
					default:
						return null;
					}
				}
			}
		}

		public static void A2_BenefitGranted(VendorProduct product, int quantity, Vendor.VendorContext context, ProvideContentSource source, string benefitSource)
		{
			for (int i = 0; i < NumBenefitsInProduct(product); i++)
			{
				bool isReward = source == ProvideContentSource.Reward;
				BenefitData? benefitData = ProductToBenefitData(product, quantity, context, i, isReward);
				if (benefitData.HasValue)
				{
					TelemetryEvent telemetryEvent = new TelemetryEvent("BenefitGranted");
					telemetryEvent.AddParameter("BenefitType", benefitData.Value.BenefitType);
					telemetryEvent.AddParameter("BenefitID", benefitData.Value.BenefitID);
					telemetryEvent.AddParameter("BenefitGrantedLevel", benefitData.Value.BenefitGrantedLevel);
					telemetryEvent.AddParameter("QuantityGranted", benefitData.Value.QuantityGranted);
					telemetryEvent.AddParameter("QuantityTotal", benefitData.Value.QuantityTotal);
					telemetryEvent.AddParameter("Source", benefitSource);
					telemetryEvent.AddParameter("Currency", benefitData.Value.Currency);
					telemetryEvent.AddParameter("CurrencyISO", benefitData.Value.CurrencyISO);
					telemetryEvent.AddParameter("Price", benefitData.Value.Price);
					telemetryEvent.AddParameter("CurrencyLeft", benefitData.Value.CurrencyLeft);
					telemetryEvent.AddParameter("Location", benefitData.Value.Location);
					AddCommonTelemetryData(telemetryEvent);
					SendTelemetryEventInternal(telemetryEvent);
				}
			}
		}

		public static void A3_BenefitUsed(VendorProduct product, int quantity, Vendor.VendorContext context, string source)
		{
			for (int i = 0; i < NumBenefitsInProduct(product); i++)
			{
				BenefitData? benefitData = ProductToBenefitData(product, quantity, context, i, false);
				if (benefitData.HasValue)
				{
					TelemetryEvent telemetryEvent = new TelemetryEvent("BenefitUsed");
					telemetryEvent.AddParameter("BenefitGivenType", benefitData.Value.BenefitType);
					telemetryEvent.AddParameter("BenefitGivenID", benefitData.Value.BenefitID);
					telemetryEvent.AddParameter("BenefitGivenLevel", benefitData.Value.BenefitGrantedLevel);
					telemetryEvent.AddParameter("QuantityGiven", benefitData.Value.QuantityGranted);
					telemetryEvent.AddParameter("QuantityTotal", benefitData.Value.QuantityTotal);
					telemetryEvent.AddParameter("Source", source);
					if (context.GetType() == typeof(Vendor.PurchaseContext))
					{
						telemetryEvent.AddParameter("BenefitUsedType", "Currency");
						telemetryEvent.AddParameter("BenefitUsedID", benefitData.Value.Currency);
						telemetryEvent.AddParameter("BenefitUsedLevel", "0");
						telemetryEvent.AddParameter("QuantityUsed", benefitData.Value.Price);
						telemetryEvent.AddParameter("QuantityLeft", benefitData.Value.CurrencyLeft);
					}
					AddCommonTelemetryData(telemetryEvent);
					SendTelemetryEventInternal(telemetryEvent);
				}
			}
		}

		public static void A4_EndRun(string reason)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("EndRun");
			telemetryEvent.AddParameter("RunID", MonoSingleton<Telemetry>.Instance.m_currentRunGuid.ToString());
			string value = string.Format("{0}|{1}|{2}", MonoSingleton<Telemetry>.Instance.m_chars[0].ToString(), (MonoSingleton<Telemetry>.Instance.m_chars[1] != CharacterDefines.Type.None) ? MonoSingleton<Telemetry>.Instance.m_chars[1].ToString() : string.Empty, (MonoSingleton<Telemetry>.Instance.m_chars[2] != CharacterDefines.Type.None) ? MonoSingleton<Telemetry>.Instance.m_chars[2].ToString() : string.Empty);
			telemetryEvent.AddParameter("Characters", value);
			value = string.Format("{0}|{1}|{2}", PlayerState.Instance.GetCharacterState(MonoSingleton<Telemetry>.Instance.m_chars[0]).UpgradableLevel.ToString(), (MonoSingleton<Telemetry>.Instance.m_chars[1] != CharacterDefines.Type.None) ? PlayerState.Instance.GetCharacterState(MonoSingleton<Telemetry>.Instance.m_chars[1]).UpgradableLevel.ToString() : string.Empty, (MonoSingleton<Telemetry>.Instance.m_chars[2] != CharacterDefines.Type.None) ? PlayerState.Instance.GetCharacterState(MonoSingleton<Telemetry>.Instance.m_chars[2]).UpgradableLevel.ToString() : string.Empty);
			telemetryEvent.AddParameter("CharacterLevels", value);
			value = string.Format("{0}|{1}|{2}", (MonoSingleton<Telemetry>.Instance.m_sprites[0] != null) ? MonoSingleton<Telemetry>.Instance.m_sprites[0].Parent.Name : string.Empty, (MonoSingleton<Telemetry>.Instance.m_sprites[1] != null) ? MonoSingleton<Telemetry>.Instance.m_sprites[1].Parent.Name : string.Empty, (MonoSingleton<Telemetry>.Instance.m_sprites[2] != null) ? MonoSingleton<Telemetry>.Instance.m_sprites[2].Parent.Name : string.Empty);
			telemetryEvent.AddParameter("Sprites", value);
			value = string.Format("{0}|{1}|{2}", MonoSingleton<Telemetry>.Instance.m_spritesLevels[0], MonoSingleton<Telemetry>.Instance.m_spritesLevels[1], MonoSingleton<Telemetry>.Instance.m_spritesLevels[2]);
			telemetryEvent.AddParameter("SpriteLevels", value);
			value = string.Format("{0}|{1}|{2}", MonoSingleton<Telemetry>.Instance.m_spritesTypes[0], MonoSingleton<Telemetry>.Instance.m_spritesTypes[1], MonoSingleton<Telemetry>.Instance.m_spritesTypes[2]);
			telemetryEvent.AddParameter("SpriteTypes", value);
			telemetryEvent.AddParameter("RunStatus", reason);
			telemetryEvent.AddParameter("RunType", MonoSingleton<Telemetry>.Instance.m_currentRunType.ToString());
			if (MonoSingleton<Telemetry>.Instance.m_currentRunType == RunType.Event)
			{
				telemetryEvent.AddParameter("EventTitle", MonoSingleton<Telemetry>.Instance.m_currentRunEvent.Title);
				telemetryEvent.AddParameter("EventID", MonoSingleton<Telemetry>.Instance.m_currentRunEvent.EventId.ToString());
			}
			if (MonoSingleton<Telemetry>.Instance.m_currentRunType != RunType.Event)
			{
				Mission currentMission = MonoSingleton<MissionManager>.Instance.GetCurrentMission(true);
				if (currentMission != null)
				{
					telemetryEvent.AddParameter("PersistentMissionID", currentMission.name);
					value = ((!currentMission.IsComplete()) ? "No Action" : ((!currentMission.IsSkipped()) ? "Completed" : "Skipped"));
					telemetryEvent.AddParameter("PersistentMissionAction", value);
				}
				currentMission = MonoSingleton<MissionManager>.Instance.GetCurrentMission(false);
				if (currentMission != null)
				{
					telemetryEvent.AddParameter("TemporaryMissionID", currentMission.name);
					value = ((!currentMission.IsComplete()) ? "No Action" : ((!currentMission.IsSkipped()) ? "Completed" : "Skipped"));
					telemetryEvent.AddParameter("TemporaryMissionAction", value);
				}
			}
			value = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank.ToString();
			telemetryEvent.AddParameter("CurrentLeague", value);
			value = MonoSingleton<Scoring>.Instance.GetTotalScore().ToString();
			telemetryEvent.AddParameter("RunScore", value);
			value = string.Format("{0}|{1}|{2}", MonoSingleton<Scoring>.Instance.GetCharacterScore(MonoSingleton<Telemetry>.Instance.m_chars[0]).ToString(), (MonoSingleton<Telemetry>.Instance.m_chars[1] != CharacterDefines.Type.None) ? MonoSingleton<Scoring>.Instance.GetCharacterScore(MonoSingleton<Telemetry>.Instance.m_chars[1]).ToString() : string.Empty, (MonoSingleton<Telemetry>.Instance.m_chars[2] != CharacterDefines.Type.None) ? MonoSingleton<Scoring>.Instance.GetCharacterScore(MonoSingleton<Telemetry>.Instance.m_chars[2]).ToString() : string.Empty);
			telemetryEvent.AddParameter("RunScorePerCharacter", value);
			int num = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.Junctions_Run);
			value = num.ToString();
			telemetryEvent.AddParameter("RunJunctions", value);
			int num2 = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.Stages_Run);
			value = (num + 1 - num2).ToString();
			telemetryEvent.AddParameter("TunnelsMissed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_Run).ToString();
			telemetryEvent.AddParameter("RunDistance", value);
			long[] characterStatsInMetricsOrder = MonoSingleton<Telemetry>.Instance.GetCharacterStatsInMetricsOrder(PlayerStats.Stat.DistanceRun_Run);
			value = string.Format("{0}|{1}|{2}", characterStatsInMetricsOrder[0].ToString(), (MonoSingleton<Telemetry>.Instance.m_chars[1] != CharacterDefines.Type.None) ? characterStatsInMetricsOrder[1].ToString() : string.Empty, (MonoSingleton<Telemetry>.Instance.m_chars[2] != CharacterDefines.Type.None) ? characterStatsInMetricsOrder[2].ToString() : string.Empty);
			telemetryEvent.AddParameter("RunDistancePerCharacter", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.HeadStartUsed_Run).ToString();
			telemetryEvent.AddParameter("HeadstartUsed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.UsedDash_Run).ToString();
			telemetryEvent.AddParameter("DashUsedTimes", value);
			characterStatsInMetricsOrder = MonoSingleton<Telemetry>.Instance.GetCharacterStatsInMetricsOrder(PlayerStats.Stat.UsedDash_Run);
			value = string.Format("{0}|{1}|{2}", characterStatsInMetricsOrder[0].ToString(), (MonoSingleton<Telemetry>.Instance.m_chars[1] != CharacterDefines.Type.None) ? characterStatsInMetricsOrder[1].ToString() : string.Empty, (MonoSingleton<Telemetry>.Instance.m_chars[2] != CharacterDefines.Type.None) ? characterStatsInMetricsOrder[2].ToString() : string.Empty);
			telemetryEvent.AddParameter("DashUsedTimesPerCharacter", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FinalDashUsed_Run).ToString();
			telemetryEvent.AddParameter("FinalDashUsed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.Deaths_Run).ToString();
			telemetryEvent.AddParameter("RunDeaths", value);
			characterStatsInMetricsOrder = MonoSingleton<Telemetry>.Instance.GetCharacterStatsInMetricsOrder(PlayerStats.Stat.Deaths_Run);
			value = string.Format("{0}|{1}|{2}", characterStatsInMetricsOrder[0].ToString(), (MonoSingleton<Telemetry>.Instance.m_chars[1] != CharacterDefines.Type.None) ? characterStatsInMetricsOrder[1].ToString() : string.Empty, (MonoSingleton<Telemetry>.Instance.m_chars[2] != CharacterDefines.Type.None) ? characterStatsInMetricsOrder[2].ToString() : string.Empty);
			telemetryEvent.AddParameter("RunDeathsPerCharacter", value);
			value = MonoSingleton<Team>.Instance.CurrentCharacterType.ToString();
			telemetryEvent.AddParameter("LastCharacter", value);
			value = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentBaseSpeed.ToString();
			telemetryEvent.AddParameter("LastCharacterSpeed", value);
			value = ((MonoSingleton<Telemetry>.Instance.m_lastCollidedHazard != null) ? MonoSingleton<Telemetry>.Instance.m_lastCollidedHazard : "Unknown");
			telemetryEvent.AddParameter("LastObstacle", value);
			value = TracksManager.Instance.GetDifficultyAtCharacterPoint().ToString();
			telemetryEvent.AddParameter("LastDifficulty", value);
			TrackSegment trackSegment = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentSegment;
			if (trackSegment == null)
			{
				trackSegment = MonoSingleton<Team>.Instance.CurrentCharacter.LastKnownSegment;
			}
			value = ((!(trackSegment != null)) ? "Unknown" : trackSegment.Section.name);
			telemetryEvent.AddParameter("LastSectionID", value);
			value = ((!(trackSegment != null)) ? "Unknown" : trackSegment.name);
			telemetryEvent.AddParameter("LastSegmentID", value);
			value = ((!MonoSingleton<Team>.Instance.CurrentCharacter.CurrentLane.HasValue) ? "Unknown" : MonoSingleton<Team>.Instance.CurrentCharacter.CurrentLane.ToString());
			telemetryEvent.AddParameter("LastLane", value);
			value = PlayerState.Instance.GlobalMultiplier.ToString();
			telemetryEvent.AddParameter("GlobalMultiplier", value);
			telemetryEvent.AddParameter("XPBeforeRun", MonoSingleton<Telemetry>.Instance.m_startOfRunXP.ToString());
			value = string.Format("{0}|{1}|{2}|{3}", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeCharacterAbilityRevive_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeSpriteRevive_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeVIPRevive_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeVideoRevive_Run).ToString());
			telemetryEvent.AddParameter("FreeRevivesUsed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.PaidRevive_Run).ToString();
			telemetryEvent.AddParameter("PaidRevivesUsed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRSpentReviving_Run).ToString();
			telemetryEvent.AddParameter("PaidRevivesRSRSpent", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsCollected_Run).ToString();
			telemetryEvent.AddParameter("GoldRingsCollected", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBanked_Run).ToString();
			telemetryEvent.AddParameter("GoldRingsBanked", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_Run).ToString();
			telemetryEvent.AddParameter("RedStarRingsCollected", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.OrbsCollected_Run).ToString();
			telemetryEvent.AddParameter("OrbsCollected", value);
			value = string.Format("{0}|{1}|{2}|{3}|{4}|{5}", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CollectedMagnet_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CollectedShield_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.UsedEnerbeam_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CollectedScoreDoubler_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBundleSmallCollected_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBundleBigCollected_Run).ToString());
			telemetryEvent.AddParameter("PowerupsTriggeredTimes", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
			telemetryEvent.AddParameter("RunDistanceTotal", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
			telemetryEvent.AddParameter("PlaysTotal", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
			telemetryEvent.AddParameter("MissionsCompletedTotal", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionSkipped_TotalProfile).ToString();
			telemetryEvent.AddParameter("MissionsSkippedTotal", value);
			value = ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_Run) / 1000f).ToString();
			telemetryEvent.AddParameter("RunDuration", value);
			value = ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile) / 1000f).ToString();
			telemetryEvent.AddParameter("RunDurationTotal", value);
			value = string.Format("{0}|{1}", MonoSingleton<SpriteInventory>.Instance.GetNumSprites(), MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots);
			telemetryEvent.AddParameter("SpriteInventoryState", value);
			value = MonoSingleton<Telemetry>.Instance.m_startOfRunGoldRings.ToString();
			telemetryEvent.AddParameter("GoldRingsBalanceStart", value);
			value = MonoSingleton<Telemetry>.Instance.m_startOfRunRSR.ToString();
			telemetryEvent.AddParameter("RedStarRingsBalanceStart", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsMissedAprox_Run).ToString();
			telemetryEvent.AddParameter("GoldRingsMissed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRMissedAprox_Run).ToString();
			telemetryEvent.AddParameter("RedStarRingsMissed", value);
			value = string.Format("{0}|{1}|{2}|{3}", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.EnemiesDestroyed_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CrabDestroyed_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.BeeDestroyed_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MotoBugDestroyed_Run).ToString());
			telemetryEvent.AddParameter("EnemiesDestroyed", value);
			value = string.Format("{0}|{1}", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RailGrindDistanceGround_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RailGrindDistanceRails_Run).ToString());
			telemetryEvent.AddParameter("RailsDistance", value);
			value = string.Format("{0}|{1}|{2}", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.JumpedEnemy_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.JumpedObstacle_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NearMiss_Run).ToString());
			telemetryEvent.AddParameter("Avoidances", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.EnteredHoop_Run).ToString();
			telemetryEvent.AddParameter("HoopsEntered", value);
			value = ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FramesDrawnRunning_Run) / ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_Run) / 1000f)).ToString();
			telemetryEvent.AddParameter("FPS", value);
			value = MonoSingleton<Combo>.Instance.MaxComboAmountThisRun.ToString();
			telemetryEvent.AddParameter("MaxCombos", value);
			value = string.Format("{0}|{1}", PlayerState.Instance.Tickets, MonoSingleton<TicketManager>.Instance.MaxPlayerTickets);
			telemetryEvent.AddParameter("Tickets", value);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A5_InAppPurchaseCompleted(IAPTransactionInfo iapData, bool isAutoSuggestedPurchase)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("IAPCompletedClient");
			telemetryEvent.AddParameter("ProductID", iapData.ProductId);
			telemetryEvent.AddParameter("TransactionID", iapData.TransactionId);
			telemetryEvent.AddParameter("CurrencyISO", iapData.IapCurrency);
			telemetryEvent.AddParameter("Price", iapData.IapPrice);
			string value = ((!isAutoSuggestedPurchase) ? "0" : "1");
			telemetryEvent.AddParameter("AutoIAP", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RealMoneyPurchases_TotalProfile).ToString();
			telemetryEvent.AddParameter("IAPTotal", value);
			AddCommonTelemetryData(telemetryEvent);
			SendTelemetryEventInternal(telemetryEvent);
		}

		private void A6_SessionInfo()
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("SessionInfo");
			if (telemetryEvent != null)
			{
				long safeLocalPlayerID = ServerDispatch.SafeLocalPlayerID;
				string value = safeLocalPlayerID.ToString();
				telemetryEvent.AddParameter("PlayerID", value);
				if (safeLocalPlayerID != -1)
				{
					value = SLPluginSocial.LocalUser(SLSocialNetworkType.Facebook).id;
					value = ((value != null) ? value : string.Empty);
					telemetryEvent.AddParameter("FacebookID", value);
					value = SLPluginSocial.LocalUser(SLSocialNetworkType.GameCenter).id;
					value = ((value != null) ? value : string.Empty);
					telemetryEvent.AddParameter("GamecenterID", value);
				}
				AddCommonTelemetryData(telemetryEvent);
				value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumSessions_TotalProfile).ToString();
				telemetryEvent.AddParameter("SessionIndex", value);
				value = PlayerState.Instance.Rings.ToString();
				telemetryEvent.AddParameter("GRBalance", value);
				value = PlayerState.Instance.RedStarRings.ToString();
				telemetryEvent.AddParameter("RSRBalance", value);
				value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RealMoneyPurchases_TotalProfile).ToString();
				telemetryEvent.AddParameter("IAPTotal", value);
				if (MonoSingleton<SpriteInventory>.Instance != null)
				{
					value = string.Format("{0}|{1}", MonoSingleton<SpriteInventory>.Instance.GetNumSprites(), MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots);
					telemetryEvent.AddParameter("SpriteInventoryState", value);
				}
				SendTelemetryEventInternal(telemetryEvent);
			}
		}

		public static void A7_RunStageEnd(bool death)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("RunStageEnd");
			telemetryEvent.AddParameter("RunID", MonoSingleton<Telemetry>.Instance.m_currentRunGuid.ToString());
			string value = MonoSingleton<Telemetry>.Instance.m_characterWhenEnteringTunnel.ToString();
			telemetryEvent.AddParameter("Character", value);
			value = PlayerState.Instance.GetCharacterState(MonoSingleton<Telemetry>.Instance.m_characterWhenEnteringTunnel).UpgradableLevel.ToString();
			telemetryEvent.AddParameter("CharacterLevel", value);
			value = "0";
			for (int i = 0; i < MonoSingleton<Telemetry>.Instance.m_chars.Length; i++)
			{
				if (MonoSingleton<Telemetry>.Instance.m_chars[i] == MonoSingleton<Telemetry>.Instance.m_characterWhenEnteringTunnel)
				{
					value = (i + 1).ToString();
				}
			}
			telemetryEvent.AddParameter("CharacterSlotIndex", value);
			value = string.Format("{0}|{1}|{2}", (MonoSingleton<Telemetry>.Instance.m_sprites[0] != null) ? MonoSingleton<Telemetry>.Instance.m_sprites[0].Parent.Name : string.Empty, (MonoSingleton<Telemetry>.Instance.m_sprites[1] != null) ? MonoSingleton<Telemetry>.Instance.m_sprites[1].Parent.Name : string.Empty, (MonoSingleton<Telemetry>.Instance.m_sprites[2] != null) ? MonoSingleton<Telemetry>.Instance.m_sprites[2].Parent.Name : string.Empty);
			telemetryEvent.AddParameter("Sprites", value);
			value = string.Format("{0}|{1}|{2}", MonoSingleton<Telemetry>.Instance.m_spritesLevels[0], MonoSingleton<Telemetry>.Instance.m_spritesLevels[1], MonoSingleton<Telemetry>.Instance.m_spritesLevels[2]);
			telemetryEvent.AddParameter("SpriteLevels", value);
			value = string.Format("{0}|{1}|{2}", MonoSingleton<Telemetry>.Instance.m_spritesTypes[0], MonoSingleton<Telemetry>.Instance.m_spritesTypes[1], MonoSingleton<Telemetry>.Instance.m_spritesTypes[2]);
			telemetryEvent.AddParameter("SpriteTypes", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.Stages_Run).ToString();
			telemetryEvent.AddParameter("StageIndex", value);
			value = MonoSingleton<StageScoreMultiplier>.Instance.GetCurrentCriteria.ToString();
			telemetryEvent.AddParameter("StageBonus", value);
			value = ((!death) ? "Running" : "Ended");
			telemetryEvent.AddParameter("RunState", value);
			telemetryEvent.AddParameter("RunType", MonoSingleton<Telemetry>.Instance.m_currentRunType.ToString());
			if (MonoSingleton<Telemetry>.Instance.m_currentRunType == RunType.Event)
			{
				telemetryEvent.AddParameter("EventTitle", MonoSingleton<Telemetry>.Instance.m_currentRunEvent.Title);
				telemetryEvent.AddParameter("EventID", MonoSingleton<Telemetry>.Instance.m_currentRunEvent.EventId.ToString());
			}
			if (MonoSingleton<Telemetry>.Instance.m_currentRunType != RunType.Event)
			{
				Mission currentMission = MonoSingleton<MissionManager>.Instance.GetCurrentMission(true);
				if (currentMission != null)
				{
					telemetryEvent.AddParameter("PersistentMissionID", currentMission.name);
					value = ((!currentMission.IsComplete()) ? "No Action" : ((!currentMission.IsSkipped()) ? "Completed" : "Skipped"));
					telemetryEvent.AddParameter("PersistentMissionAction", value);
				}
				currentMission = MonoSingleton<MissionManager>.Instance.GetCurrentMission(false);
				if (currentMission != null)
				{
					telemetryEvent.AddParameter("TemporaryMissionID", currentMission.name);
					value = ((!currentMission.IsComplete()) ? "No Action" : ((!currentMission.IsSkipped()) ? "Completed" : "Skipped"));
					telemetryEvent.AddParameter("TemporaryMissionAction", value);
				}
			}
			value = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank.ToString();
			telemetryEvent.AddParameter("CurrentLeague", value);
			value = ((float)MonoSingleton<Scoring>.Instance.GetTotalScore() - MonoSingleton<Telemetry>.Instance.m_scorePreviousStage).ToString();
			MonoSingleton<Telemetry>.Instance.m_scorePreviousStage = MonoSingleton<Scoring>.Instance.GetTotalScore();
			telemetryEvent.AddParameter("StageScore", value);
			value = ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_Stage) / 1000f).ToString();
			telemetryEvent.AddParameter("StageDuration", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_Stage).ToString();
			telemetryEvent.AddParameter("StageDistance", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
			telemetryEvent.AddParameter("PlaysTotal", value);
			if (!death)
			{
				value = MonoSingleton<Team>.Instance.CurrentCharacterType.ToString();
				telemetryEvent.AddParameter("NextStageCharacter", value);
			}
			telemetryEvent.AddParameter("XPBeforeRun", MonoSingleton<Telemetry>.Instance.m_startOfRunXP.ToString());
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsCollected_Stage).ToString();
			telemetryEvent.AddParameter("StageGoldRingsCollected", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBanked_Stage).ToString();
			telemetryEvent.AddParameter("StageGoldRingsBanked", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_Stage).ToString();
			telemetryEvent.AddParameter("StageRedStarRingsCollected", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.OrbsCollected_Stage).ToString();
			telemetryEvent.AddParameter("StageOrbsCollected", value);
			value = string.Format("{0}|{1}|{2}|{3}|{4}|{5}", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CollectedMagnet_Stage).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CollectedShield_Stage).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.UsedEnerbeam_Stage).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CollectedScoreDoubler_Stage).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBundleSmallCollected_Stage).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBundleBigCollected_Stage).ToString());
			telemetryEvent.AddParameter("StagePowerupsTriggeredTimes", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.Deaths_Stage).ToString();
			telemetryEvent.AddParameter("StageDeaths", value);
			value = string.Format("{0}|{1}|{2}|{3}", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeCharacterAbilityRevive_Stage).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeSpriteRevive_Stage).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeVIPRevive_Stage).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeVideoRevive_Stage).ToString());
			telemetryEvent.AddParameter("StageFreeRevivesUsed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.PaidRevive_Run).ToString();
			telemetryEvent.AddParameter("StagePaidRevivesUsed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.HeadStartUsed_Stage).ToString();
			telemetryEvent.AddParameter("StageHeadstartUsed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.UsedDash_Stage).ToString();
			telemetryEvent.AddParameter("StageDashUsedTimes", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FinalDashUsed_Stage).ToString();
			telemetryEvent.AddParameter("StageFinalDashUsed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsMissedAprox_Stage).ToString();
			telemetryEvent.AddParameter("GoldRingsMissed", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRMissedAprox_Stage).ToString();
			telemetryEvent.AddParameter("RedStarRingsMissed", value);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A8_LogMissionComplete(Mission mission)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("MissionCompleted");
			string value = ((!mission.m_InOneRun) ? "Persistent" : "Temporary");
			string value2 = mission.name;
			string value3 = ((!mission.IsSkipped()) ? "Complete" : "Skipped");
			string value4 = ((!mission.m_IsChainA) ? PlayerState.Instance.ChainBMissionRuns.ToString() : PlayerState.Instance.ChainAMissionRuns.ToString());
			string value5 = mission.GetRunStageIdx().ToString();
			string value6 = "None";
			string value7 = "-1";
			if (MonoSingleton<Team>.Instance.CurrentCharacter != null)
			{
				CharacterDefines.Type characterType = MonoSingleton<Team>.Instance.CurrentCharacter.GetCharacterType();
				if (characterType != CharacterDefines.Type.None)
				{
					value6 = CharacterDefines.GetBundleName(characterType);
					value7 = PlayerState.Instance.GetCharacterState(characterType).UpgradableLevel.ToString();
				}
			}
			string value8 = (mission.m_ID + 1).ToString();
			string value9 = PlayerState.Instance.XP.ToString();
			string value10 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
			string value11 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
			string value12 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
			string value13 = ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile) / 1000f).ToString();
			string value14 = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank.ToString();
			telemetryEvent.AddParameter("MissionType", value);
			telemetryEvent.AddParameter("MissionID", value2);
			telemetryEvent.AddParameter("CompletionState", value3);
			telemetryEvent.AddParameter("MissionRuns", value4);
			telemetryEvent.AddParameter("CurrentRunStageIndex", value5);
			telemetryEvent.AddParameter("CurrentCharacter", value6);
			telemetryEvent.AddParameter("CurrentCharacterLevel", value7);
			telemetryEvent.AddParameter("MissionIndex", value8);
			telemetryEvent.AddParameter("XP", value9);
			telemetryEvent.AddParameter("MissionsCompletedTotal", value10);
			telemetryEvent.AddParameter("PlaysTotal", value11);
			telemetryEvent.AddParameter("RunDistanceTotal", value12);
			telemetryEvent.AddParameter("RunDurationTotal", value13);
			telemetryEvent.AddParameter("CurrentLeague", value14);
			if (mission.IsComplete())
			{
				Reward component = mission.gameObject.GetComponent<Reward>();
				if (component != null)
				{
					string productID = component.ProductID;
					string value15 = component.RewardInteger.ToString();
					telemetryEvent.AddParameter("RewardItem", productID);
					telemetryEvent.AddParameter("RewardQuantity", value15);
				}
			}
			if (mission.IsSkipped())
			{
				VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(mission.SkipProductID);
				int cost;
				VendorProduct.ProductCost.Type type;
				product.CalculateCost(mission.SkipCostIndex, out cost, out type);
				string value16 = type.ToString();
				string value17 = cost.ToString();
				telemetryEvent.AddParameter("SkipCurrency", value16);
				telemetryEvent.AddParameter("SkipCost", value17);
			}
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A9_SpriteUpgrade(DurableSpriteInstance sprite, Vendor.VendorContext vendorContext, SpriteInstance[] spritesUsed = null)
		{
			string value = ((!sprite.EvolvedLastLevel()) ? "Upgrade" : "Evolve");
			string value2 = "Durable Sprite";
			string value3 = sprite.Parent.Name;
			int level = (int)sprite.GetLevel();
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < MonoSingleton<SpriteInventory>.Instance.GetNumSprites(); i++)
			{
				DurableSpriteInstance spriteAsDurable = MonoSingleton<SpriteInventory>.Instance.GetSpriteAsDurable(i);
				if (spriteAsDurable != null)
				{
					DurableSprite.Level level2 = spriteAsDurable.GetLevel();
					num = (int)(num + level2);
					num2 += ((level2 > spriteAsDurable.Parent.EvolveToAdultLevel) ? 2 : ((level2 > spriteAsDurable.Parent.EvolveToTeenLevel) ? 1 : 0));
				}
			}
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(vendorContext.ProductID);
			int cost = 0;
			VendorProduct.ProductCost.Type type;
			product.CalculateCost(0, out cost, out type);
			string value4 = ((spritesUsed == null) ? type.ToString() : "Sprites");
			int num3 = ((spritesUsed == null) ? cost : spritesUsed.Length);
			string text = string.Empty;
			string text2 = string.Empty;
			if (spritesUsed != null)
			{
				foreach (SpriteInstance spriteInstance in spritesUsed)
				{
					if (spriteInstance != null)
					{
						if (text.Length > 0)
						{
							text += "|";
						}
						text += spriteInstance.Parent.Name;
						int num4 = 0;
						if (spriteInstance.Parent.Type == SpriteDefines.SpriteType.Durable)
						{
							DurableSpriteInstance durableSpriteInstance = (DurableSpriteInstance)spriteInstance;
							num4 = (int)(durableSpriteInstance.GetLevel() + 1);
						}
						else if (spriteInstance.Parent.Type == SpriteDefines.SpriteType.Consumable)
						{
							ConsumableSpriteInstance consumableSpriteInstance = (ConsumableSpriteInstance)spriteInstance;
							num4 = consumableSpriteInstance.Parent.Rank + 1;
						}
						if (text2.Length > 0)
						{
							text2 += "|";
						}
						text2 += num4;
					}
				}
			}
			string value5 = PlayerState.Instance.XP.ToString();
			string value6 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
			string value7 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
			string value8 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
			string value9 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile).ToString();
			string value10 = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank.ToString();
			TelemetryEvent telemetryEvent = new TelemetryEvent("ItemUpgrade");
			telemetryEvent.AddParameter("ActionType", value);
			telemetryEvent.AddParameter("ItemType", value2);
			telemetryEvent.AddParameter("ItemID", value3);
			telemetryEvent.AddParameter("UpgradeLevel", (level + 1).ToString());
			telemetryEvent.AddParameter("SpriteUpgradesTotal", num.ToString());
			telemetryEvent.AddParameter("SpriteEvolvesTotal", num2.ToString());
			telemetryEvent.AddParameter("CurrencyUsed", value4);
			telemetryEvent.AddParameter("QuantityUsed", num3.ToString());
			if (spritesUsed != null)
			{
				telemetryEvent.AddParameter("SpritesUsed", text);
				telemetryEvent.AddParameter("SpritesLevelUsed", text2);
			}
			telemetryEvent.AddParameter("XP", value5);
			telemetryEvent.AddParameter("PlaysTotal", value6);
			telemetryEvent.AddParameter("MissionsCompletedTotal", value7);
			telemetryEvent.AddParameter("RunDistanceTotal", value8);
			telemetryEvent.AddParameter("RunDurationTotal", value9);
			telemetryEvent.AddParameter("CurrentLeague", value10);
			telemetryEvent.AddParameter("Location", GetSceneLocationForMetrics());
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A9_CharacterUpgrade(Vendor.VendorContext vendorContext)
		{
			CharacterDefines.Type character = (CharacterDefines.Type)vendorContext.Metadata;
			int upgradableLevel = PlayerState.Instance.GetCharacterState(character).UpgradableLevel;
			int num = MonoSingleton<CharacterAbilityLevels>.Instance.firstAbilityLockedLevel + 1;
			int num2 = MonoSingleton<CharacterAbilityLevels>.Instance.secondAbilityLockedLevel + 1;
			string value = ((upgradableLevel != num && upgradableLevel != num2) ? "Upgrade" : "Evolve");
			string value2 = "Character";
			string value3 = character.ToString();
			int num3 = 0;
			int num4 = 0;
			foreach (CharacterDefines.Type value11 in Enum.GetValues(typeof(CharacterDefines.Type)))
			{
				num3 += PlayerState.Instance.GetCharacterState(value11).UpgradableLevel;
				num4 += ((upgradableLevel < num2) ? ((upgradableLevel >= num2) ? 1 : 0) : 2);
			}
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(vendorContext.ProductID);
			int cost = 0;
			VendorProduct.ProductCost.Type type;
			product.CalculateCost(0, out cost, out type);
			string value4 = type.ToString();
			int num5 = cost;
			string value5 = PlayerState.Instance.XP.ToString();
			string value6 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
			string value7 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
			string value8 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
			string value9 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile).ToString();
			string value10 = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank.ToString();
			string sceneLocationForMetrics = GetSceneLocationForMetrics();
			TelemetryEvent telemetryEvent = new TelemetryEvent("ItemUpgrade");
			telemetryEvent.AddParameter("ActionType", value);
			telemetryEvent.AddParameter("ItemType", value2);
			telemetryEvent.AddParameter("ItemID", value3);
			telemetryEvent.AddParameter("UpgradeLevel", upgradableLevel.ToString());
			telemetryEvent.AddParameter("CharacterUpgradesTotal", num3.ToString());
			telemetryEvent.AddParameter("CharacturEvolvesTotal", num4.ToString());
			telemetryEvent.AddParameter("CurrencyUsed", value4);
			telemetryEvent.AddParameter("QuantityUsed", num5.ToString());
			telemetryEvent.AddParameter("XP", value5);
			telemetryEvent.AddParameter("PlaysTotal", value6);
			telemetryEvent.AddParameter("MissionsCompletedTotal", value7);
			telemetryEvent.AddParameter("RunDistanceTotal", value8);
			telemetryEvent.AddParameter("RunDurationTotal", value9);
			telemetryEvent.AddParameter("CurrentLeague", value10);
			telemetryEvent.AddParameter("Location", sceneLocationForMetrics);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A10_SpriteUsed(SpriteInstance sprite, A10_SpriteUsedType type, Vendor.VendorContext context = null)
		{
			string text = sprite.Parent.Name;
			string value = string.Empty;
			int num = 0;
			int num2 = 1;
			int num3 = 0;
			int num4 = 0;
			if (sprite.Parent.Type == SpriteDefines.SpriteType.Consumable)
			{
				ConsumableSpriteInstance consumableSpriteInstance = (ConsumableSpriteInstance)sprite;
				value = "Consumable";
				num = consumableSpriteInstance.Parent.Rank;
				num3 = 1;
			}
			else if (sprite.Parent.Type == SpriteDefines.SpriteType.Durable)
			{
				DurableSpriteInstance durableSpriteInstance = (DurableSpriteInstance)sprite;
				value = "Durable";
				num = (int)durableSpriteInstance.GetLevel();
				num3 = 0;
				int firstAbilityLockedLevel = MonoSingleton<CharacterAbilityLevels>.Instance.firstAbilityLockedLevel;
				int secondAbilityLockedLevel = MonoSingleton<CharacterAbilityLevels>.Instance.secondAbilityLockedLevel;
				num4 = ((num > secondAbilityLockedLevel) ? 2 : ((num > firstAbilityLockedLevel) ? 1 : 0));
			}
			string value2 = string.Empty;
			string value3 = string.Empty;
			int numSprites = MonoSingleton<SpriteInventory>.Instance.GetNumSprites();
			int numUnlockedSlots = MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots;
			string value4 = numSprites.ToString() + "|" + numUnlockedSlots;
			int num5 = -1;
			switch (type)
			{
			case A10_SpriteUsedType.Run:
				value2 = "Run";
				value3 = MonoSingleton<Telemetry>.Instance.m_currentRunType.ToString();
				if (MonoSingleton<Telemetry>.Instance.m_currentRunType == RunType.Event)
				{
					value3 = MonoSingleton<Telemetry>.Instance.m_currentRunEvent.Title;
				}
				break;
			case A10_SpriteUsedType.Evolve:
				value2 = "Sprite Evolve";
				value3 = text;
				num5 = num4;
				break;
			case A10_SpriteUsedType.Currency:
				value2 = "Currency";
				value3 = context.ProductID.ToString();
				break;
			}
			string value5 = PlayerState.Instance.XP.ToString();
			string value6 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
			string value7 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
			string value8 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
			string value9 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile).ToString();
			string value10 = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank.ToString();
			string sceneLocationForMetrics = GetSceneLocationForMetrics();
			TelemetryEvent telemetryEvent = new TelemetryEvent("SpriteUsed");
			telemetryEvent.AddParameter("SpriteType", value);
			telemetryEvent.AddParameter("SpriteName", text);
			telemetryEvent.AddParameter("SpriteLevel", (num + 1).ToString());
			telemetryEvent.AddParameter("QuantityUsed", num2.ToString());
			telemetryEvent.AddParameter("SpriteConsumed", num3.ToString());
			telemetryEvent.AddParameter("TargetType", value2);
			telemetryEvent.AddParameter("TargetItem", value3);
			if (num5 >= 0)
			{
				telemetryEvent.AddParameter("TargetLevel", num5.ToString());
			}
			telemetryEvent.AddParameter("XP", value5);
			telemetryEvent.AddParameter("PlaysTotal", value6);
			telemetryEvent.AddParameter("MissionsCompletedTotal", value7);
			telemetryEvent.AddParameter("RunDistanceTotal", value8);
			telemetryEvent.AddParameter("RunDurationTotal", value9);
			telemetryEvent.AddParameter("CurrentLeague", value10);
			telemetryEvent.AddParameter("Location", sceneLocationForMetrics);
			telemetryEvent.AddParameter("SpriteInventoryState", value4);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A11_MysteryBoxOpened()
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("MysteryBoxOpened");
			BenefitData? benefitData = ProductToBenefitData(MonoSingleton<Vendor>.Instance.GetProduct(MonoSingleton<PrizeManager>.Instance.PrizeLog[0].ProductId), MonoSingleton<PrizeManager>.Instance.PrizeLog[0].Quantity, MonoSingleton<PrizeManager>.Instance.PrizeLog[0].Context, 0, true);
			if (!benefitData.HasValue)
			{
				return;
			}
			telemetryEvent.AddParameter("BoxName", benefitData.Value.BenefitID);
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			for (int i = 1; i < MonoSingleton<PrizeManager>.Instance.PrizeLog.Count; i++)
			{
				BenefitData? benefitData2 = ProductToBenefitData(MonoSingleton<Vendor>.Instance.GetProduct(MonoSingleton<PrizeManager>.Instance.PrizeLog[i].ProductId), MonoSingleton<PrizeManager>.Instance.PrizeLog[i].Quantity, MonoSingleton<PrizeManager>.Instance.PrizeLog[i].Context, 0, true);
				if (benefitData2.HasValue)
				{
					if (i != 1)
					{
						text += "|";
						text2 += "|";
						text3 += "|";
						text4 += "|";
					}
					text += benefitData2.Value.BenefitType;
					text2 += benefitData2.Value.BenefitID;
					text3 += benefitData2.Value.BenefitGrantedLevel;
					text4 += benefitData2.Value.QuantityGranted;
				}
			}
			telemetryEvent.AddParameter("ItemTypes", text);
			telemetryEvent.AddParameter("ItemIds", text2);
			telemetryEvent.AddParameter("ItemLevels", text3);
			telemetryEvent.AddParameter("ItemQuantities", text4);
			telemetryEvent.AddParameter("Source", "MysteryBoxOpened");
			telemetryEvent.AddParameter("CurrencyUsed", benefitData.Value.Currency);
			telemetryEvent.AddParameter("QuantityUsed", benefitData.Value.Price);
			string value = PlayerState.Instance.XP.ToString();
			telemetryEvent.AddParameter("XP", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
			telemetryEvent.AddParameter("PlaysTotal", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
			telemetryEvent.AddParameter("MissionsCompletedTotal", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
			telemetryEvent.AddParameter("RunDistanceTotal", value);
			value = ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile) / 1000f).ToString();
			telemetryEvent.AddParameter("RunDurationTotal", value);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A12_IncentivisedAdRewarded(VendorProduct product, int quantity, string provider)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("IncentivisedAdRewarded");
			telemetryEvent.AddParameter("AdProvider", provider);
			string productID = product.ProductID;
			telemetryEvent.AddParameter("RewardCurrency", productID);
			productID = quantity.ToString();
			telemetryEvent.AddParameter("RewardValue", productID);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A13_ProgressEventAction(SonicDash.Events.Event theEvent, string eventState)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("ProgressEventAction");
			telemetryEvent.AddParameter("EventId", theEvent.EventId.ToString());
			telemetryEvent.AddParameter("EventAction", eventState);
			telemetryEvent.AddParameter("TimeSinceEventStart", ((int)(0.0 - theEvent.TimeUntilStart.TotalSeconds)/*cast due to .constrained prefix*/).ToString());
			telemetryEvent.AddParameter("TimeToEventEnd", ((int)theEvent.TimeRemaining.TotalSeconds/*cast due to .constrained prefix*/).ToString());
			if (eventState.Equals("Event Reward"))
			{
				telemetryEvent.AddParameter("RewardItem", theEvent.LatestReward);
				telemetryEvent.AddParameter("RewardQuantity", "1");
			}
			AddCommonTelemetryData(telemetryEvent);
			telemetryEvent.AddParameter("CompletionPercent", ((int)theEvent.PercentageComplete()/*cast due to .constrained prefix*/).ToString());
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A14_LeaderboardEventAction(SonicDash.Events.Event theEvent, string eventState)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("LeaderboardEventAction");
			telemetryEvent.AddParameter("EventId", theEvent.EventId.ToString());
			telemetryEvent.AddParameter("EventAction", eventState);
			telemetryEvent.AddParameter("TimeSinceEventStart", ((int)(0.0 - theEvent.TimeUntilStart.TotalSeconds)/*cast due to .constrained prefix*/).ToString());
			telemetryEvent.AddParameter("TimeToEventEnd", ((int)theEvent.TimeRemaining.TotalSeconds/*cast due to .constrained prefix*/).ToString());
			if (eventState.Equals("Event Complete"))
			{
				telemetryEvent.AddParameter("RewardItem", theEvent.LatestReward);
				telemetryEvent.AddParameter("RewardQuantity", "1");
			}
			AddCommonTelemetryData(telemetryEvent);
			int position;
			int total;
			theEvent.LocalPlayerRanking(out position, out total);
			telemetryEvent.AddParameter("LeaderboardPosition", position.ToString());
			telemetryEvent.AddParameter("LeaderboardSize", total.ToString());
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A15_RankingEventAction(SonicDash.Events.Event theEvent, string eventState)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("RankingEventAction");
			telemetryEvent.AddParameter("EventId", theEvent.EventId.ToString());
			telemetryEvent.AddParameter("EventAction", eventState);
			telemetryEvent.AddParameter("TimeSinceEventStart", ((int)(0.0 - theEvent.TimeUntilStart.TotalSeconds)/*cast due to .constrained prefix*/).ToString());
			telemetryEvent.AddParameter("TimeToEventEnd", ((int)theEvent.TimeRemaining.TotalSeconds/*cast due to .constrained prefix*/).ToString());
			if (eventState.Equals("Event End"))
			{
				int num = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank;
				if (theEvent.PromotionConfirmed)
				{
					num++;
				}
				telemetryEvent.AddParameter("NewLeague", num.ToString());
				telemetryEvent.AddParameter("RewardItem", theEvent.LatestReward);
				telemetryEvent.AddParameter("RewardQuantity", "1");
			}
			AddCommonTelemetryData(telemetryEvent);
			int position;
			int total;
			theEvent.LocalPlayerRanking(out position, out total);
			telemetryEvent.AddParameter("LeaderboardPosition", position.ToString());
			telemetryEvent.AddParameter("LeaderboardSize", total.ToString());
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A16_GlobalEventAction(SonicDash.Events.Event theEvent, string eventState)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("GlobalEventAction");
			telemetryEvent.AddParameter("EventId", theEvent.EventId.ToString());
			telemetryEvent.AddParameter("EventAction", eventState);
			telemetryEvent.AddParameter("TimeSinceEventStart", ((int)(0.0 - theEvent.TimeUntilStart.TotalSeconds)/*cast due to .constrained prefix*/).ToString());
			telemetryEvent.AddParameter("TimeToEventEnd", ((int)theEvent.TimeRemaining.TotalSeconds/*cast due to .constrained prefix*/).ToString());
			if (eventState.Equals("Event Reward"))
			{
				telemetryEvent.AddParameter("RewardItem", theEvent.LatestReward);
				telemetryEvent.AddParameter("RewardQuantity", "1");
			}
			AddCommonTelemetryData(telemetryEvent);
			int position;
			int total;
			theEvent.LocalPlayerRanking(out position, out total);
			telemetryEvent.AddParameter("CurrentBracket", ((int)theEvent.GetSegmentPercentage(position)/*cast due to .constrained prefix*/).ToString());
			telemetryEvent.AddParameter("CompletionPercent", ((int)theEvent.PercentageComplete()/*cast due to .constrained prefix*/).ToString());
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A17_DailyEventAction(SonicDash.Events.Event theEvent, string eventState)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("DailyEventAction");
			telemetryEvent.AddParameter("EventId", theEvent.EventId.ToString());
			telemetryEvent.AddParameter("EventAction", eventState);
			telemetryEvent.AddParameter("TimeSinceEventStart", ((int)(0.0 - theEvent.TimeUntilStart.TotalSeconds)/*cast due to .constrained prefix*/).ToString());
			telemetryEvent.AddParameter("TimeToEventEnd", ((int)theEvent.TimeRemaining.TotalSeconds/*cast due to .constrained prefix*/).ToString());
			if (eventState.Equals("Event Reward"))
			{
				telemetryEvent.AddParameter("RewardItem", theEvent.LatestReward);
				telemetryEvent.AddParameter("RewardQuantity", "1");
			}
			AddCommonTelemetryData(telemetryEvent);
			telemetryEvent.AddParameter("CompletionPercent", ((int)theEvent.PercentageComplete()/*cast due to .constrained prefix*/).ToString());
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A18_PlayerIDChange(string typeID, string oldID, string newID)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("PlayerIDChange");
			telemetryEvent.AddParameter("IDType", typeID);
			string value = ((oldID != null) ? oldID : string.Empty);
			telemetryEvent.AddParameter("OldID", value);
			value = ((newID != null) ? newID : string.Empty);
			telemetryEvent.AddParameter("NewID", value);
			if (PlayerState.Instance != null)
			{
				value = PlayerState.Instance.XP.ToString();
				telemetryEvent.AddParameter("XP", value);
			}
			if (MonoSingleton<PlayerStats>.Instance != null)
			{
				value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
				telemetryEvent.AddParameter("PlaysTotal", value);
				value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
				telemetryEvent.AddParameter("MissionsCompletedTotal", value);
				value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
				telemetryEvent.AddParameter("RunDistanceTotal", value);
				value = ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile) / 1000f).ToString();
				telemetryEvent.AddParameter("RunDurationTotal", value);
			}
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A19_SpriteGranted(SpriteInstance sprite, string benefitSource)
		{
			string value = sprite.Parent.Name;
			string value2 = string.Empty;
			int num = 0;
			if (sprite.Parent.Type == SpriteDefines.SpriteType.Consumable)
			{
				ConsumableSpriteInstance consumableSpriteInstance = (ConsumableSpriteInstance)sprite;
				value2 = "Consumable";
				num = consumableSpriteInstance.Parent.Rank;
			}
			else if (sprite.Parent.Type == SpriteDefines.SpriteType.Durable)
			{
				DurableSpriteInstance durableSpriteInstance = (DurableSpriteInstance)sprite;
				value2 = "Durable";
				num = (int)durableSpriteInstance.GetLevel();
			}
			int numSprites = MonoSingleton<SpriteInventory>.Instance.GetNumSprites();
			int numUnlockedSlots = MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots;
			string value3 = numSprites.ToString() + "|" + numUnlockedSlots;
			string value4 = ((PlayerState.Instance == null) ? string.Empty : PlayerState.Instance.XP.ToString());
			string value5 = string.Empty;
			string value6 = string.Empty;
			string value7 = string.Empty;
			string value8 = string.Empty;
			if ((bool)MonoSingleton<PlayerStats>.Instance)
			{
				value5 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
				value6 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
				value7 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
				value8 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile).ToString();
			}
			string value9 = ((!(MonoSingleton<ServerDispatchEvents>.Instance != null)) ? string.Empty : MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank.ToString());
			string sceneLocationForMetrics = GetSceneLocationForMetrics();
			TelemetryEvent telemetryEvent = new TelemetryEvent("SpriteGranted");
			telemetryEvent.AddParameter("SpriteType", value2);
			telemetryEvent.AddParameter("SpriteName", value);
			telemetryEvent.AddParameter("SpriteLevel", (num + 1).ToString());
			telemetryEvent.AddParameter("XP", value4);
			telemetryEvent.AddParameter("PlaysTotal", value5);
			telemetryEvent.AddParameter("MissionsCompletedTotal", value6);
			telemetryEvent.AddParameter("RunDistanceTotal", value7);
			telemetryEvent.AddParameter("RunDurationTotal", value8);
			telemetryEvent.AddParameter("CurrentLeague", value9);
			telemetryEvent.AddParameter("Location", sceneLocationForMetrics);
			telemetryEvent.AddParameter("SpriteInventoryState", value3);
			telemetryEvent.AddParameter("Source", benefitSource);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A21_AdShown(string adProvider, bool rewarded, bool skipped)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("AdShown");
			telemetryEvent.AddParameter("AdProvider", adProvider);
			string value = ((!rewarded) ? "None" : "Incenticised");
			telemetryEvent.AddParameter("RewardType", value);
			value = ((!skipped) ? "0" : "1");
			telemetryEvent.AddParameter("Skipped", value);
			value = "Unknown";
			if (DialogSystem.Instance.CurrentPage != null)
			{
				value = DialogSystem.Instance.CurrentPage.name;
			}
			else if (MenuSystem.Instance.CurrentPage != null)
			{
				value = MenuSystem.Instance.CurrentPage.name;
			}
			telemetryEvent.AddParameter("Location", value);
			SendTelemetryEventInternal(telemetryEvent);
		}

		private void A23_BootTime()
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("BootTime");
			float num = Time.realtimeSinceStartup - MonoSingleton<BootFlow>.Instance.TimeWhenLoaded;
			string value = string.Format("{0}|{1}", MonoSingleton<BootFlow>.Instance.TimeWhenLoaded.ToString("0.##"), num.ToString("0.##"));
			telemetryEvent.AddParameter("LoadingTime", value);
			value = PlayerState.Instance.XP.ToString();
			telemetryEvent.AddParameter("XP", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
			telemetryEvent.AddParameter("PlaysTotal", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
			telemetryEvent.AddParameter("MissionsCompletedTotal", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
			telemetryEvent.AddParameter("RunDistanceTotal", value);
			value = ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile) / 1000f).ToString();
			telemetryEvent.AddParameter("RunDurationTotal", value);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A24_RunRevive(string reviveType, string reviveSource, int cost)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("RunRevive");
			telemetryEvent.AddParameter("RunID", MonoSingleton<Telemetry>.Instance.m_currentRunGuid.ToString());
			string value = MonoSingleton<Team>.Instance.CurrentCharacterType.ToString();
			telemetryEvent.AddParameter("ActiveCharacter", value);
			value = PlayerState.Instance.GetCharacterState(MonoSingleton<Team>.Instance.CurrentCharacterType).UpgradableLevel.ToString();
			telemetryEvent.AddParameter("ActiveCharacterLevel", value);
			value = "0";
			for (int i = 0; i < MonoSingleton<Telemetry>.Instance.m_chars.Length; i++)
			{
				if (MonoSingleton<Telemetry>.Instance.m_chars[i] == MonoSingleton<Team>.Instance.CurrentCharacterType)
				{
					value = (i + 1).ToString();
				}
			}
			telemetryEvent.AddParameter("CharacterSlotIndex", value);
			value = string.Format("{0}|{1}|{2}", (MonoSingleton<Telemetry>.Instance.m_sprites[0] != null) ? MonoSingleton<Telemetry>.Instance.m_sprites[0].Parent.Name : string.Empty, (MonoSingleton<Telemetry>.Instance.m_sprites[1] != null) ? MonoSingleton<Telemetry>.Instance.m_sprites[1].Parent.Name : string.Empty, (MonoSingleton<Telemetry>.Instance.m_sprites[2] != null) ? MonoSingleton<Telemetry>.Instance.m_sprites[2].Parent.Name : string.Empty);
			telemetryEvent.AddParameter("Sprites", value);
			value = string.Format("{0}|{1}|{2}", MonoSingleton<Telemetry>.Instance.m_spritesLevels[0], MonoSingleton<Telemetry>.Instance.m_spritesLevels[1], MonoSingleton<Telemetry>.Instance.m_spritesLevels[2]);
			telemetryEvent.AddParameter("SpriteLevels", value);
			value = string.Format("{0}|{1}|{2}", MonoSingleton<Telemetry>.Instance.m_spritesTypes[0], MonoSingleton<Telemetry>.Instance.m_spritesTypes[1], MonoSingleton<Telemetry>.Instance.m_spritesTypes[2]);
			telemetryEvent.AddParameter("SpriteTypes", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.Stages_Run).ToString();
			telemetryEvent.AddParameter("StageIndex", value);
			value = MonoSingleton<StageScoreMultiplier>.Instance.GetCurrentCriteria.ToString();
			telemetryEvent.AddParameter("StageBonus", value);
			telemetryEvent.AddParameter("ReviveType", reviveType);
			telemetryEvent.AddParameter("ReviveSource", reviveSource);
			value = cost.ToString();
			telemetryEvent.AddParameter("ReviveCost", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.UsedRevive_Run).ToString();
			telemetryEvent.AddParameter("ReviveIndex", value);
			value = MonoSingleton<Scoring>.Instance.GetTotalScore().ToString();
			telemetryEvent.AddParameter("RunScore", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsCollected_Run).ToString();
			telemetryEvent.AddParameter("GoldRingsCollected", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBanked_Run).ToString();
			telemetryEvent.AddParameter("GoldRingsBanked", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_Run).ToString();
			telemetryEvent.AddParameter("RedStarRingsCollected", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.OrbsCollected_Run).ToString();
			telemetryEvent.AddParameter("OrbsCollected", value);
			value = string.Format("{0}|{1}|{2}|{3}|{4}|{5}", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CollectedMagnet_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CollectedShield_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.UsedEnerbeam_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CollectedScoreDoubler_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBundleSmallCollected_Run).ToString(), MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBundleBigCollected_Run).ToString());
			telemetryEvent.AddParameter("PowerupsTriggeredTimes", value);
			value = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_Run).ToString();
			telemetryEvent.AddParameter("RunDistance", value);
			value = ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_Run) / 1000f).ToString();
			telemetryEvent.AddParameter("RunDuration", value);
			value = PlayerState.Instance.GlobalMultiplier.ToString();
			telemetryEvent.AddParameter("GlobalMultiplier", value);
			value = ((MonoSingleton<Telemetry>.Instance.m_lastCollidedHazard != null) ? MonoSingleton<Telemetry>.Instance.m_lastCollidedHazard : "Unknown");
			telemetryEvent.AddParameter("LastObstacle", value);
			value = TracksManager.Instance.GetDifficultyAtCharacterPoint().ToString();
			telemetryEvent.AddParameter("LastDifficulty", value);
			TrackSegment trackSegment = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentSegment;
			if (trackSegment == null)
			{
				trackSegment = MonoSingleton<Team>.Instance.CurrentCharacter.LastKnownSegment;
			}
			value = ((!(trackSegment != null)) ? "Unknown" : trackSegment.Section.name);
			telemetryEvent.AddParameter("LastSectionID", value);
			value = ((!(trackSegment != null)) ? "Unknown" : trackSegment.name);
			telemetryEvent.AddParameter("LastSegmentID", value);
			value = ((!MonoSingleton<Team>.Instance.CurrentCharacter.CurrentLane.HasValue) ? "Unknown" : MonoSingleton<Team>.Instance.CurrentCharacter.CurrentLane.ToString());
			telemetryEvent.AddParameter("LastLane", value);
			value = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentBaseSpeed.ToString();
			telemetryEvent.AddParameter("LastCharacterSpeed", value);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A25_NotificationDialogShown(bool confirmed)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("NotificationDialogShown");
			string value = ((!confirmed) ? "NO" : "YES");
			telemetryEvent.AddParameter("DialogID", "CatchAll");
			telemetryEvent.AddParameter("ButtonClicked", value);
			string value2 = PlayerState.Instance.XP.ToString();
			string value3 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
			string value4 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
			string value5 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
			string value6 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile).ToString();
			telemetryEvent.AddParameter("XP", value2);
			telemetryEvent.AddParameter("PlaysTotal", value3);
			telemetryEvent.AddParameter("MissionsCompletedTotal", value4);
			telemetryEvent.AddParameter("RunDistanceTotal", value5);
			telemetryEvent.AddParameter("RunDurationTotal", value6);
			telemetryEvent.AddParameter("Location", GetSceneLocationForMetrics());
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A26_RateMeDialogShown(string button)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("RateMeDialogShown");
			telemetryEvent.AddParameter("ButtonClicked", button);
			telemetryEvent.AddParameter("DialogShownTimes", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RateUsDialogShown_TotalProfile).ToString());
			string value = PlayerState.Instance.XP.ToString();
			string value2 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString();
			string value3 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString();
			string value4 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_TotalProfile).ToString();
			string value5 = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_TotalProfile).ToString();
			telemetryEvent.AddParameter("XP", value);
			telemetryEvent.AddParameter("PlaysTotal", value2);
			telemetryEvent.AddParameter("MissionsCompletedTotal", value3);
			telemetryEvent.AddParameter("RunDistanceTotal", value4);
			telemetryEvent.AddParameter("RunDurationTotal", value5);
			telemetryEvent.AddParameter("Location", GetSceneLocationForMetrics());
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A27_PlayerLevelUp(int previousLevel, int currentLevel, string[] rewardedIds, float[] rewardedQuant, bool[] shouldNotify)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("PlayerLevelUp");
			telemetryEvent.AddParameter("NewLevel", (currentLevel + 1).ToString());
			telemetryEvent.AddParameter("BestScore", PlayerState.Instance.BestScore.ToString());
			telemetryEvent.AddParameter("CharactersUnlocked", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CharactersUnlocked_TotalProfile).ToString());
			telemetryEvent.AddParameter("GRBankedTotal", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBanked_TotalProfile).ToString());
			telemetryEvent.AddParameter("RSRCollectedTotal", MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_TotalProfile).ToString());
			telemetryEvent.AddParameter("NewGlobalMultiplier", PlayerState.Instance.GlobalMultiplier.ToString());
			telemetryEvent.AddParameter("GlobalMultiplierDelta", (PlayerState.Instance.GlobalMultiplier - MonoSingleton<ProgressLadderManager>.Instance.GetGlobalMultiplierForLevel(previousLevel)).ToString());
			telemetryEvent.AddParameter("GRBalance", PlayerState.Instance.Rings.ToString());
			telemetryEvent.AddParameter("RSRBalance", PlayerState.Instance.RedStarRings.ToString());
			string text = string.Empty;
			string text2 = string.Empty;
			for (int i = 0; i < rewardedIds.Length; i++)
			{
				if (shouldNotify[i])
				{
					text = text + rewardedIds[i] + "|";
					text2 = text2 + rewardedQuant[i] + "|";
				}
			}
			if (text.Length > 0)
			{
				text = text.Substring(0, text.Length - 1);
				text2 = text2.Substring(0, text2.Length - 1);
			}
			telemetryEvent.AddParameter("LevelUpRewardItem", text);
			telemetryEvent.AddParameter("LevelUpRewardQuantity", text2);
			AddCommonTelemetryData(telemetryEvent);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void A28_TargettedOfferAction(string actionType, string productId, bool isBlank)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("TargettedOfferAction");
			string text = ServerDispatch.SafeLocalPlayerID.ToString();
			telemetryEvent.AddParameter("PlayerID", text);
			telemetryEvent.AddParameter("PlayerLevel", PlayerState.Instance.GetXPLevel.ToString());
			telemetryEvent.AddParameter("CohortID", ServerDispatch.CohortID);
			telemetryEvent.AddParameter("RunID", "0");
			telemetryEvent.AddParameter("HighScore", PlayerState.Instance.BestScore.ToString());
			telemetryEvent.AddParameter("GRBalance", PlayerState.Instance.Rings.ToString());
			telemetryEvent.AddParameter("RSRBalance", PlayerState.Instance.RedStarRings.ToString());
			AddCommonTelemetryData(telemetryEvent);
			telemetryEvent.AddParameter("Outcome", actionType);
			string value = text + Utilities.ToUnixTime(DateTime.UtcNow);
			telemetryEvent.AddParameter("OfferID", value);
			telemetryEvent.AddParameter("OfferContext", MenuSystem.Instance.CurrentPage.name);
			telemetryEvent.AddParameter("IsBlankOffer", (!isBlank) ? "0" : "1");
			telemetryEvent.AddParameter("OfferType", productId);
			telemetryEvent.AddParameter("TransactionID", productId);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void TurboChargerClosed(int videosWatched)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("TurboChargerClosed");
			AddCommonTelemetryData(telemetryEvent);
			telemetryEvent.AddParameter("VideosWatched", videosWatched.ToString());
			telemetryEvent.AddParameter("FinalAdditon", MonoSingleton<TurboCharger>.Instance.GetCurrentTurboChargeAdditionalMultiplier().ToString());
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void MerchandiseButtonPressed()
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("MerchandiseButtonPressed");
			telemetryEvent.AddParameter("Location", GetSceneLocationForMetrics());
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void GridLaunchButtonTapped(string adName)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("gridbuttontapped");
			telemetryEvent.AddParameter("adname", adName);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void GridAdView(string adName)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("gridadview");
			telemetryEvent.AddParameter("adname", adName);
			SendTelemetryEventInternal(telemetryEvent);
		}

		public static void GridAdTapped(string adName)
		{
			TelemetryEvent telemetryEvent = new TelemetryEvent("gridadtapped");
			telemetryEvent.AddParameter("adname", adName);
			SendTelemetryEventInternal(telemetryEvent);
		}

		private static void SendTelemetryEventInternal(TelemetryEvent telemetryEvent)
		{
			if (MonoSingleton<GameFlow>.Instance.RunInProgress)
			{
				m_telemetryEvents.Add(telemetryEvent);
			}
			else
			{
				HLPlugin.Analytics.SendTelemetryEvent(telemetryEvent);
			}
		}

		private static void FlushCachedEvent()
		{
			for (int i = 0; i < m_telemetryEvents.Count; i++)
			{
				HLPlugin.Analytics.SendTelemetryEvent(m_telemetryEvents[i]);
			}
			m_telemetryEvents.Clear();
		}

		private void Event_MenuSystemOpened()
		{
			FlushCachedEvent();
		}

		public static void SetRunType(RunType type)
		{
			MonoSingleton<Telemetry>.Instance.m_currentRunType = type;
		}

		public static RunType GetRunType()
		{
			return MonoSingleton<Telemetry>.Instance.m_currentRunType;
		}

		public static void SetRunEvent(SonicDash.Events.Event runEvent)
		{
			MonoSingleton<Telemetry>.Instance.m_currentRunEvent = runEvent;
		}

		public static SonicDash.Events.Event GetRunEvent()
		{
			return MonoSingleton<Telemetry>.Instance.m_currentRunEvent;
		}

		public static void SetLastCollidedHazard(string hazardName)
		{
			MonoSingleton<Telemetry>.Instance.m_lastCollidedHazard = hazardName;
		}

		public static void UpdateTouchMetricsCurrentScreen()
		{
			string sceneLocationForMetrics = GetSceneLocationForMetrics();
			bool active = false;
			for (int i = 0; i < MonoSingleton<Telemetry>.Instance.m_acceptedUIScreensForTouchMetrics.Length; i++)
			{
				if (MonoSingleton<Telemetry>.Instance.m_acceptedUIScreensForTouchMetrics[i] == sceneLocationForMetrics)
				{
					active = true;
					break;
				}
			}
			HLPlugin.Analytics.SetTouchMetricsScreenAndActivity(active, sceneLocationForMetrics);
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("EnterTunnel", this);
			HLEventDispatch.RegisterInterest("InitialGameLoadComplete", this, HLEventDispatch.Priority.Lowest);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this, HLEventDispatch.Priority.Lowest);
			HLEventDispatch.RegisterInterest("MenuSystemOpened", this);
		}

		private void Event_StartRunning()
		{
			m_currentRunGuid = Guid.NewGuid();
			m_startOfRunXP = PlayerState.Instance.XP;
			m_startOfRunGoldRings = PlayerState.Instance.Rings;
			m_startOfRunRSR = PlayerState.Instance.RedStarRings;
			m_scorePreviousStage = 0f;
			SetStartingCharactersInMetricsOrder();
			SetStartingSpritesInMetricsOrder();
			if ((m_sprites[0] != null && m_sprites[0].Type == SpriteDefines.SpriteType.Durable) || (m_sprites[1] != null && m_sprites[1].Type == SpriteDefines.SpriteType.Durable) || (m_sprites[2] != null && m_sprites[2].Type == SpriteDefines.SpriteType.Durable))
			{
				A1_LogDurableSpriteFirstRunFTUEEvent();
			}
		}

		private void Event_EnterTunnel()
		{
			m_characterWhenEnteringTunnel = MonoSingleton<Team>.Instance.CurrentCharacterType;
		}

		private void Event_InitialGameLoadComplete()
		{
			A1_LogBootFTUEEvent();
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.NumSessions, 1L);
			A23_BootTime();
			A6_SessionInfo();
			m_ftueBootMetricLoaded = true;
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			AddInitialSessionCustomParams();
		}

		private void SetStartingCharactersInMetricsOrder()
		{
			m_chars[0] = MonoSingleton<Team>.Instance.GetCharacterType(1);
			m_chars[1] = MonoSingleton<Team>.Instance.GetCharacterType(0);
			if (m_chars[1] == CharacterDefines.Type.None)
			{
				m_chars[1] = MonoSingleton<Team>.Instance.GetCharacterType(2);
			}
			else
			{
				m_chars[2] = MonoSingleton<Team>.Instance.GetCharacterType(2);
			}
		}

		private void SetStartingSpritesInMetricsOrder()
		{
			m_sprites[0] = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(1);
			if (m_sprites[0] == null)
			{
				m_sprites[0] = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(0);
				if (m_sprites[0] == null)
				{
					m_sprites[0] = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(2);
				}
				else
				{
					m_sprites[1] = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(2);
				}
			}
			else
			{
				m_sprites[1] = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(0);
				if (m_sprites[1] == null)
				{
					m_sprites[1] = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(2);
				}
				else
				{
					m_sprites[2] = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(2);
				}
			}
			SetStartingSpritesLevelsAndTypesInMetricsOrder();
		}

		private void SetStartingSpritesLevelsAndTypesInMetricsOrder()
		{
			for (int i = 0; i < m_sprites.Length; i++)
			{
				m_spritesLevels[i] = string.Empty;
				m_spritesTypes[i] = string.Empty;
				if (m_sprites[i] != null)
				{
					m_spritesLevels[i] = (m_sprites[i].GetAbstractLevel() + 1).ToString();
					if (m_sprites[i].Type == SpriteDefines.SpriteType.Durable)
					{
						m_spritesTypes[i] = "Durable";
						continue;
					}
					if (m_sprites[i].Type == SpriteDefines.SpriteType.Consumable)
					{
						m_spritesTypes[i] = "Consumable";
						continue;
					}
					m_spritesLevels[i] = string.Empty;
					m_spritesTypes[i] = "Unknown";
				}
			}
		}

		private static string GetSceneLocationForMetrics()
		{
			if (DialogSystem.Instance.CurrentPage != null)
			{
				return DialogSystem.Instance.CurrentPage.name;
			}
			if (MenuSystem.Instance.CurrentPage != null)
			{
				return MenuSystem.Instance.CurrentPage.name;
			}
			return string.Empty;
		}

		private long[] GetCharacterStatsInMetricsOrder(PlayerStats.Stat stat)
		{
			long[] array = new long[3];
			for (int i = 0; i < array.Length; i++)
			{
				if (m_chars[i] != CharacterDefines.Type.None)
				{
					array[i] = MonoSingleton<PlayerStats>.Instance.GetStatForCharacter(stat, m_chars[i]);
				}
			}
			return array;
		}

		private void OnApplicationPause(bool paused)
		{
			if (paused)
			{
				if (!m_ftueBootMetricLoaded)
				{
					m_ftueBootMetricLoaded = true;
					A1_LogBootFTUEEvent();
				}
				if (RequestNotChangeSessionOnPause)
				{
					IsSameSession = true;
					RequestNotChangeSessionOnPause = false;
				}
				AddFinalSessionCustomParams();
				FlushCachedEvent();
			}
			else
			{
				StartCoroutine(ReturnedFromPause());
			}
		}

		private IEnumerator ReturnedFromPause()
		{
			if (!IsSameSession)
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.NumSessions, 1L);
			}
			yield return null;
			if (!IsSameSession)
			{
				AddInitialSessionCustomParams();
				A6_SessionInfo();
			}
			IsSameSession = false;
		}

		private void OnApplicationQuit()
		{
			AddFinalSessionCustomParams();
			FlushCachedEvent();
		}

		public void SetDeepLinkId(string id)
		{
			m_deepLinkId = id;
		}

		private void AddInitialSessionCustomParams()
		{
			string playerID = ServerDispatch.SafeLocalPlayerID.ToString();
			string id = SLPluginSocial.LocalUser(SLSocialNetworkType.Facebook).id;
			id = ((id != null) ? id : string.Empty);
			string id2 = SLPluginSocial.LocalUser(SLSocialNetworkType.GameCenter).id;
			id2 = ((id2 != null) ? id2 : string.Empty);
			int num = MonoSingleton<VipManager>.Instance.GetRemainingVIPTimeInSeconds();
			if (num < 0)
			{
				num = 0;
			}
			string vipTimeRemaining = num.ToString();
			string sessionIndex = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumSessions_TotalProfile).ToString();
			bool flag = false;
			flag = true;
			HLPlugin.Analytics.InitialSLSessionInfo(flag, playerID, id, id2, vipTimeRemaining, sessionIndex, m_deepLinkId);
		}

		private void AddFinalSessionCustomParams()
		{
			if (PlayerState.Instance == null)
			{
				return;
			}
			string playerID = ServerDispatch.SafeLocalPlayerID.ToString();
			SLSocialUser sLSocialUser = SLPluginSocial.LocalUser(SLSocialNetworkType.Facebook);
			if (sLSocialUser == null)
			{
				return;
			}
			string id = sLSocialUser.id;
			id = ((id != null) ? id : string.Empty);
			SLSocialUser sLSocialUser2 = SLPluginSocial.LocalUser(SLSocialNetworkType.GameCenter);
			if (sLSocialUser2 != null)
			{
				string id2 = sLSocialUser2.id;
				id2 = ((id2 != null) ? id2 : string.Empty);
				if (!(MonoSingleton<PlayerStats>.Instance == null))
				{
					string sessionLength = (MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeGameOpen_Session) / 1000).ToString();
					string playTime = (MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_Session) / 1000).ToString();
					string empty = string.Empty;
					empty = SupportedDevices.getCurrentDeviceType().ToString();
					string inboxVisits = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.InboxVisit_Session).ToString();
					string age = PlayerState.Instance.PlayersAge.ToString();
					string ageRangeLabel = MonoSingleton<AgeLimitManager>.Instance.AgeRangeLabel;
					HLPlugin.Analytics.FinalSLSessionInfo(playerID, id, id2, sessionLength, playTime, empty, inboxVisits, age, ageRangeLabel);
				}
			}
		}
	}
}
