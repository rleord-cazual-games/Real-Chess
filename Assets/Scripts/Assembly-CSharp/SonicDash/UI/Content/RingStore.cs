using System;
using System.Collections.Generic;
using Hardlight.Localisation;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class RingStore : MonoBehaviour
	{
		[Serializable]
		public class StoreDisplayItem
		{
			[SerializeField]
			private string m_productId;

			[SerializeField]
			private LanguageStringIdentifier m_highlightText;

			[SerializeField]
			private int m_discount;

			public string ProductId
			{
				get
				{
					return m_productId;
				}
			}

			public LanguageStringIdentifier HighlightText
			{
				get
				{
					return m_highlightText;
				}
			}

			public int Discount
			{
				get
				{
					return m_discount;
				}
			}
		}

		[SerializeField]
		private GameObject m_storeBannerTemplate;

		[SerializeField]
		private GameObject m_scrollContainer;

		[SerializeField]
		private ScrollRect m_scrollRect;

		[SerializeField]
		private StoreDisplayItem[] m_storeItems;

		[SerializeField]
		private StoreDisplayItem[] m_storeItemsRedRing;

		private List<GameObject> m_banners = new List<GameObject>();

		public void RemoveBanners()
		{
			for (int i = 0; i < m_banners.Count; i++)
			{
				UnityEngine.Object.Destroy(m_banners[i]);
			}
			m_banners.Clear();
		}

		public void ShowRingTab()
		{
			PopulateList(m_storeItems);
		}

		public void ShowRedRingTab()
		{
			PopulateList(m_storeItemsRedRing);
		}

		private void PopulateList(StoreDisplayItem[] products)
		{
			RemoveBanners();
			RectTransform parent = (RectTransform)m_scrollContainer.transform;
			for (int i = 0; i < products.Length; i++)
			{
				string text = products[i].ProductId;
				if (text == "VIPModePaid" && PlayerState.Instance != null && PlayerState.Instance.VipPurchases == 0)
				{
					text = "VIPModePaidFirstTime";
				}
				GameObject gameObject = UnityEngine.Object.Instantiate(m_storeBannerTemplate);
				RectTransform rectTransform = (RectTransform)gameObject.transform;
				rectTransform.SetParent(parent, false);
				GameObject gameObject2 = rectTransform.GetChild(0).gameObject;
				RingStoreBanner component = gameObject2.GetComponent<RingStoreBanner>();
				component.Setup(text, products[i].Discount, products[i].HighlightText);
				gameObject.SetActive(true);
				gameObject2.SetActive(true);
				m_banners.Add(gameObject);
			}
			m_scrollRect.verticalNormalizedPosition = 1f;
		}
	}
}
