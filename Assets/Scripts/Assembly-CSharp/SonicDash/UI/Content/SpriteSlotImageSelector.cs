using SonicDash.Inventory;
using SonicDash.Sprites;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class SpriteSlotImageSelector : SpriteImageSelector
	{
		[SerializeField]
		private int m_slot;

		[SerializeField]
		private static int InitialUnlockSlot = 1;

		public int Slot
		{
			get
			{
				return m_slot;
			}
		}

		protected virtual void Start()
		{
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			bool unlocked = ((m_slot == InitialUnlockSlot) ? true : false);
			writer.PlayerState.SetSpriteSlotUnlocked(m_slot, unlocked);
		}

		public void Refresh()
		{
			SetFromSpriteSlot();
		}

		protected void OnEnable()
		{
			SetFromSpriteSlot();
		}

		public static bool IsThisSlotUnlocked(int slot)
		{
			return PlayerState.Instance.GetSpriteSlotUnlocked(slot) || slot == InitialUnlockSlot;
		}

		private void SetFromSpriteSlot()
		{
			int spriteInventoryIndexInSlot = PlayerState.Instance.GetSpriteInventoryIndexInSlot(m_slot);
			SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(spriteInventoryIndexInSlot);
			bool slotUnlocked = IsThisSlotUnlocked(m_slot);
			if (sprite == null)
			{
				Reset(slotUnlocked);
			}
			else
			{
				SetSprite(sprite, slotUnlocked);
			}
		}

		public void BuySlot()
		{
			DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.sprite_slot, null, delegate(DialogPage page)
			{
				((SpriteSlot)page).PrepareDialog(m_slot, base.gameObject);
			});
		}
	}
}
