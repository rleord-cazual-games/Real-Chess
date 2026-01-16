using System;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Sprites;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	public class SpriteDebugHandler : MonoBehaviour
	{
		[SerializeField]
		private Button m_selectSpriteButton;

		[SerializeField]
		private Button m_purchaseSpriteButton;

		[SerializeField]
		private Button m_removeSpriteButton;

		[SerializeField]
		private Button m_upgradeSpriteButton;

		[SerializeField]
		private Button m_equipSpriteButton;

		[SerializeField]
		private Button m_unequipSpriteButton;

		[SerializeField]
		private Button m_resetSpriteButton;

		[SerializeField]
		private Button m_clearInventoryButton;

		[SerializeField]
		private Button m_decreaseDropTimeButton;

		[SerializeField]
		private Text m_spriteTypeText;

		[SerializeField]
		private Text m_currentSpriteText;

		[SerializeField]
		private Text m_spriteLevelText;

		private int m_spriteIndex;

		private SpriteDefinition[] m_sprites;

		protected virtual void Awake()
		{
			m_selectSpriteButton.onClick.AddListener(OnSelectSpriteClicked);
			m_purchaseSpriteButton.onClick.AddListener(OnPurchaseSpriteClicked);
			m_removeSpriteButton.onClick.AddListener(OnRemoveSpriteClicked);
			m_upgradeSpriteButton.onClick.AddListener(OnUpgradeSpriteClicked);
			m_equipSpriteButton.onClick.AddListener(OnEquipSpriteClicked);
			m_unequipSpriteButton.onClick.AddListener(OnUnequipSpriteClicked);
			m_resetSpriteButton.onClick.AddListener(OnResetSpriteClicked);
			m_clearInventoryButton.onClick.AddListener(OnClearInventoryClicked);
			m_decreaseDropTimeButton.onClick.AddListener(OnDecreaseDropTimeClicked);
			m_sprites = MonoSingleton<SpriteDatabase>.Instance.GetAllEnabledSprites();
			SpriteChanged();
		}

		private void OnSelectSpriteClicked()
		{
			do
			{
				m_spriteIndex = (m_spriteIndex + 1) % m_sprites.Length;
			}
			while (!MonoSingleton<SpriteDatabase>.Instance.IsSpriteEnabledInGame(m_sprites[m_spriteIndex]));
			SpriteChanged();
		}

		private void OnPurchaseSpriteClicked()
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("OnPurchaseSpriteClicked"))
			{
				SpriteInstance spriteInstance = MonoSingleton<SpriteInventory>.Instance.CreateSpriteInstance(m_sprites[m_spriteIndex]);
				if (!MonoSingleton<SpriteInventory>.Instance.Add(spriteInstance, writer))
				{
					Vendor.RewardContext rewardContext = new Vendor.RewardContext("GoldRing");
					rewardContext.Quantity = spriteInstance.RingBreakdownValue;
					MonoSingleton<Vendor>.Instance.RewardContent(rewardContext, writer, null, "SpritePurchased");
				}
			}
			SpriteChanged();
		}

		private void OnRemoveSpriteClicked()
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("OnRemoveSpriteClicked"))
			{
				int num = MonoSingleton<SpriteInventory>.Instance.FindFirstIndexOf(m_sprites[m_spriteIndex]);
				if (num >= 0)
				{
					MonoSingleton<SpriteInventory>.Instance.Remove(num, writer);
				}
			}
			SpriteChanged();
		}

		private void OnUpgradeSpriteClicked()
		{
			if (m_sprites[m_spriteIndex].Type != SpriteDefines.SpriteType.Durable)
			{
				return;
			}
			int num = MonoSingleton<SpriteInventory>.Instance.FindFirstIndexOf(m_sprites[m_spriteIndex]);
			if (num >= 0)
			{
				DurableSpriteInstance spriteAsDurable = MonoSingleton<SpriteInventory>.Instance.GetSpriteAsDurable(num);
				if (spriteAsDurable != null)
				{
					spriteAsDurable.Upgrade();
				}
			}
			SpriteChanged();
		}

		private void OnEquipSpriteClicked()
		{
			int num = 1;
			for (int i = 0; i < 3; i++)
			{
				if (PlayerState.Instance.GetSpriteSlotUnlocked(i) && PlayerState.Instance.GetSpriteInventoryIndexInSlot(i) == -1)
				{
					num = i;
					break;
				}
			}
			using (PlayerStateWriter writer = new PlayerStateWriter("OnEquipSpriteClicked"))
			{
				int num2 = MonoSingleton<SpriteInventory>.Instance.FindFirstIndexOf(m_sprites[m_spriteIndex]);
				if (num2 >= 0)
				{
					int[] spriteSlots = PlayerState.Instance.SpriteSlots;
					spriteSlots[num] = num2;
					MonoSingleton<SpriteInventory>.Instance.SetSpriteSlots(spriteSlots, writer);
				}
			}
			SpriteChanged();
		}

		private void OnUnequipSpriteClicked()
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("OnUnequipSpriteClicked"))
			{
				int inventoryIndex = MonoSingleton<SpriteInventory>.Instance.FindFirstIndexOf(m_sprites[m_spriteIndex]);
				int slotForSpriteInventoryIndex = PlayerState.Instance.GetSlotForSpriteInventoryIndex(inventoryIndex);
				if (slotForSpriteInventoryIndex >= 0)
				{
					int[] spriteSlots = PlayerState.Instance.SpriteSlots;
					spriteSlots[slotForSpriteInventoryIndex] = -1;
					MonoSingleton<SpriteInventory>.Instance.SetSpriteSlots(spriteSlots, writer);
				}
			}
			SpriteChanged();
		}

		private void OnResetSpriteClicked()
		{
			if (m_sprites[m_spriteIndex].Type == SpriteDefines.SpriteType.Durable)
			{
				int num = MonoSingleton<SpriteInventory>.Instance.FindFirstIndexOf(m_sprites[m_spriteIndex]);
				if (num >= 0)
				{
					DurableSpriteInstance spriteAsDurable = MonoSingleton<SpriteInventory>.Instance.GetSpriteAsDurable(num);
					if (spriteAsDurable != null)
					{
						spriteAsDurable.Upgrade();
					}
				}
				SpriteChanged();
			}
			if (!m_sprites[m_spriteIndex].IsValid())
			{
				return;
			}
			int num2 = MonoSingleton<SpriteInventory>.Instance.FindFirstIndexOf(m_sprites[m_spriteIndex]);
			if (num2 >= 0)
			{
				SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(num2);
				if (sprite != null)
				{
					using (PlayerStateWriter writer = new PlayerStateWriter("OnResetSpriteClicked"))
					{
						sprite.Reset(writer);
					}
				}
			}
			SpriteChanged();
		}

		private void OnClearInventoryClicked()
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("OnSpriteClearInventoryButtonClicked"))
			{
				MonoSingleton<SpriteInventory>.Instance.ClearInventory(writer);
			}
		}

		private void OnDecreaseDropTimeClicked()
		{
			MonoSingleton<SpriteDropManager>.Instance.DecreaseSpriteDropTime(new TimeSpan(1, 0, 0));
		}

		private void SpriteChanged()
		{
			SpriteDefinition spriteDefinition = m_sprites[m_spriteIndex];
			bool flag = spriteDefinition.Type == SpriteDefines.SpriteType.Durable;
			m_spriteTypeText.text = "Type: " + spriteDefinition.Type;
			m_currentSpriteText.text = spriteDefinition.Name;
			m_spriteLevelText.gameObject.SetActive(flag);
			m_spriteLevelText.text = ((!flag) ? string.Empty : GetSpriteLevelText(spriteDefinition));
			if (MonoSingleton<SpriteInventory>.Instance.Contains(spriteDefinition))
			{
				if (spriteDefinition.Type == SpriteDefines.SpriteType.Durable)
				{
					m_purchaseSpriteButton.gameObject.SetActive(false);
				}
				m_removeSpriteButton.gameObject.SetActive(true);
				m_upgradeSpriteButton.gameObject.SetActive(flag);
				m_resetSpriteButton.gameObject.SetActive(flag);
				bool flag2 = false;
				int num = MonoSingleton<SpriteInventory>.Instance.FindFirstIndexOf(spriteDefinition);
				if (num >= 0)
				{
					flag2 = PlayerState.Instance.GetSlotForSpriteInventoryIndex(num) != -1;
				}
				m_equipSpriteButton.gameObject.SetActive(!flag2);
				m_unequipSpriteButton.gameObject.SetActive(flag2);
			}
			else
			{
				m_purchaseSpriteButton.gameObject.SetActive(true);
				m_upgradeSpriteButton.gameObject.SetActive(false);
				m_removeSpriteButton.gameObject.SetActive(false);
				m_equipSpriteButton.gameObject.SetActive(false);
				m_unequipSpriteButton.gameObject.SetActive(false);
				m_resetSpriteButton.gameObject.SetActive(false);
			}
		}

		private string GetSpriteLevelText(SpriteDefinition spriteDefinition)
		{
			if (spriteDefinition.Type == SpriteDefines.SpriteType.Durable)
			{
				int num = MonoSingleton<SpriteInventory>.Instance.FindFirstIndexOf(spriteDefinition);
				if (num >= 0)
				{
					DurableSpriteInstance spriteAsDurable = MonoSingleton<SpriteInventory>.Instance.GetSpriteAsDurable(num);
					if (spriteAsDurable != null)
					{
						return spriteAsDurable.GetLevel().ToString();
					}
				}
			}
			return string.Empty;
		}
	}
}
