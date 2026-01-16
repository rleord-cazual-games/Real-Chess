using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class ProductPriceHelper : MonoBehaviour
	{
		public enum ProductIDSource
		{
			Property = 0,
			ProductName = 1
		}

		public enum CostIndexSource
		{
			Property = 0,
			CostIndex = 1
		}

		[SerializeField]
		private PropertyReference m_productIDreference;

		[SerializeField]
		private ProductIDSource m_PIDSource = ProductIDSource.ProductName;

		[SerializeField]
		private string m_productID = string.Empty;

		[SerializeField]
		private int m_costIndex;

		[SerializeField]
		private CostIndexSource m_costIndexSource = CostIndexSource.CostIndex;

		[SerializeField]
		private PropertyReference m_costIndexReference;

		[SerializeField]
		private Text m_priceLable;

		[SerializeField]
		private GameObject m_redStarRingIcon;

		[SerializeField]
		private GameObject m_goldRingIcon;

		[SerializeField]
		private bool m_liveUpdate;

		public int CostIndex
		{
			get
			{
				return m_costIndex;
			}
			set
			{
				m_costIndex = value;
			}
		}

		public CostIndexSource CostIDSource
		{
			get
			{
				return m_costIndexSource;
			}
			set
			{
				m_costIndexSource = value;
			}
		}

		public string ProductID
		{
			get
			{
				return m_productID;
			}
			set
			{
				m_productID = value;
			}
		}

		public ProductIDSource PIDSource
		{
			get
			{
				return m_PIDSource;
			}
			set
			{
				m_PIDSource = value;
			}
		}

		private void OnEnable()
		{
			RefreshFields();
		}

		private void OnUpdate()
		{
			if (m_liveUpdate)
			{
				RefreshFields();
			}
		}

		public void RefreshFields()
		{
			string id = m_productID;
			if (m_PIDSource == ProductIDSource.Property && m_productIDreference != null)
			{
				id = m_productIDreference.Get().ToString();
			}
			int num = m_costIndex;
			if (m_costIndexSource == CostIndexSource.Property && m_costIndexReference != null)
			{
				num = (int)m_costIndexReference.Get();
				if (num < 0)
				{
					num = 0;
				}
			}
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(id);
			if (!(product != null))
			{
				return;
			}
			if (product.GetSupportsProductCostIndex(num))
			{
				if (!product.IsAppStoreProduct())
				{
					int cost;
					VendorProduct.ProductCost.Type type;
					product.CalculateCost(num, out cost, out type);
					if (m_goldRingIcon != null)
					{
						m_goldRingIcon.SetActive(type == VendorProduct.ProductCost.Type.GoldRings);
					}
					if (m_redStarRingIcon != null)
					{
						m_redStarRingIcon.SetActive(type == VendorProduct.ProductCost.Type.RedStarRings);
					}
				}
				else
				{
					if (m_goldRingIcon != null)
					{
						m_goldRingIcon.SetActive(false);
					}
					if (m_redStarRingIcon != null)
					{
						m_redStarRingIcon.SetActive(false);
					}
				}
				m_priceLable.text = product.GetFormattedCost(num);
			}
			else
			{
				m_priceLable.text = product.GetFormattedCost(num);
			}
		}
	}
}
