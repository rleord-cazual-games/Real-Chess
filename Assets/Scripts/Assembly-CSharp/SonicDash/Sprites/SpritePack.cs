using UnityEngine;

namespace SonicDash.Sprites
{
	public class SpritePack : MonoBehaviour
	{
		public enum PackPaymentTypes
		{
			Free = 0,
			Rings = 1,
			RedRings = 2,
			Money = 3
		}

		public enum PackValues
		{
			Low = 0,
			Med = 1,
			High = 2
		}

		[SerializeField]
		public string PackName = "Test Pack";

		[SerializeField]
		public string PackDescription = "Contains multiple sprites";

		[SerializeField]
		public bool AvailableInStore = true;

		[SerializeField]
		public PackPaymentTypes PackCurrency;

		[SerializeField]
		public int PackCost = 10;

		[SerializeField]
		public int NumberOfRandomisedSprites = 1;

		[SerializeField]
		public float DurableConsumeableRatio = 0.5f;

		[SerializeField]
		public PackValues PackValue;

		[SerializeField]
		public SpriteDefinition[] PreDefinedSprites;

		private int m_spritePackManagerIndex = -1;

		public void SetSpritePackManagerIndex(int i)
		{
			m_spritePackManagerIndex = i;
		}

		public int GetSpritePackManagerIndex()
		{
			return m_spritePackManagerIndex;
		}

		public int GetNumberOfSpritesInPack()
		{
			return NumberOfRandomisedSprites + PreDefinedSprites.Length;
		}
	}
}
