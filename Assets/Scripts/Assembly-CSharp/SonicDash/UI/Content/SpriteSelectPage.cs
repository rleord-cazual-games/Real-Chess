using System;
using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.Analytics;
using SonicDash.Constants;
using SonicDash.FTUE;
using SonicDash.Inventory;
using SonicDash.Sprites;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class SpriteSelectPage : MenuPage
	{
		[Serializable]
		public class PipUIData
		{
			[SerializeField]
			public GameObject m_spriteLevelPips;

			[SerializeField]
			public GameObject m_spriteLevelPipLevelText;

			[SerializeField]
			public Text m_spriteLevelPipLevelValue;
		}

		private struct InventorySpriteTemp
		{
			public int m_index;

			public SpriteInstance m_sprite;
		}

		private class SpriteItemComparer : IComparer<InventorySpriteTemp>
		{
			public int Compare(InventorySpriteTemp a, InventorySpriteTemp b)
			{
				int num = b.m_sprite.Parent.SortWeighting.CompareTo(a.m_sprite.Parent.SortWeighting);
				if (num == 0 && a.m_sprite.Parent.Type == SpriteDefines.SpriteType.Durable && b.m_sprite.Parent.Type == SpriteDefines.SpriteType.Durable)
				{
					DurableSpriteInstance durableSpriteInstance = (DurableSpriteInstance)a.m_sprite;
					DurableSpriteInstance durableSpriteInstance2 = (DurableSpriteInstance)b.m_sprite;
					num = durableSpriteInstance2.GetLevel().CompareTo(durableSpriteInstance.GetLevel());
				}
				return num;
			}
		}

		public int m_numEmptySlots = 1;

		private int[] m_spriteSlots = new int[3];

		private int[] m_spriteSlotsAtStart = new int[3];

		private int m_selectedSlot;

		private int m_desiredSlot;

		private int m_selectedGridIndex = -1;

		private int[] m_inventoryIndices;

		private SpriteEvolveIngredient m_evolveFilter;

		private int m_evolveIngredient = -1;

		private int[] m_evolveIngredients;

		private bool m_evolvePanelActive;

		private string m_currentSpriteName = "Sprite Name";

		private string m_currentSpriteAbility = "Sprite Ability";

		private string m_nextSpriteAbility = "Sprite Ability";

		private string m_nextUgradeAbility = "Next Upgrade Ability";

		private string m_currentSpriteLevel = "LVL";

		private bool m_dirty;

		private int m_currentSpriteSalePrice = 1000;

		private DurableSpriteInstance m_currentUpgradingSprite;

		private int m_currentSpriteUpgradeIndex;

		private int m_spriteToSellIndex = -1;

		private bool m_setAddRow;

		private bool m_buildInventory;

		private SpriteInstance m_autoSelectSprite;

		[SerializeField]
		private UnityEvent m_onUpgradeConfirmed;

		[SerializeField]
		private UnityEvent m_onSpriteEvolved;

		[SerializeField]
		private UnityEvent m_onDurableSpriteSelected;

		[SerializeField]
		private UnityEvent m_onConsumableSpriteSelected;

		[SerializeField]
		private UnityEvent m_onNoSpriteSelected;

		[SerializeField]
		private UnityEvent m_onSpriteSold;

		[SerializeField]
		private UnityEvent m_onSpriteEquipped;

		[SerializeField]
		private UnityEvent m_onSpriteUnequipped;

		[SerializeField]
		private Button m_upgradeLevelButton;

		[SerializeField]
		private Button m_evolveLevelButton;

		[SerializeField]
		private PipUIData[] m_spriteLevelPipData;

		[SerializeField]
		private GameObject m_spriteButtonPrefab;

		[SerializeField]
		private GridLayoutGroup m_spriteGrid;

		[SerializeField]
		private ScrollRect m_spriteGridScrollRect;

		[SerializeField]
		private SpriteImageSelector m_infoPanelImage;

		[SerializeField]
		private SpriteImageSelector m_buttonPanelImage;

		[SerializeField]
		private SpriteEvolveRequirements m_infoEvolveRequirements;

		[SerializeField]
		private SpriteEvolveRequirements m_evolveEvolveRequirements;

		[SerializeField]
		private PropertyReference m_evolveHint;

		[SerializeField]
		private PropertyReference m_evolveButtonInterable;

		[SerializeField]
		private PropertyReference m_evolveRedRingCost;

		[SerializeField]
		private int m_gridRowSize = 4;

		[SerializeField]
		private GameObject m_addRowButton;

		[SerializeField]
		private LanguageStringIdentifier m_nextUpgradeString;

		[SerializeField]
		private Text m_nextUpgradeObject;

		[SerializeField]
		private SpriteSlotImageSelector[] m_spriteSlotImageSelectors = new SpriteSlotImageSelector[3];

		[SerializeField]
		private SpriteSlotController[] m_spriteSlotControllers = new SpriteSlotController[3];

		public static SpriteSelectPage Instance { get; private set; }

		public int SelectedSlot
		{
			get
			{
				return m_selectedSlot;
			}
			private set
			{
				m_selectedSlot = value;
			}
		}

		public string CurrentSpriteName
		{
			get
			{
				return m_currentSpriteName;
			}
			private set
			{
				m_currentSpriteName = value;
			}
		}

		public string CurrentSpriteAbility
		{
			get
			{
				return m_currentSpriteAbility;
			}
			private set
			{
				m_currentSpriteAbility = value;
			}
		}

		public string NextSpriteAbility
		{
			get
			{
				return m_nextSpriteAbility;
			}
			private set
			{
				m_nextSpriteAbility = value;
			}
		}

		public string NextUpgradeAbility
		{
			get
			{
				return m_nextUgradeAbility;
			}
			private set
			{
				m_nextUgradeAbility = value;
			}
		}

		public string CurrentSpriteLevel
		{
			get
			{
				return m_currentSpriteLevel;
			}
			private set
			{
				m_currentSpriteLevel = value;
			}
		}

		public int CurrentSpriteSalePrice
		{
			get
			{
				return m_currentSpriteSalePrice;
			}
			private set
			{
				m_currentSpriteSalePrice = value;
			}
		}

		public int CurrentSpriteUpgradeIndex
		{
			get
			{
				return m_currentSpriteUpgradeIndex;
			}
			private set
			{
				m_currentSpriteUpgradeIndex = value;
			}
		}

		public DurableSpriteInstance CurrentUpgradingSprite
		{
			get
			{
				return m_currentUpgradingSprite;
			}
		}

		public SpriteInstance GetEvolveIngredient(int index)
		{
			if (m_evolveIngredients != null && index >= 0 && index < m_evolveIngredients.Length && m_evolveIngredients[index] >= 0 && m_evolveIngredients[index] < m_inventoryIndices.Length)
			{
				int num = m_inventoryIndices[m_evolveIngredients[index]];
				if (num >= 0 && num < MonoSingleton<SpriteInventory>.Instance.GetNumSprites())
				{
					return MonoSingleton<SpriteInventory>.Instance.GetSprite(num);
				}
			}
			return null;
		}

		public void SlotChanged(int slot)
		{
			if (slot != m_selectedSlot)
			{
				DeSelectSlot(m_selectedSlot);
				m_selectedSlot = slot;
				m_desiredSlot = m_selectedSlot;
				SelectSprite(m_spriteSlots[slot], slot);
			}
			else if (m_spriteSlots[slot] != -1)
			{
				DoUnequip(slot);
			}
			SetParticleSystemColours();
		}

		private void DeSelectSlot(int slotIndex)
		{
			bool flag = true;
			int num = m_spriteSlots[slotIndex];
			if (num >= 0 && num < m_inventoryIndices.Length)
			{
				int num2 = m_inventoryIndices[num];
				if (num2 >= 0 && num2 < MonoSingleton<SpriteInventory>.Instance.GetNumSprites())
				{
					flag = false;
					SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(num2);
					if (sprite.Parent.Type == SpriteDefines.SpriteType.Durable)
					{
						m_spriteSlotControllers[slotIndex].TriggerEvent(SpriteSlotController.Event.OnDeselectedDurableSprite);
					}
					else if (sprite.Parent.Type == SpriteDefines.SpriteType.Consumable)
					{
						m_spriteSlotControllers[slotIndex].TriggerEvent(SpriteSlotController.Event.OnDeselectedConsumableSprite);
					}
				}
			}
			if (flag)
			{
				m_spriteSlotControllers[slotIndex].TriggerEvent(SpriteSlotController.Event.OnDeselectedNoSprite);
			}
		}

		private bool IsEquipped(int inventoryIndex, ref int slotIndex)
		{
			for (int i = 0; i < 3; i++)
			{
				if (m_spriteSlots[i] == inventoryIndex)
				{
					slotIndex = i;
					return true;
				}
			}
			return false;
		}

		public void OnEquipButton()
		{
			if (m_selectedGridIndex != -1)
			{
				int slotIndex = -1;
				if (PlayerState.Instance.SpriteInventoryState.Count > m_selectedGridIndex && !IsEquipped(m_selectedGridIndex, ref slotIndex))
				{
					DoEquip(m_selectedGridIndex, m_selectedSlot);
				}
			}
		}

		private void DoEquip(int spriteGridIndex, int slotIndex)
		{
			bool flag = MonoSingleton<FTUEManager>.Instance.IsPhaseActive(FTUEManager.Phase.FTUE_Sprite_Equip_First_sprite);
			if (m_spriteSlots[slotIndex] != -1)
			{
				GridItemSetEquip(m_spriteSlots[slotIndex], false);
			}
			m_spriteSlots[slotIndex] = spriteGridIndex;
			GridItemSetEquip(spriteGridIndex, true);
			SelectSprite(spriteGridIndex, slotIndex);
			OnTeamChanged();
			m_dirty = true;
			if (flag)
			{
				using (PlayerStateWriter writer = new PlayerStateWriter("FTUE force sprite roster save"))
				{
					SaveTeam(writer);
				}
			}
		}

		private void DoUnequip(int slotIndex)
		{
			GridItemSetEquip(m_spriteSlots[slotIndex], false);
			m_spriteSlots[slotIndex] = -1;
			m_spriteSlotControllers[slotIndex].TriggerEvent((slotIndex != m_selectedSlot) ? SpriteSlotController.Event.OnDeselectedNoSprite : SpriteSlotController.Event.OnSelectedNoSprite);
			m_selectedGridIndex = -1;
			OnTeamChanged();
			m_dirty = true;
		}

		public bool OnInteractionButton(int gridIndex)
		{
			SpriteGridItem.Type type = SpriteGridItem.Type.None;
			GridItemGetType(gridIndex, ref type, true);
			if (GridItemLocked(gridIndex) || type <= SpriteGridItem.Type.Empty)
			{
				return false;
			}
			if (m_evolvePanelActive)
			{
				if (m_evolveFilter != null && m_evolveIngredients != null && m_evolveIngredient >= 0 && m_evolveIngredient < m_evolveIngredients.Length)
				{
					m_evolveIngredients[m_evolveIngredient] = gridIndex;
					FilterInventory();
					RefreshEvolveRecipes(false);
					RefreshEvolveButton();
				}
			}
			else if (gridIndex != m_selectedGridIndex && gridIndex >= 0 && gridIndex < m_inventoryIndices.Length)
			{
				SelectSprite(gridIndex, m_selectedSlot);
			}
			return true;
		}

		public void OnSellSpriteButton()
		{
			DialogSpriteInventory.DisplayProperties displayProperties = new DialogSpriteInventory.DisplayProperties();
			displayProperties.m_confirmationCallback = OnSellSpriteConfirmed;
			displayProperties.m_displayMode = DialogSpriteInventory.Mode.SpriteConfirmation;
			m_spriteToSellIndex = m_selectedGridIndex;
			SpriteInstance spriteInstance = null;
			if (m_spriteToSellIndex >= 0 && m_spriteToSellIndex < m_inventoryIndices.Length)
			{
				spriteInstance = MonoSingleton<SpriteInventory>.Instance.GetSprite(m_inventoryIndices[m_spriteToSellIndex]);
			}
			if (spriteInstance != null)
			{
				displayProperties.m_price = spriteInstance.RingBreakdownValue;
				displayProperties.m_image = spriteInstance.DisplayImage;
				if (spriteInstance.Parent.Type == SpriteDefines.SpriteType.Durable)
				{
					DurableSpriteInstance durableSpriteInstance = (DurableSpriteInstance)spriteInstance;
					displayProperties.m_level = (int)(durableSpriteInstance.GetLevel() + 1);
				}
				displayProperties.m_name = CurrentSpriteName;
				displayProperties.m_ability = CurrentSpriteAbility;
				displayProperties.m_salePrice = CurrentSpriteSalePrice;
				DialogSpriteInventoryHelper.OpenDialogSpriteInventory(displayProperties);
			}
		}

		public void OnSellSpriteConfirmed()
		{
			SpriteInstance spriteInstance = null;
			if (m_spriteToSellIndex >= 0 && m_spriteToSellIndex < m_inventoryIndices.Length)
			{
				spriteInstance = MonoSingleton<SpriteInventory>.Instance.GetSprite(m_inventoryIndices[m_spriteToSellIndex]);
			}
			if (spriteInstance != null)
			{
				m_onSpriteSold.Invoke();
				using (PlayerStateWriter writer = new PlayerStateWriter("OnSellSpriteConfirmed"))
				{
					Vendor.RewardContext rewardContext = new Vendor.RewardContext("GoldRing");
					rewardContext.Quantity = spriteInstance.RingBreakdownValue;
					MonoSingleton<Vendor>.Instance.RewardContent(rewardContext, writer, null, "SellSprite");
					Telemetry.A10_SpriteUsed(spriteInstance, Telemetry.A10_SpriteUsedType.Currency, rewardContext);
					RemoveSprite(m_spriteToSellIndex, writer);
				}
				DialogSystem.Instance.CloseCurrentPage();
				m_spriteToSellIndex = -1;
			}
		}

		public void OnAddSlotButton()
		{
			DialogSpriteInventory.DisplayProperties displayProperties = new DialogSpriteInventory.DisplayProperties();
			displayProperties.m_confirmationCallback = OnAddSlotConfirmed;
			displayProperties.m_displayMode = DialogSpriteInventory.Mode.SlotConfirmation;
			DialogSpriteInventoryHelper.OpenDialogSpriteInventory(displayProperties);
		}

		public void OnAddSlotConfirmed()
		{
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext("SpriteRosterSlot");
			purchaseContext.PromptWhenShortOfFunds = true;
			purchaseContext.PurchaseIndex = 0;
			purchaseContext.Quantity = 1;
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, OnAddSlotPaymentConfirmed);
			DialogSystem.Instance.CloseCurrentPage();
		}

		public bool OnAddSlotPaymentConfirmed(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			return true;
		}

		public void OnAddRowButton()
		{
			DialogSpriteInventory.DisplayProperties displayProperties = new DialogSpriteInventory.DisplayProperties();
			displayProperties.m_confirmationCallback = OnAddRowConfirmed;
			displayProperties.m_displayMode = DialogSpriteInventory.Mode.RowConfirmation;
			displayProperties.m_row = MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots / m_gridRowSize;
			DialogSpriteInventoryHelper.OpenDialogSpriteInventory(displayProperties);
		}

		public void OnAddRowConfirmed()
		{
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext("SpriteInventoryRow");
			purchaseContext.PromptWhenShortOfFunds = true;
			purchaseContext.PurchaseIndex = MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots / m_gridRowSize;
			purchaseContext.Quantity = 1;
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, OnAddRowPaymentConfirmed);
			DialogSystem.Instance.CloseCurrentPage();
		}

		public bool OnAddRowPaymentConfirmed(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success)
			{
				MonoSingleton<SpriteInventory>.Instance.UnlockSlots(m_gridRowSize, writer);
				RebuildInventory();
			}
			return true;
		}

		public void OnEvolveIngredientClicked(int ingredientIndex)
		{
			if (m_selectedGridIndex < 0 || m_selectedGridIndex >= MonoSingleton<SpriteInventory>.Instance.GetNumSprites())
			{
				return;
			}
			DurableSpriteInstance spriteAsDurable = MonoSingleton<SpriteInventory>.Instance.GetSpriteAsDurable(m_inventoryIndices[m_selectedGridIndex]);
			if (spriteAsDurable == null)
			{
				return;
			}
			List<SpriteEvolveIngredient> evolveRecipe = spriteAsDurable.GetEvolveRecipe();
			if (evolveRecipe != null)
			{
				m_evolveIngredient = ingredientIndex;
				if (ingredientIndex >= 0)
				{
					m_evolveFilter = evolveRecipe[ingredientIndex];
					ToggleDuplicateBehaviourSprites(false);
				}
				else
				{
					m_evolveFilter = null;
					m_evolveIngredients = null;
					m_evolvePanelActive = false;
					m_spriteSlotControllers[m_selectedSlot].TriggerEvent(SpriteSlotController.Event.OnEvolveEnded);
					ToggleDuplicateBehaviourSprites(true);
				}
				FilterInventory();
			}
		}

		private int GetGridIndex(int spriteIndex)
		{
			return Array.IndexOf(m_inventoryIndices, spriteIndex);
		}

		public void SetDesiredSlot(int index)
		{
			m_desiredSlot = index;
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			BuildInventory();
			for (int i = 0; i < m_spriteSlots.Length; i++)
			{
				m_spriteSlots[i] = GetGridIndex(PlayerState.Instance.GetSpriteInventoryIndexInSlot(i));
				if (m_spriteSlots[i] != -1)
				{
					GridItemSetEquip(m_spriteSlots[i], true);
				}
			}
			if (m_desiredSlot != m_selectedSlot)
			{
				if (SpriteSlotImageSelector.IsThisSlotUnlocked(m_desiredSlot))
				{
					DeSelectSlot(m_selectedSlot);
					m_selectedSlot = m_desiredSlot;
				}
				else
				{
					m_spriteSlotImageSelectors[m_desiredSlot].BuySlot();
					m_desiredSlot = m_selectedSlot;
				}
			}
			SelectSprite(m_spriteSlots[m_selectedSlot], m_selectedSlot);
			RefreshEvolveRecipes(true);
			m_evolvePanelActive = false;
		}

		public override void Hide()
		{
			base.Hide();
			if (m_dirty)
			{
				using (PlayerStateWriter writer = new PlayerStateWriter("SpriteSelectPage.Hide"))
				{
					SaveTeam(writer);
				}
			}
			ClearInventory();
		}

		public void OnEvolveClicked()
		{
			m_evolveFilter = new SpriteEvolveIngredient(SpriteDefines.SpriteType.None, -1);
			FilterInventory();
			RefreshEvolveRecipes(true);
			RefreshEvolveButton();
			if (m_evolveRedRingCost != null)
			{
				m_evolveRedRingCost.Set(0.ToString());
			}
			m_evolvePanelActive = true;
			m_spriteSlotControllers[m_selectedSlot].TriggerEvent(SpriteSlotController.Event.OnEvolveStarted);
		}

		public void OnConfirmEvolveClicked()
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("EvolveWithSpritesConfirmed"))
			{
				m_currentUpgradingSprite = MonoSingleton<SpriteInventory>.Instance.GetSpriteAsDurable(m_inventoryIndices[m_selectedGridIndex]);
				Vendor.RewardContext context = new Vendor.RewardContext("SpriteUpgrade");
				MonoSingleton<Vendor>.Instance.RewardContent(context, writer, EvolvePaymentConfirmed, "SpriteEvolved");
			}
		}

		public void OnConfirmPayForEvolveClicked()
		{
			DurableSpriteInstance spriteAsDurable = MonoSingleton<SpriteInventory>.Instance.GetSpriteAsDurable(m_inventoryIndices[m_selectedGridIndex]);
			if (spriteAsDurable != null)
			{
				spriteAsDurable.EvolvePayInRings(EvolvePaymentConfirmed);
			}
		}

		public bool EvolvePaymentConfirmed(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			ToggleDuplicateBehaviourSprites(true);
			if (!success)
			{
				return true;
			}
			DurableSpriteInstance spriteAsDurable = MonoSingleton<SpriteInventory>.Instance.GetSpriteAsDurable(m_inventoryIndices[m_selectedGridIndex]);
			if (spriteAsDurable == null)
			{
				return true;
			}
			spriteAsDurable.CompleteUpgrade(success, writer, context);
			SpriteInstance[] array = null;
			if (m_evolveIngredients != null)
			{
				array = new SpriteInstance[m_evolveIngredients.Length];
				for (int i = 0; i < m_evolveIngredients.Length; i++)
				{
					if (m_evolveIngredients[i] >= 0)
					{
						int num = m_evolveIngredients[i];
						if (num >= 0 && num < m_inventoryIndices.Length)
						{
							int index = m_inventoryIndices[num];
							Telemetry.A10_SpriteUsed(array[i] = MonoSingleton<SpriteInventory>.Instance.GetSprite(index), Telemetry.A10_SpriteUsedType.Evolve, context);
							MonoSingleton<SpriteInventory>.Instance.Remove(index, writer);
							OnSpriteRemoved(num);
						}
					}
				}
			}
			Telemetry.A9_SpriteUpgrade(spriteAsDurable, context, array);
			m_onSpriteEvolved.Invoke();
			m_spriteSlotControllers[m_selectedSlot].TriggerEvent(SpriteSlotController.Event.OnEvolveEnded);
			SpriteEvolveDialog.DialogProperties dialogProperties = new SpriteEvolveDialog.DialogProperties();
			dialogProperties.m_level = (int)(spriteAsDurable.GetLevel() + 1);
			dialogProperties.m_name = CurrentSpriteName;
			dialogProperties.m_ability = NextSpriteAbility;
			dialogProperties.m_image = spriteAsDurable.DisplayImage;
			dialogProperties.m_xpReward = spriteAsDurable.GetAwardedXPForCurrentLevel();
			DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.sprite_evolve_results, dialogProperties);
			m_evolveFilter = null;
			OnTeamChanged();
			SaveTeam(writer);
			RebuildInventory();
			m_evolvePanelActive = false;
			return true;
		}

		public void OnUpgradeClicked()
		{
			DurableSpriteInstance spriteAsDurable = MonoSingleton<SpriteInventory>.Instance.GetSpriteAsDurable(m_inventoryIndices[m_selectedGridIndex]);
			if (spriteAsDurable != null)
			{
				m_currentUpgradingSprite = spriteAsDurable;
				m_currentUpgradingSprite.Upgrade(UpgradeConfirmed);
			}
		}

		public bool UpgradeConfirmed(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (!success)
			{
				return true;
			}
			m_currentUpgradingSprite.CompleteUpgrade(success, writer, context);
			Telemetry.A9_SpriteUpgrade(m_currentUpgradingSprite, context);
			OnTeamChanged();
			int level = (int)m_currentUpgradingSprite.GetLevel();
			GridItemSetLevel(m_selectedGridIndex, level + 1);
			m_onUpgradeConfirmed.Invoke();
			return true;
		}

		public void DialogGeneralInformationConfirm()
		{
			m_spriteSlotsAtStart.CopyTo(m_spriteSlots, 0);
			OnTeamChanged();
			m_dirty = false;
			OpenPreviousMenuPage openPreviousMenuPage = UnityEngine.Object.FindObjectOfType<OpenPreviousMenuPage>();
			if (openPreviousMenuPage != null)
			{
				openPreviousMenuPage.OpenPage();
			}
		}

		public void SaveTeam(PlayerStateWriter writer)
		{
			m_spriteSlots.CopyTo(m_spriteSlotsAtStart, 0);
			m_dirty = false;
			int[] array = new int[m_spriteSlots.Length];
			for (int i = 0; i < m_spriteSlots.Length; i++)
			{
				if (m_spriteSlots[i] >= 0 && m_spriteSlots[i] < m_inventoryIndices.Length)
				{
					array[i] = m_inventoryIndices[m_spriteSlots[i]];
				}
				else
				{
					array[i] = -1;
				}
			}
			MonoSingleton<SpriteInventory>.Instance.SetSpriteSlots(array, writer);
		}

		public void AutoSelectSprite(SpriteInstance instance)
		{
			m_autoSelectSprite = instance;
		}

		protected override void Awake()
		{
			base.Awake();
			ClearInventory();
			Instance = this;
			m_selectedSlot = 1;
			m_desiredSlot = 1;
			for (int i = 0; i < m_spriteSlots.Length; i++)
			{
				m_spriteSlots[i] = -1;
			}
			m_spriteSlots.CopyTo(m_spriteSlotsAtStart, 0);
			m_addRowButton.SetActive(false);
		}

		private void OnTeamChanged()
		{
			if (m_spriteSlots[m_selectedSlot] != -1)
			{
				SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(m_inventoryIndices[m_spriteSlots[m_selectedSlot]]);
				m_spriteSlotImageSelectors[m_selectedSlot].SetSprite(sprite);
			}
			else
			{
				m_spriteSlotImageSelectors[m_selectedSlot].Reset();
			}
			SpriteInstance spriteInstance = null;
			if (m_selectedGridIndex >= 0 && m_selectedGridIndex < m_inventoryIndices.Length)
			{
				spriteInstance = MonoSingleton<SpriteInventory>.Instance.GetSprite(m_inventoryIndices[m_selectedGridIndex]);
			}
			if (spriteInstance != null)
			{
				SpriteUIData componentInChildren = spriteInstance.Parent.GetComponentInChildren<SpriteUIData>();
				string arg = string.Empty;
				string arg2 = string.Empty;
				if ((bool)componentInChildren)
				{
					if (spriteInstance.Parent.Type == SpriteDefines.SpriteType.Durable)
					{
						DurableSpriteInstance durableSpriteInstance = (DurableSpriteInstance)spriteInstance;
						arg = componentInChildren.GetDurableEffectString(durableSpriteInstance.GetLevel());
						arg2 = componentInChildren.GetDurableEffectString(durableSpriteInstance.GetNextLevel());
					}
					else
					{
						arg = componentInChildren.GetConsumableEffectString();
					}
				}
				CurrentSpriteAbility = string.Format(HLLanguage.Strings.GetString(spriteInstance.Parent.AbilityStringIdentifier), arg);
				NextSpriteAbility = string.Format(HLLanguage.Strings.GetString(spriteInstance.Parent.AbilityStringIdentifier), arg2);
				NextUpgradeAbility = string.Format(HLLanguage.Strings.GetString(m_nextUpgradeString), arg2);
				CurrentSpriteName = HLLanguage.Strings.GetString(spriteInstance.Parent.NameStringIdentifier);
				CurrentSpriteSalePrice = spriteInstance.RingBreakdownValue;
			}
			if (spriteInstance != null && spriteInstance.Parent.Type == SpriteDefines.SpriteType.Durable)
			{
				DurableSpriteInstance durableSpriteInstance2 = (DurableSpriteInstance)spriteInstance;
				CurrentSpriteLevel = ((int)(durableSpriteInstance2.GetLevel() + 1)/*cast due to .constrained prefix*/).ToString();
				CurrentSpriteUpgradeIndex = (int)durableSpriteInstance2.GetLevel();
				m_nextUpgradeObject.gameObject.SetActive(durableSpriteInstance2.GetLevel() < DurableSprite.Level.Level15);
			}
			else
			{
				CurrentSpriteLevel = string.Empty;
				CurrentSpriteUpgradeIndex = 0;
			}
			ProductPriceHelper componentInChildren2 = m_upgradeLevelButton.GetComponentInChildren<ProductPriceHelper>();
			if ((bool)componentInChildren2)
			{
				componentInChildren2.RefreshFields();
			}
			UpdateSpriteLevel();
			RefreshEvolveRecipes(true);
			RefreshSpriteImages();
			ToggleDuplicateBehaviourSprites(true);
			SetParticleSystemColours();
		}

		private void SetParticleSystemColours()
		{
			SpriteInstance spriteInstance = null;
			if (m_spriteSlots[m_selectedSlot] != -1)
			{
				spriteInstance = MonoSingleton<SpriteInventory>.Instance.GetSprite(m_inventoryIndices[m_spriteSlots[m_selectedSlot]]);
			}
			SpriteColourModifier[] componentsInChildren = GetComponentsInChildren<SpriteColourModifier>(true);
			SpriteColourModifier[] array = componentsInChildren;
			foreach (SpriteColourModifier spriteColourModifier in array)
			{
				if (spriteInstance != null)
				{
					spriteColourModifier.SetColours(spriteInstance.Parent.PrimaryColour, spriteInstance.Parent.SecondaryColour);
				}
				else
				{
					spriteColourModifier.ResetColours();
				}
			}
		}

		private void ToggleDuplicateBehaviourSprites(bool disable)
		{
			int num = Math.Min(m_inventoryIndices.Length, MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots);
			for (int i = 0; i < num; i++)
			{
				int index = m_inventoryIndices[i];
				bool flag = true;
				if (disable)
				{
					SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(index);
					if (sprite == null)
					{
						continue;
					}
					for (int j = 0; j < m_spriteSlots.Length; j++)
					{
						if (j != m_selectedSlot && m_spriteSlots[j] != -1 && m_spriteSlots[j] != i)
						{
							SpriteInstance sprite2 = MonoSingleton<SpriteInventory>.Instance.GetSprite(m_inventoryIndices[m_spriteSlots[j]]);
							if (sprite2 != null && sprite2.Behaviour.GetType() == sprite.Behaviour.GetType())
							{
								flag = false;
								break;
							}
						}
					}
				}
				if (flag)
				{
					GridItemSetLocked(i, false);
					GridItemTriggerEvent(i, SpriteGridItemEvents.Event.OnEnabled);
				}
				else
				{
					GridItemSetLocked(i, true);
					GridItemTriggerEvent(i, SpriteGridItemEvents.Event.OnDisabledDuplicateBehaviour);
				}
			}
		}

		private void UpdateSpriteLevel()
		{
			if (m_selectedGridIndex < 0 || m_selectedGridIndex >= MonoSingleton<SpriteInventory>.Instance.GetNumSprites())
			{
				return;
			}
			DurableSpriteInstance spriteAsDurable = MonoSingleton<SpriteInventory>.Instance.GetSpriteAsDurable(m_inventoryIndices[m_selectedGridIndex]);
			if (spriteAsDurable != null)
			{
				int num = spriteAsDurable.PositionInPhase();
				for (int i = 0; i < m_spriteLevelPipData.Length; i++)
				{
					m_spriteLevelPipData[i].m_spriteLevelPips.SetActive(i <= num);
					if (i == num)
					{
						m_spriteLevelPipData[i].m_spriteLevelPipLevelText.SetActive(true);
						m_spriteLevelPipData[i].m_spriteLevelPipLevelValue.text = ((int)(spriteAsDurable.GetLevel() + 1)/*cast due to .constrained prefix*/).ToString();
					}
					else
					{
						m_spriteLevelPipData[i].m_spriteLevelPipLevelText.SetActive(false);
						m_spriteLevelPipData[i].m_spriteLevelPipLevelValue.text = string.Empty;
					}
				}
				bool flag = spriteAsDurable.IsInEvolveLevel();
				m_upgradeLevelButton.gameObject.SetActive(!flag);
				m_evolveLevelButton.gameObject.SetActive(flag);
				if (spriteAsDurable.IsAtMaxLevel())
				{
					m_upgradeLevelButton.gameObject.SetActive(false);
					m_evolveLevelButton.gameObject.SetActive(false);
				}
			}
			else
			{
				m_upgradeLevelButton.gameObject.SetActive(false);
				m_evolveLevelButton.gameObject.SetActive(false);
			}
		}

		private bool IsGridItemInRoster(int buttonIndex)
		{
			if ((bool)m_spriteGrid)
			{
				SpriteGridItem[] componentsInChildren = m_spriteGrid.GetComponentsInChildren<SpriteGridItem>(true);
				if (buttonIndex < componentsInChildren.Length)
				{
					return componentsInChildren[buttonIndex].IsInRoster;
				}
			}
			return false;
		}

		private bool GridItemSetInRoster(int buttonIndex, bool inRoster)
		{
			if ((bool)m_spriteGrid)
			{
				SpriteGridItem[] componentsInChildren = m_spriteGrid.GetComponentsInChildren<SpriteGridItem>(true);
				if (buttonIndex < componentsInChildren.Length)
				{
					componentsInChildren[buttonIndex].IsInRoster = inRoster;
					return true;
				}
			}
			return false;
		}

		private void GridItemSetEquip(int buttonIndex, bool equip)
		{
			GridItemTriggerEvent(buttonIndex, (!equip) ? SpriteGridItemEvents.Event.OnRemoved : SpriteGridItemEvents.Event.OnEquipped);
			GridItemSetInRoster(buttonIndex, equip);
			if (equip)
			{
				m_onSpriteEquipped.Invoke();
			}
			else
			{
				m_onSpriteUnequipped.Invoke();
			}
		}

		private void GridItemTriggerEvent(int itemIndex, SpriteGridItemEvents.Event triggerEvent)
		{
			if ((bool)m_spriteGrid)
			{
				SpriteGridItemEvents[] componentsInChildren = m_spriteGrid.GetComponentsInChildren<SpriteGridItemEvents>(true);
				if (itemIndex < componentsInChildren.Length)
				{
					componentsInChildren[itemIndex].TriggerEvent(triggerEvent);
				}
			}
		}

		private bool GridItemGetType(int buttonIndex, ref SpriteGridItem.Type type, bool includeInactive = false)
		{
			if ((bool)m_spriteGrid)
			{
				SpriteGridItem[] componentsInChildren = m_spriteGrid.GetComponentsInChildren<SpriteGridItem>(includeInactive);
				if (buttonIndex < componentsInChildren.Length)
				{
					type = componentsInChildren[buttonIndex].ItemType;
					return true;
				}
			}
			return false;
		}

		private bool GridItemLocked(int buttonIndex)
		{
			if ((bool)m_spriteGrid)
			{
				SpriteGridItem[] componentsInChildren = m_spriteGrid.GetComponentsInChildren<SpriteGridItem>(true);
				if (buttonIndex < componentsInChildren.Length)
				{
					return componentsInChildren[buttonIndex].Locked;
				}
			}
			return false;
		}

		private void GridItemSetLocked(int buttonIndex, bool locked)
		{
			if ((bool)m_spriteGrid)
			{
				SpriteGridItem[] componentsInChildren = m_spriteGrid.GetComponentsInChildren<SpriteGridItem>(true);
				if (buttonIndex < componentsInChildren.Length)
				{
					componentsInChildren[buttonIndex].Locked = locked;
				}
			}
		}

		private void GridItemSetLevel(int buttonIndex, int level)
		{
			if ((bool)m_spriteGrid)
			{
				SpriteGridItem[] componentsInChildren = m_spriteGrid.GetComponentsInChildren<SpriteGridItem>(true);
				if (buttonIndex < componentsInChildren.Length)
				{
					componentsInChildren[buttonIndex].ItemLevel = level;
				}
			}
		}

		private void SetAddRowButton()
		{
			if (!m_addRowButton)
			{
				return;
			}
			SpriteGridItem[] componentsInChildren = m_spriteGrid.GetComponentsInChildren<SpriteGridItem>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if ((bool)componentsInChildren[i].AddRowButtonChild)
				{
					UnityEngine.Object.Destroy(componentsInChildren[i].AddRowButtonChild);
					componentsInChildren[i].AddRowButtonChild = null;
				}
			}
			int num = MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots + (m_gridRowSize - 1);
			if (num < componentsInChildren.Length)
			{
				SpriteGridItem spriteGridItem = componentsInChildren[num];
				GameObject gameObject = UnityEngine.Object.Instantiate(m_addRowButton);
				gameObject.transform.SetParent(spriteGridItem.transform, true);
				Vector3 localPosition = gameObject.transform.localPosition;
				GridLayoutGroup component = m_spriteGrid.GetComponent<GridLayoutGroup>();
				if ((bool)component)
				{
					localPosition.y = (0f - component.cellSize.y) / 2f;
					gameObject.transform.localPosition = localPosition;
					gameObject.transform.localScale = Vector3.one;
				}
				gameObject.SetActive(true);
				spriteGridItem.AddRowButtonChild = gameObject;
			}
		}

		private void StoreGridIndices(out int selectedSpriteIndex, out int[] slotSpriteIndices)
		{
			if (m_selectedGridIndex >= 0 && m_selectedGridIndex < m_inventoryIndices.Length)
			{
				selectedSpriteIndex = m_inventoryIndices[m_selectedGridIndex];
			}
			else
			{
				selectedSpriteIndex = -1;
			}
			slotSpriteIndices = new int[m_spriteSlots.Length];
			for (int i = 0; i < m_spriteSlots.Length; i++)
			{
				if (m_spriteSlots[i] >= 0 && m_spriteSlots[i] < m_inventoryIndices.Length)
				{
					slotSpriteIndices[i] = m_inventoryIndices[m_spriteSlots[i]];
				}
				else
				{
					slotSpriteIndices[i] = -1;
				}
			}
		}

		private void RestoreGridIndices(int selectedSpriteIndex, int[] slotSpriteIndices)
		{
			if (selectedSpriteIndex >= 0)
			{
				m_selectedGridIndex = GetGridIndex(selectedSpriteIndex);
			}
			else
			{
				m_selectedGridIndex = -1;
			}
			for (int i = 0; i < m_spriteSlots.Length; i++)
			{
				if (slotSpriteIndices[i] >= 0)
				{
					m_spriteSlots[i] = GetGridIndex(slotSpriteIndices[i]);
				}
				else
				{
					m_spriteSlots[i] = -1;
				}
			}
		}

		private void BuildInventory()
		{
			int i = 0;
			InventorySpriteTemp[] array = new InventorySpriteTemp[MonoSingleton<SpriteInventory>.Instance.GetNumSprites()];
			for (int j = 0; j < MonoSingleton<SpriteInventory>.Instance.GetNumSprites(); j++)
			{
				array[j].m_index = j;
				array[j].m_sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(j);
			}
			int selectedSpriteIndex;
			int[] slotSpriteIndices;
			StoreGridIndices(out selectedSpriteIndex, out slotSpriteIndices);
			int length = Math.Min(array.Length, MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots);
			Array.Sort(array, 0, length, new SpriteItemComparer());
			m_inventoryIndices = new int[array.Length];
			for (int k = 0; k < array.Length; k++)
			{
				m_inventoryIndices[k] = array[k].m_index;
				SpriteInstance sprite = array[k].m_sprite;
				int level = 0;
				SpriteGridItem.Type gridItemType = SpriteGridItem.Type.Consumable;
				if (sprite.Parent.Type == SpriteDefines.SpriteType.Durable)
				{
					gridItemType = SpriteGridItem.Type.Durable;
					level = (int)(((DurableSpriteInstance)sprite).GetLevel() + 1);
				}
				GameObject button;
				if (CreateGridItem(gridItemType, out button, level))
				{
					SpriteImageSelector componentInChildren = button.GetComponentInChildren<SpriteImageSelector>();
					if ((bool)componentInChildren)
					{
						componentInChildren.SetSprite(sprite);
					}
				}
				if (k >= MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots)
				{
					GridItemSetLocked(k, true);
					GridItemTriggerEvent(k, SpriteGridItemEvents.Event.OnDisabledSlotsFull);
				}
				i++;
			}
			RestoreGridIndices(selectedSpriteIndex, slotSpriteIndices);
			for (; i < MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots; i++)
			{
				CreateNewEmptySlot();
			}
			int num = MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots;
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct("SpriteInventoryRow");
			if ((bool)product)
			{
				num = product.GetCostIndexCount() * m_gridRowSize;
			}
			if (MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots < num)
			{
				int num2 = m_gridRowSize - i % m_gridRowSize;
				for (int num3 = num2; num3 > 0; num3--)
				{
					CreateNewEmptySlot();
					GridItemSetLocked(i, true);
					GridItemTriggerEvent(i, SpriteGridItemEvents.Event.OnDisabledSlotsFull);
					i++;
				}
			}
			m_setAddRow = true;
		}

		private void ClearInventory()
		{
			for (int i = 0; i < m_spriteGrid.transform.childCount; i++)
			{
				Transform child = m_spriteGrid.transform.GetChild(i);
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}

		private void RebuildInventory()
		{
			ClearInventory();
			m_buildInventory = true;
		}

		private GameObject CreateNewEmptySlot(bool triggerEvent = false)
		{
			GameObject button;
			CreateGridItem(SpriteGridItem.Type.Empty, out button);
			if (triggerEvent)
			{
				GridItemTriggerEvent(button.transform.parent.GetSiblingIndex(), SpriteGridItemEvents.Event.OnNewlyCreatedSlot);
			}
			return button;
		}

		private void FilterInventory()
		{
			SpriteImageSelector[] componentsInChildren = m_spriteGrid.gameObject.GetComponentsInChildren<SpriteImageSelector>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				SpriteInstance sprite = componentsInChildren[i].GetSprite();
				bool active = m_evolveFilter == null;
				if (m_evolveFilter != null && sprite != null && (m_evolveFilter.RequiredType == SpriteDefines.SpriteType.None || m_evolveFilter.RequiredType == sprite.Parent.Type))
				{
					active = i < MonoSingleton<SpriteInventory>.Instance.NumUnlockedSlots && i != m_selectedGridIndex;
					if (m_evolveIngredients != null)
					{
						for (int j = 0; j < m_evolveIngredients.Length; j++)
						{
							if (m_evolveIngredients[j] == i)
							{
								active = false;
							}
							int slotIndex = 0;
							if (IsEquipped(i, ref slotIndex))
							{
								active = false;
							}
						}
					}
					if (m_evolveFilter.RequiredType == SpriteDefines.SpriteType.Durable)
					{
						DurableSpriteInstance durableSpriteInstance = (DurableSpriteInstance)sprite;
						if ((int)durableSpriteInstance.GetLevel() < m_evolveFilter.RequiredLevel)
						{
							active = false;
						}
					}
					else if (m_evolveFilter.RequiredType == SpriteDefines.SpriteType.Consumable)
					{
						ConsumableSpriteInstance consumableSpriteInstance = (ConsumableSpriteInstance)sprite;
						if (consumableSpriteInstance.Parent.Rank < m_evolveFilter.RequiredLevel)
						{
							active = false;
						}
					}
					else
					{
						active = false;
					}
				}
				SpriteGridItemEvents componentInChildren = componentsInChildren[i].GetComponentInChildren<SpriteGridItemEvents>();
				if (componentInChildren != null)
				{
					if (m_evolveFilter != null)
					{
						componentInChildren.TriggerEvent(SpriteGridItemEvents.Event.OnRecipeFilterOn);
					}
					else
					{
						componentInChildren.TriggerEvent(SpriteGridItemEvents.Event.OnRecipeFilterOff);
					}
				}
				componentsInChildren[i].gameObject.transform.parent.gameObject.SetActive(active);
			}
		}

		private bool CreateGridItem(SpriteGridItem.Type gridItemType, out GameObject button, int level = 0)
		{
			button = UnityEngine.Object.Instantiate(m_spriteButtonPrefab);
			if ((bool)button)
			{
				button.transform.SetParent(m_spriteGrid.transform);
				button.transform.localScale = Vector3.one;
				SetupGridItem(button, gridItemType, level);
				return true;
			}
			return false;
		}

		private void SetupGridItem(GameObject button, SpriteGridItem.Type itemType, int level = 0)
		{
			SpriteGridItem componentInChildren = button.GetComponentInChildren<SpriteGridItem>(true);
			SpriteGridItemEvents componentInChildren2 = button.GetComponentInChildren<SpriteGridItemEvents>(true);
			componentInChildren.ItemType = itemType;
			componentInChildren.ItemLevel = level;
			switch (componentInChildren.ItemType)
			{
			case SpriteGridItem.Type.Empty:
				componentInChildren2.TriggerEvent(SpriteGridItemEvents.Event.OnEmpty);
				break;
			case SpriteGridItem.Type.AddSlot:
				componentInChildren2.TriggerEvent(SpriteGridItemEvents.Event.OnAddSlot);
				break;
			case SpriteGridItem.Type.Durable:
				componentInChildren2.TriggerEvent(SpriteGridItemEvents.Event.OnIsDurable);
				break;
			case SpriteGridItem.Type.Consumable:
				componentInChildren2.TriggerEvent(SpriteGridItemEvents.Event.OnIsConsumable);
				break;
			}
		}

		private void SelectSprite(int gridIndex, int slotIndex)
		{
			bool flag = true;
			if (gridIndex >= 0 && gridIndex < m_inventoryIndices.Length)
			{
				int num = m_inventoryIndices[gridIndex];
				if (num >= 0 && num < MonoSingleton<SpriteInventory>.Instance.GetNumSprites())
				{
					flag = false;
					SpriteGridItem.Type type = SpriteGridItem.Type.None;
					if (GridItemGetType(gridIndex, ref type, true) && type != SpriteGridItem.Type.Empty && type != SpriteGridItem.Type.None)
					{
						if (m_selectedGridIndex != -1)
						{
							GridItemTriggerEvent(m_selectedGridIndex, SpriteGridItemEvents.Event.OnDeselect);
						}
						GridItemTriggerEvent(gridIndex, SpriteGridItemEvents.Event.OnSelect);
					}
					SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(num);
					if (m_infoPanelImage != null)
					{
						m_infoPanelImage.SetSprite(sprite);
					}
					if (m_buttonPanelImage != null)
					{
						m_buttonPanelImage.SetSprite(sprite);
					}
					if (sprite.Parent.Type == SpriteDefines.SpriteType.Durable)
					{
						m_onDurableSpriteSelected.Invoke();
						m_spriteSlotControllers[slotIndex].TriggerEvent(SpriteSlotController.Event.OnSelectedDurableSprite);
					}
					else if (sprite.Parent.Type == SpriteDefines.SpriteType.Consumable)
					{
						m_onConsumableSpriteSelected.Invoke();
						m_spriteSlotControllers[slotIndex].TriggerEvent(SpriteSlotController.Event.OnSelectedConsumableSprite);
					}
					m_selectedGridIndex = gridIndex;
					OnTeamChanged();
				}
			}
			if (flag)
			{
				if (m_selectedGridIndex != -1)
				{
					GridItemTriggerEvent(m_selectedGridIndex, SpriteGridItemEvents.Event.OnDeselect);
					m_selectedGridIndex = -1;
				}
				m_spriteSlotControllers[slotIndex].TriggerEvent(SpriteSlotController.Event.OnSelectedNoSprite);
				m_onNoSpriteSelected.Invoke();
				ToggleDuplicateBehaviourSprites(true);
			}
		}

		private void RefreshEvolveRecipes(bool refreshIngredients)
		{
			if (m_selectedGridIndex < 0 || m_selectedGridIndex >= m_inventoryIndices.Length)
			{
				return;
			}
			SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(m_inventoryIndices[m_selectedGridIndex]);
			if (sprite == null)
			{
				return;
			}
			bool flag = sprite.Parent.Type == SpriteDefines.SpriteType.Durable;
			if (flag && refreshIngredients)
			{
				DurableSpriteInstance durableSpriteInstance = (DurableSpriteInstance)sprite;
				List<SpriteEvolveIngredient> evolveRecipe = durableSpriteInstance.GetEvolveRecipe();
				if (evolveRecipe != null)
				{
					m_evolveIngredients = new int[evolveRecipe.Count];
					for (int i = 0; i < evolveRecipe.Count; i++)
					{
						m_evolveIngredients[i] = -1;
					}
				}
				else
				{
					m_evolveIngredients = null;
				}
			}
			if (m_infoEvolveRequirements != null)
			{
				m_infoEvolveRequirements.Refresh(sprite);
			}
			if (m_evolveEvolveRequirements != null)
			{
				m_evolveEvolveRequirements.Refresh(sprite);
			}
			if (m_evolveHint != null)
			{
				m_evolveHint.Set(flag);
			}
		}

		private void RefreshEvolveButton()
		{
			if (m_evolveButtonInterable == null)
			{
				return;
			}
			bool flag = false;
			if (m_evolveIngredients != null)
			{
				flag = true;
				for (int i = 0; i < m_evolveIngredients.Length; i++)
				{
					if (m_evolveIngredients[i] < 0)
					{
						flag = false;
					}
				}
			}
			m_evolveButtonInterable.Set(flag);
		}

		private void RefreshSpriteImages()
		{
			for (int i = 0; i < m_spriteSlotImageSelectors.Length; i++)
			{
				if (m_spriteSlots[i] >= 0 && m_spriteSlots[i] < m_inventoryIndices.Length)
				{
					SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(m_inventoryIndices[m_spriteSlots[i]]);
					m_spriteSlotImageSelectors[i].SetSprite(sprite);
				}
				else
				{
					m_spriteSlotImageSelectors[i].Reset(SpriteSlotImageSelector.IsThisSlotUnlocked(m_spriteSlotImageSelectors[i].Slot));
				}
			}
			if (m_selectedGridIndex >= 0 && m_selectedGridIndex < m_inventoryIndices.Length)
			{
				SpriteInstance sprite2 = MonoSingleton<SpriteInventory>.Instance.GetSprite(m_inventoryIndices[m_selectedGridIndex]);
				if (m_infoPanelImage != null)
				{
					m_infoPanelImage.SetSprite(sprite2);
				}
				if (m_buttonPanelImage != null)
				{
					m_buttonPanelImage.SetSprite(sprite2);
				}
			}
			else
			{
				if (m_infoPanelImage != null)
				{
					m_infoPanelImage.Reset();
				}
				if (m_buttonPanelImage != null)
				{
					m_buttonPanelImage.Reset();
				}
			}
		}

		private bool IsSlotEmpty(int slot)
		{
			if (m_spriteSlots[slot] == -1)
			{
				return true;
			}
			return false;
		}

		private void OnSpriteRemoved(int gridIndex)
		{
			int num = m_inventoryIndices[gridIndex];
			for (int i = 0; i < m_inventoryIndices.Length - 1; i++)
			{
				if (i >= gridIndex)
				{
					m_inventoryIndices[i] = m_inventoryIndices[i + 1];
				}
				if (m_inventoryIndices[i] >= num)
				{
					m_inventoryIndices[i]--;
				}
			}
			m_inventoryIndices[m_inventoryIndices.Length - 1] = -1;
			if (m_evolveIngredients != null)
			{
				for (int j = 0; j < m_evolveIngredients.Length; j++)
				{
					if (gridIndex == m_evolveIngredients[j])
					{
						m_evolveIngredients[j] = -1;
					}
					else if (gridIndex < m_evolveIngredients[j])
					{
						m_evolveIngredients[j]--;
					}
				}
			}
			if (m_selectedGridIndex == gridIndex)
			{
				GridItemSetEquip(m_selectedGridIndex, false);
				m_selectedGridIndex = -1;
			}
			else if (gridIndex < m_selectedGridIndex && m_selectedGridIndex > 0)
			{
				m_selectedGridIndex--;
			}
			for (int k = 0; k < m_spriteSlots.Length; k++)
			{
				if (m_spriteSlots[k] == gridIndex)
				{
					GridItemSetEquip(m_spriteSlots[k], false);
					m_spriteSlots[k] = -1;
				}
				else if (m_spriteSlots[k] > gridIndex)
				{
					GridItemSetEquip(m_spriteSlots[k], false);
					m_spriteSlots[k]--;
					GridItemSetEquip(m_spriteSlots[k], true);
				}
			}
		}

		private void RemoveSprite(int gridIndex, PlayerStateWriter writer)
		{
			if (gridIndex >= 0 && gridIndex < m_inventoryIndices.Length)
			{
				MonoSingleton<SpriteInventory>.Instance.Remove(m_inventoryIndices[gridIndex], writer);
			}
			OnSpriteRemoved(gridIndex);
			OnTeamChanged();
			SaveTeam(writer);
			RebuildInventory();
		}

		private void Update()
		{
			if (!(MenuSystem.Instance.CurrentPage == this))
			{
				return;
			}
			if (m_setAddRow)
			{
				m_setAddRow = false;
				SetAddRowButton();
			}
			if (m_autoSelectSprite == null)
			{
				return;
			}
			int num = MonoSingleton<SpriteInventory>.Instance.FindSprite(m_autoSelectSprite);
			if (num >= 0)
			{
				int gridIndex = GetGridIndex(num);
				if (gridIndex >= 0 && !GridItemLocked(gridIndex))
				{
					SpriteGridItem[] componentsInChildren = m_spriteGrid.GetComponentsInChildren<SpriteGridItem>(true);
					float num2 = Mathf.Floor(gridIndex / 4);
					float num3 = Mathf.Floor(componentsInChildren.Length / 4) - 1f;
					float num4 = 0f;
					if (num3 > 0f)
					{
						num4 = num2 / num3;
					}
					m_spriteGridScrollRect.verticalNormalizedPosition = 1f - num4;
					SelectSprite(gridIndex, m_selectedSlot);
				}
			}
			m_autoSelectSprite = null;
		}

		private void LateUpdate()
		{
			if (MenuSystem.Instance.CurrentPage == this && m_buildInventory)
			{
				BuildInventory();
				SelectSprite(m_selectedGridIndex, m_selectedSlot);
				m_buildInventory = false;
			}
		}
	}
}
