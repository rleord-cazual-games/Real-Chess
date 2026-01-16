using SonicDash.UI.Content;
using UnityEngine;

namespace SonicDash.UI
{
	public class SpriteSlot : DialogPage
	{
		[SerializeField]
		private GameObject m_slot2Title;

		[SerializeField]
		private GameObject m_slot2Desc;

		[SerializeField]
		private GameObject m_slot3Title;

		[SerializeField]
		private GameObject m_slot3Desc;

		[SerializeField]
		private ProductPriceHelper m_priceHelper;

		private int m_slot = -1;

		private GameObject m_SlotObject;

		[SerializeField]
		private string m_productID = "SpriteRosterSlot";

		public int CostIndex { get; private set; }

		public string ProductID
		{
			get
			{
				return m_productID;
			}
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (m_priceHelper != null)
			{
				m_priceHelper.RefreshFields();
			}
			if (m_slot2Title != null)
			{
				m_slot2Title.SetActive(false);
			}
			if (m_slot2Desc != null)
			{
				m_slot2Desc.SetActive(false);
			}
			if (m_slot3Title != null)
			{
				m_slot3Title.SetActive(false);
			}
			if (m_slot3Desc != null)
			{
				m_slot3Desc.SetActive(false);
			}
			if (CostIndex == 0)
			{
				if (m_slot2Title != null)
				{
					m_slot2Title.SetActive(true);
				}
				if (m_slot2Desc != null)
				{
					m_slot2Desc.SetActive(true);
				}
			}
			if (CostIndex == 1)
			{
				if (m_slot3Title != null)
				{
					m_slot3Title.SetActive(true);
				}
				if (m_slot3Desc != null)
				{
					m_slot3Desc.SetActive(true);
				}
			}
		}

		public void PurchaseButtonClicked()
		{
			MonoSingleton<Vendor>.Instance.AttemptPurchase(ProductID, CostIndex, true, PurchaseCallback);
		}

		private bool PurchaseCallback(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success)
			{
				writer.PlayerState.SetSpriteSlotUnlocked(m_slot, true);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.SpritesUnlocked, 1L);
				HLEventDispatch.GenerateEvent("OnUnlockSprite");
				if (m_SlotObject != null)
				{
					SpriteSlotImageSelector component = m_SlotObject.GetComponent<SpriteSlotImageSelector>();
					if (component != null)
					{
						component.Refresh();
					}
					SpriteSlotLock spriteSlotLock = Object.FindObjectOfType<SpriteSlotLock>();
					if (spriteSlotLock != null)
					{
						spriteSlotLock.ReassessSlotButtons();
					}
				}
			}
			return true;
		}

		public void PrepareDialog(int slotNum, GameObject slotObj)
		{
			m_slot = slotNum;
			m_SlotObject = slotObj;
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				if (SpriteSlotImageSelector.IsThisSlotUnlocked(i))
				{
					num++;
				}
			}
			CostIndex = num - 1;
		}
	}
}
