using System;
using SonicDash.Constants;
using UnityEngine;

namespace SonicDash.Sprites
{
	[Serializable]
	public class SpriteEvolveIngredient
	{
		[SerializeField]
		private SpriteDefines.SpriteType m_type;

		[SerializeField]
		private int m_level;

		public SpriteDefines.SpriteType RequiredType
		{
			get
			{
				return m_type;
			}
		}

		public int RequiredLevel
		{
			get
			{
				return m_level;
			}
		}

		public SpriteEvolveIngredient()
		{
			Set(SpriteDefines.SpriteType.None, 0);
		}

		public SpriteEvolveIngredient(SpriteDefines.SpriteType type, int level)
		{
			Set(type, level);
		}

		public void Set(SpriteDefines.SpriteType type, int level)
		{
			m_type = type;
			m_level = level;
		}
	}
}
