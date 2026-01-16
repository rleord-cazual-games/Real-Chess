using Hardlight.Localisation;
using UnityEngine;

namespace SonicDash.Inventory
{
	public class PrizeBox : MonoBehaviour
	{
		[SerializeField]
		private string m_productId;

		[SerializeField]
		private LanguageStringIdentifier m_stringID;

		[SerializeField]
		private Sprite m_BoxSprite;

		[SerializeField]
		private PrizeBox m_backupBox;

		private PrizeBoxContents[] m_boxRewards;

		private float m_WeightingTotal;

		public string ProductId
		{
			get
			{
				return m_productId;
			}
			set
			{
				m_productId = value;
			}
		}

		public LanguageStringIdentifier StringID
		{
			get
			{
				return m_stringID;
			}
			set
			{
				m_stringID = value;
			}
		}

		public Sprite BoxSprite
		{
			get
			{
				return m_BoxSprite;
			}
			set
			{
				m_BoxSprite = value;
			}
		}

		public PrizeBox BackupBox
		{
			get
			{
				return m_backupBox;
			}
			set
			{
				m_backupBox = value;
			}
		}

		public void SetupBox()
		{
			m_boxRewards = GetComponentsInChildren<PrizeBoxContents>();
			m_WeightingTotal = 0f;
			for (int i = 0; i < m_boxRewards.Length; i++)
			{
				m_WeightingTotal += m_boxRewards[i].Probability;
			}
		}

		public bool IsRewardable()
		{
			if (m_backupBox == null)
			{
				return true;
			}
			for (int i = 0; i < m_boxRewards.Length; i++)
			{
				Reward[] components = m_boxRewards[i].GetComponents<Reward>();
				for (int j = 0; j < components.Length; j++)
				{
					if (!MonoSingleton<Vendor>.Instance.AreAllItemsRewardable(components[j].ProductID))
					{
						return false;
					}
				}
			}
			return true;
		}

		public Reward GetRewardByIndex(int index)
		{
			if (index < m_boxRewards.Length)
			{
				Reward[] components = m_boxRewards[index].GetComponents<Reward>();
				if (components != null)
				{
					return components[0];
				}
				return null;
			}
			return null;
		}

		public Reward[] GetRandomPrizeSet(bool includeSprites = true)
		{
			if (m_boxRewards == null || m_boxRewards.Length == 0)
			{
				return null;
			}
			bool flag = false;
			int num = 0;
			do
			{
				float num2 = Random.Range(0f, m_WeightingTotal);
				int num3 = 0;
				while (num2 >= 0f)
				{
					num2 -= m_boxRewards[num3].Probability;
					num3++;
				}
				num3--;
				Reward[] components = m_boxRewards[num3].GetComponents<Reward>();
				flag = true;
				if (!includeSprites)
				{
					for (int i = 0; i < components.Length; i++)
					{
						VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(components[i].ProductID);
						if (product.Category == VendorProduct.ProductCategory.Sprite)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					return components;
				}
			}
			while (num++ < 100);
			return null;
		}
	}
}
