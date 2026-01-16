using System;
using Hardlight;
using Hardlight.Localisation;
using UnityEngine;

[RequireComponent(typeof(ABTesting))]
public class VendorProduct : MonoBehaviour
{
	public enum ProductType
	{
		InGame = 0,
		InAppPurchase = 1
	}

	public enum ProductCategory
	{
		XP = 0,
		GoldRing = 1,
		RedRing = 2,
		Sprite = 3,
		PrizeBox = 4,
		VIP = 5,
		Character = 6,
		InGameProduct = 7
	}

	[Serializable]
	public class ProductItem
	{
		[SerializeField]
		private string m_inventoryId;

		[SerializeField]
		private int m_quantity;

		public string InventoryId
		{
			get
			{
				return m_inventoryId;
			}
		}

		public int Quantity
		{
			get
			{
				return m_quantity;
			}
		}
	}

	[Serializable]
	public class ProductCost
	{
		public enum Type
		{
			GoldRings = 0,
			RedStarRings = 1
		}

		[SerializeField]
		public Type m_type;

		[SerializeField]
		public int m_cost;
	}

	[SerializeField]
	private string m_id = string.Empty;

	[SerializeField]
	private ProductType m_productType;

	[SerializeField]
	private ProductCategory m_productCategory = ProductCategory.GoldRing;

	[SerializeField]
	private string m_appStoreId = string.Empty;

	[SerializeField]
	private ProductItem[] m_items;

	[SerializeField]
	private ProductCost[] m_cost;

	[SerializeField]
	private bool m_considerWhenShortOfFunds;

	[SerializeField]
	private Sprite m_storeImage;

	[SerializeField]
	private LanguageStringIdentifier m_storeDescription;

	public string ProductID
	{
		get
		{
			return m_id;
		}
	}

	public string AppStoreID
	{
		get
		{
			return m_appStoreId;
		}
	}

	public ProductType PurchaseType
	{
		get
		{
			return m_productType;
		}
	}

	public ProductCategory Category
	{
		get
		{
			return m_productCategory;
		}
	}

	public ProductItem[] InventoryItems
	{
		get
		{
			return m_items;
		}
	}

	public bool ConsiderWhenShortOfFunds
	{
		get
		{
			return m_considerWhenShortOfFunds;
		}
	}

	public Sprite StoreImage
	{
		get
		{
			return m_storeImage;
		}
	}

	public LanguageStringIdentifier StoreDescription
	{
		get
		{
			return m_storeDescription;
		}
	}

	public void CalculateCost(Vendor.PurchaseContext context, out int cost, out ProductCost.Type type)
	{
		CalculateCost(context.PurchaseIndex, out cost, out type);
		if (context.PriceMultiplier != 1f)
		{
			cost = Mathf.CeilToInt((float)cost * context.PriceMultiplier);
		}
	}

	public void CalculateCost(int productindex, out int cost, out ProductCost.Type type)
	{
		if (m_cost.Length == 0)
		{
			cost = 0;
			type = ProductCost.Type.GoldRings;
			return;
		}
		if (productindex < 0 || productindex >= m_cost.Length)
		{
			productindex = 0;
		}
		ProductCost productCost = m_cost[productindex];
		cost = productCost.m_cost;
		type = productCost.m_type;
	}

	public bool ContainsItems(string inventoryID, int quantity)
	{
		for (int i = 0; i < InventoryItems.Length; i++)
		{
			ProductItem productItem = InventoryItems[i];
			if (productItem.InventoryId == inventoryID && productItem.Quantity >= quantity)
			{
				return true;
			}
		}
		return false;
	}

	public int GetQuantityOfItem(string inventoryID)
	{
		for (int i = 0; i < InventoryItems.Length; i++)
		{
			ProductItem productItem = InventoryItems[i];
			if (productItem.InventoryId == inventoryID)
			{
				return productItem.Quantity;
			}
		}
		return 0;
	}

	public bool GetSupportsProductCostIndex(int index)
	{
		return index < m_cost.Length;
	}

	public int GetCostIndexCount()
	{
		return m_cost.Length;
	}

	public int GetRawCostValue(int index)
	{
		return m_cost[index].m_cost;
	}

	public bool IsAppStoreProduct()
	{
		return m_productType == ProductType.InAppPurchase;
	}

	public string GetFormattedCost(int index = 0)
	{
		if (IsAppStoreProduct())
		{
			return Store.GetProductCost(AppStoreID);
		}
		if (index >= 0 && index < m_cost.Length)
		{
			return m_cost[index].m_cost.ToString();
		}
		return string.Empty;
	}

	public string GetCleanCost(int index = 0)
	{
		if (IsAppStoreProduct())
		{
			return Store.GetProductCostClean(AppStoreID);
		}
		if (index >= 0 && index < m_cost.Length)
		{
			return m_cost[index].m_cost.ToString();
		}
		return string.Empty;
	}

	public string GetCurrencyCode()
	{
		if (IsAppStoreProduct())
		{
			return Store.GetProductCurrencyCode(AppStoreID);
		}
		return string.Empty;
	}

	public void CopyFromProduct(VendorProduct prod)
	{
		m_id = prod.ProductID;
		m_productType = prod.PurchaseType;
		m_appStoreId = prod.AppStoreID;
		m_considerWhenShortOfFunds = prod.ConsiderWhenShortOfFunds;
		m_cost = new ProductCost[prod.m_cost.Length];
		Array.Copy(prod.m_cost, m_cost, m_cost.Length);
		m_items = new ProductItem[prod.m_items.Length];
		Array.Copy(prod.m_items, m_items, m_items.Length);
	}
}
