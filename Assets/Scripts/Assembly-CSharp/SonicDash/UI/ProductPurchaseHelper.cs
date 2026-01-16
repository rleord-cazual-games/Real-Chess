using UnityEngine;

namespace SonicDash.UI
{
	public class ProductPurchaseHelper : MonoBehaviour
	{
		[SerializeField]
		private string m_productID = string.Empty;

		[SerializeField]
		private int m_costIndex;

		public void AttemptPurchase()
		{
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext(m_productID);
			purchaseContext.PurchaseIndex = m_costIndex;
			purchaseContext.Quantity = 1;
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, null);
		}
	}
}
