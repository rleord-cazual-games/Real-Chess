using SonicDash.Inventory;
using UnityEngine;

public class RedRingPurchase : MonoBehaviour
{
	public void InitRedRingPurchase()
	{
		MonoSingleton<RedRingPurchaseManager>.Instance.SetItemToPurchase(RedRingPurchaseManager.RedRingPurchaseItem.RedRingPurchaseDash);
	}
}
