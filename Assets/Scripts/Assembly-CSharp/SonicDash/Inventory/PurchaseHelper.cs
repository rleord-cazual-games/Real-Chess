using SonicDash.UI;
using UnityEngine;

namespace SonicDash.Inventory
{
	public class PurchaseHelper : MonoBehaviour
	{
		public static void ShowConfirmation(PurchaseDialog.PurchaseDelegate func)
		{
			ShowPurchaseConfirmation(func);
		}

		public static void ShowPurchaseConfirmation(PurchaseDialog.PurchaseDelegate func)
		{
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.purchaseconfirmation, null, delegate(DialogPage page)
			{
				((PurchaseDialog)page).SetPurchase(func);
			});
		}

		public static void ShowPurchaseConfirmation(purchaseType currency, int value, PurchaseDelegate func)
		{
			ShowPurchaseConfirmation(currency, value, func, false);
		}

		public static void ShowPurchaseConfirmation(purchaseType currency, int value, PurchaseDelegate func, bool enqueue)
		{
			PurchaseDialog purchaseDialog = Object.FindObjectOfType<PurchaseDialog>();
			if (!(purchaseDialog != null))
			{
				return;
			}
			if (currency != purchaseType.Rings)
			{
				if (enqueue)
				{
					DialogSystem.Instance.EnqueuePageAfterCurrent(DialogPageIdentifier.purchaseconfirmation);
				}
				else
				{
					DialogSystem.Instance.ShowPage(DialogPageIdentifier.purchaseconfirmation);
				}
			}
			if (currency == purchaseType.Rings)
			{
				purchaseDialog.ConfirmPurchase();
			}
		}
	}
}
