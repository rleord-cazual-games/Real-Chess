using SonicDash.Sprites;
using UnityEngine;

namespace SonicDash.UI
{
	public class SpriteCarousel : Carousel
	{
		public enum SpriteCarouselFilter
		{
			AllSprites = 0,
			DurableSprites = 1,
			ConsumeableSprites = 2
		}

		[SerializeField]
		private Transform SpriteButtonPrefab;

		private SpriteCarouselFilter m_currentFilter = SpriteCarouselFilter.DurableSprites;

		public void OnEnable()
		{
			RefreshSpriteCarousel();
		}

		public void RefreshSpriteCarousel()
		{
			if (!(SpriteButtonPrefab != null))
			{
				return;
			}
			for (int i = 0; i < CarouselElements.Length; i++)
			{
				Object.Destroy(CarouselElements[i]);
			}
			SpriteDefinition[] array = null;
			switch (m_currentFilter)
			{
			case SpriteCarouselFilter.AllSprites:
			case SpriteCarouselFilter.DurableSprites:
			case SpriteCarouselFilter.ConsumeableSprites:
			{
				CarouselElements = new GameObject[array.Length];
				for (int j = 0; j < array.Length; j++)
				{
					Vector3 position = base.transform.position;
					Transform transform = Object.Instantiate(SpriteButtonPrefab, new Vector3(position.x, position.y, position.z), Quaternion.identity);
					transform.SetParent(base.transform);
					transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
					SpriteSelectionButton componentInChildren = transform.GetComponentInChildren<SpriteSelectionButton>();
					componentInChildren.m_sprite = array[j];
					CarouselElements[j] = transform.gameObject;
					elementspositioned = false;
				}
				break;
			}
			}
		}

		public void FillCarouselWithAllSprites()
		{
			m_currentFilter = SpriteCarouselFilter.AllSprites;
			RefreshSpriteCarousel();
		}

		public void FillCarouselWithDurableSprites()
		{
			m_currentFilter = SpriteCarouselFilter.DurableSprites;
			RefreshSpriteCarousel();
		}

		public void FillCarouselWithConsumeableSprites()
		{
			m_currentFilter = SpriteCarouselFilter.ConsumeableSprites;
			RefreshSpriteCarousel();
		}

		public override void UpdatePurchaseStatus()
		{
		}

		public void OnSpriteSlotChanged(SpriteDefinition sprite)
		{
			for (int i = 0; i < CarouselElements.Length; i++)
			{
				SpriteSelectionButton componentInChildren = CarouselElements[i].GetComponentInChildren<SpriteSelectionButton>();
				if (componentInChildren.m_sprite.Equals(sprite))
				{
					SetCarouselElementSelected(CarouselElements[i]);
				}
			}
		}
	}
}
