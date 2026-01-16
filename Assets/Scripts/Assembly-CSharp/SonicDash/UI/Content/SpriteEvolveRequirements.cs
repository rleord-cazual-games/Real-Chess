using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Sprites;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class SpriteEvolveRequirements : MonoBehaviour
	{
		[SerializeField]
		private PropertyReference[] m_evolveIngredients = new PropertyReference[3];

		[SerializeField]
		private PropertyReference[] m_evolvePluses = new PropertyReference[2];

		[SerializeField]
		private Text[] m_evolveText = new Text[3];

		[SerializeField]
		private Image[] m_evolveImages = new Image[6];

		private LanguageStringIdentifier m_durableAnyString = LanguageStringIdentifier.SPRITE_EVOLVE_REQ_DURABLE_ANY;

		private LanguageStringIdentifier m_consumableAnyString = LanguageStringIdentifier.SPRITE_EVOLVE_REQ_CONSUMABLE_ANY;

		private LanguageStringIdentifier m_durableLevelString = LanguageStringIdentifier.SPRITE_EVOLVE_REQ_DURABLE_LEVEL;

		public void Refresh(SpriteInstance spriteInstance)
		{
			int num = 0;
			DurableSpriteInstance durableSpriteInstance = null;
			List<SpriteEvolveIngredient> list = null;
			if (spriteInstance.Parent.Type == SpriteDefines.SpriteType.Durable)
			{
				durableSpriteInstance = (DurableSpriteInstance)spriteInstance;
				list = durableSpriteInstance.GetEvolveRecipe();
				if (list != null)
				{
					num = list.Count;
				}
			}
			for (int i = 0; i < 3; i++)
			{
				if (i < num)
				{
					if (m_evolveIngredients[i] != null)
					{
						m_evolveIngredients[i].Set(true);
					}
					if (i > 0 && m_evolvePluses[i - 1] != null)
					{
						m_evolvePluses[i - 1].Set(true);
					}
					if (durableSpriteInstance == null)
					{
						continue;
					}
					if (m_evolveImages[i] != null)
					{
						SpriteInstance evolveIngredient = SpriteSelectPage.Instance.GetEvolveIngredient(i);
						Material material = m_evolveImages[i].material;
						if (material != null)
						{
							if (evolveIngredient != null)
							{
								m_evolveImages[i].gameObject.SetActive(false);
								m_evolveImages[i + 3].gameObject.SetActive(true);
								m_evolveImages[i + 3].sprite = evolveIngredient.DisplayImage;
							}
							else
							{
								m_evolveImages[i + 3].gameObject.SetActive(false);
							}
						}
					}
					if (!(m_evolveText[i] != null))
					{
						continue;
					}
					SpriteInstance evolveIngredient2 = SpriteSelectPage.Instance.GetEvolveIngredient(i);
					if (evolveIngredient2 != null)
					{
						m_evolveText[i].gameObject.SetActive(false);
						continue;
					}
					m_evolveText[i].gameObject.SetActive(true);
					if (list[i].RequiredType == SpriteDefines.SpriteType.Durable)
					{
						if (list[i].RequiredLevel > 0)
						{
							m_evolveText[i].text = string.Format(HLLanguage.Strings.GetString(m_durableLevelString), list[i].RequiredLevel + 1);
						}
						else
						{
							m_evolveText[i].text = HLLanguage.Strings.GetString(m_durableAnyString);
						}
					}
					else
					{
						m_evolveText[i].text = HLLanguage.Strings.GetString(m_consumableAnyString);
					}
				}
				else
				{
					if (m_evolveIngredients[i] != null)
					{
						m_evolveIngredients[i].Set(false);
					}
					if (i > 0 && m_evolvePluses[i - 1] != null)
					{
						m_evolvePluses[i - 1].Set(false);
					}
				}
			}
		}
	}
}
