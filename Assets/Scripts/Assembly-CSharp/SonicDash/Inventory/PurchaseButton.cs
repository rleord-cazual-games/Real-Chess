using UnityEngine;

namespace SonicDash.Inventory
{
	public class PurchaseButton : MonoBehaviour
	{
		[SerializeField]
		private string m_productID;

		public string ProductID
		{
			get
			{
				return m_productID;
			}
			private set
			{
				m_productID = value;
			}
		}

		public int RedRings
		{
			get
			{
				return GetProductItemQuantity(ProductID, "RedStarRings");
			}
			set
			{
			}
		}

		public int Rings
		{
			get
			{
				return GetProductItemQuantity(ProductID, "GoldRings");
			}
			set
			{
			}
		}

		private int GetProductItemQuantity(string productID, string itemID)
		{
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(productID);
			if (product != null)
			{
				return product.GetQuantityOfItem(itemID);
			}
			return 0;
		}
	}
}
