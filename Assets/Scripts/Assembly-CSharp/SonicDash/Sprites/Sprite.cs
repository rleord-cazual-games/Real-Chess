using Hardlight.Localisation;
using SonicDash.Constants;
using UnityEngine;

namespace SonicDash.Sprites
{
	public abstract class Sprite : MonoBehaviour
	{
		private SpriteDefinition m_definition;

		[SerializeField]
		private bool m_isEnabledInGame = true;

		[SerializeField]
		private int m_uniqueId = -1;

		[SerializeField]
		private bool m_IsFTUESprite;

		[SerializeField]
		private int m_cost;

		[SerializeField]
		private bool m_costRedRings;

		[SerializeField]
		private int m_sortWeighting;

		[SerializeField]
		private SpriteEffects m_effectPrefab;

		[SerializeField]
		private Color m_primaryColour = Color.white;

		[SerializeField]
		private Color m_secondaryColour = Color.white;

		[SerializeField]
		public float DropRate = 1f;

		[SerializeField]
		public LanguageStringIdentifier NameStringIdentifier;

		[SerializeField]
		public LanguageStringIdentifier AbilityStringIdentifier;

		public SpriteDefinition Definition
		{
			get
			{
				return m_definition;
			}
		}

		public SpriteDefines.SpriteType Type
		{
			get
			{
				return m_definition.Type;
			}
		}

		public string Name
		{
			get
			{
				return m_definition.Name;
			}
		}

		public int UniqueId
		{
			get
			{
				return m_uniqueId;
			}
		}

		public int CostRings
		{
			get
			{
				return (!m_costRedRings) ? m_cost : 0;
			}
		}

		public int CostRedRings
		{
			get
			{
				return m_costRedRings ? m_cost : 0;
			}
		}

		public int SortWeighting
		{
			get
			{
				return m_sortWeighting;
			}
		}

		public GameObject EffectPrefab
		{
			get
			{
				return m_effectPrefab.gameObject;
			}
		}

		public Color PrimaryColour
		{
			get
			{
				return m_primaryColour;
			}
		}

		public Color SecondaryColour
		{
			get
			{
				return m_secondaryColour;
			}
		}

		public Sprite()
		{
			m_definition.Reset();
		}

		public void Initialise(SpriteDefinition definition)
		{
			m_definition = definition;
		}

		public bool GetIsEnabledInGame()
		{
			return m_isEnabledInGame;
		}

		public bool GetIsFTUESprite()
		{
			return m_IsFTUESprite;
		}
	}
}
