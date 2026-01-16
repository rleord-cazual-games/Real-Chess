using SonicDash.Gameplay;
using SonicDash.UI;

namespace SonicDash.Inventory
{
	public class RedRingPurchaseManager : MonoSingleton<RedRingPurchaseManager>
	{
		public enum RedRingPurchaseItem
		{
			RedRingPurchaseInvalid = 0,
			RedRingPurchaseShield = 1,
			RedRingPurchaseDash = 2
		}

		private RedRingPurchaseItem m_itemToPurchase;

		public bool CanAffordItem(RedRingPurchaseItem itemtoPurchase)
		{
			int itemCost = GetItemCost(itemtoPurchase);
			int redStarRings = PlayerState.Instance.RedStarRings;
			if (redStarRings >= itemCost)
			{
				return true;
			}
			return false;
		}

		public void SetItemToPurchase(RedRingPurchaseItem itemtoPurchase)
		{
			m_itemToPurchase = itemtoPurchase;
			PurchaseItem();
		}

		public void CompleteItemPurchase(PlayerStateWriter writer)
		{
			DialogSystem.Instance.CloseAllPages();
			RedRingPurchaseItem itemToPurchase = m_itemToPurchase;
			if (itemToPurchase != RedRingPurchaseItem.RedRingPurchaseShield && itemToPurchase == RedRingPurchaseItem.RedRingPurchaseDash)
			{
				MonoSingleton<Dashing>.Instance.FillDashMeter();
			}
			m_itemToPurchase = RedRingPurchaseItem.RedRingPurchaseInvalid;
		}

		public void PurchaseItem()
		{
			int itemCost = GetItemCost(m_itemToPurchase);
			PurchaseHelper.ShowPurchaseConfirmation(purchaseType.RedRings, itemCost, CompleteItemPurchase);
		}

		public void CancelPurchase()
		{
			m_itemToPurchase = RedRingPurchaseItem.RedRingPurchaseInvalid;
		}

		private int GetItemCost(RedRingPurchaseItem item)
		{
			int result = 4;
			switch (item)
			{
			case RedRingPurchaseItem.RedRingPurchaseShield:
				result = 4;
				break;
			case RedRingPurchaseItem.RedRingPurchaseDash:
				result = 4;
				break;
			}
			return result;
		}
	}
}
