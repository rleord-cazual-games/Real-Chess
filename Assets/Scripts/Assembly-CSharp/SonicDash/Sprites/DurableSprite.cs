using System.Collections.Generic;
using SonicDash.Constants;
using UnityEngine;

namespace SonicDash.Sprites
{
	public class DurableSprite : Sprite
	{
		public enum Level
		{
			Level1 = 0,
			Level2 = 1,
			Level3 = 2,
			Level4 = 3,
			Level5 = 4,
			Level6 = 5,
			Level7 = 6,
			Level8 = 7,
			Level9 = 8,
			Level10 = 9,
			Level11 = 10,
			Level12 = 11,
			Level13 = 12,
			Level14 = 13,
			Level15 = 14,
			LevelMax = 15,
			LevelTeenStart = 5,
			LevelAdultStart = 10
		}

		[SerializeField]
		private UnityEngine.Sprite m_displayImageChild;

		[SerializeField]
		private UnityEngine.Sprite m_displayImageTeen;

		[SerializeField]
		private UnityEngine.Sprite m_displayImageAdult;

		[SerializeField]
		private UnityEngine.Sprite m_buttonImageChild;

		[SerializeField]
		private UnityEngine.Sprite m_buttonImageTeen;

		[SerializeField]
		private UnityEngine.Sprite m_buttonImageAdult;

		[SerializeField]
		private int m_firstEvolveAwardedXP;

		[SerializeField]
		private int m_secondEvolveAwardedXP;

		[SerializeField]
		private int m_maxLevelAwardedXP;

		[HideInInspector]
		[SerializeField]
		private List<SpriteEvolveIngredient> m_teenEvolveRecipe = new List<SpriteEvolveIngredient>
		{
			new SpriteEvolveIngredient(SpriteDefines.SpriteType.None, 0),
			new SpriteEvolveIngredient(SpriteDefines.SpriteType.Durable, 1)
		};

		[HideInInspector]
		[SerializeField]
		private List<SpriteEvolveIngredient> m_adultEvolveRecipe = new List<SpriteEvolveIngredient>
		{
			new SpriteEvolveIngredient(SpriteDefines.SpriteType.Consumable, 0),
			new SpriteEvolveIngredient(SpriteDefines.SpriteType.Durable, 1),
			new SpriteEvolveIngredient(SpriteDefines.SpriteType.Durable, 5)
		};

		public UnityEngine.Sprite DisplayImageChild
		{
			get
			{
				return m_displayImageChild;
			}
		}

		public UnityEngine.Sprite DisplayImageTeen
		{
			get
			{
				return m_displayImageTeen;
			}
		}

		public UnityEngine.Sprite DisplayImageAdult
		{
			get
			{
				return m_displayImageAdult;
			}
		}

		public UnityEngine.Sprite ButtonImageChild
		{
			get
			{
				return m_buttonImageChild;
			}
		}

		public UnityEngine.Sprite ButtonImageTeen
		{
			get
			{
				return m_buttonImageTeen;
			}
		}

		public UnityEngine.Sprite ButtonImageAdult
		{
			get
			{
				return m_buttonImageAdult;
			}
		}

		public Level EvolveToTeenLevel
		{
			get
			{
				return Level.Level5;
			}
		}

		public Level EvolveToAdultLevel
		{
			get
			{
				return Level.Level10;
			}
		}

		public Level TeenLevelStart
		{
			get
			{
				return Level.Level6;
			}
		}

		public Level AdultLevelStart
		{
			get
			{
				return Level.Level11;
			}
		}

		public List<SpriteEvolveIngredient> TeenEvolveRecipe
		{
			get
			{
				return m_teenEvolveRecipe;
			}
		}

		public List<SpriteEvolveIngredient> AdultEvolveRecipe
		{
			get
			{
				return m_adultEvolveRecipe;
			}
		}

		public int FirstEvolveAwardedXP
		{
			get
			{
				return m_firstEvolveAwardedXP;
			}
		}

		public int SecondEvolveAwardedXP
		{
			get
			{
				return m_secondEvolveAwardedXP;
			}
		}

		public int MaxLevelAwardedXP
		{
			get
			{
				return m_maxLevelAwardedXP;
			}
		}

		public List<SpriteEvolveIngredient> GetTeenEvolveRecipe()
		{
			return m_teenEvolveRecipe;
		}

		public List<SpriteEvolveIngredient> GetAdultEvolveRecipe()
		{
			return m_adultEvolveRecipe;
		}

		public UnityEngine.Sprite DisplayImage(int level)
		{
			if (level < (int)TeenLevelStart)
			{
				return DisplayImageChild;
			}
			if (level < (int)AdultLevelStart)
			{
				return DisplayImageTeen;
			}
			return DisplayImageAdult;
		}

		public UnityEngine.Sprite ButtonImage(int level)
		{
			if (level < (int)TeenLevelStart)
			{
				return ButtonImageChild;
			}
			if (level < (int)AdultLevelStart)
			{
				return ButtonImageTeen;
			}
			return ButtonImageAdult;
		}
	}
}
