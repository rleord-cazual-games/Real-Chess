using UnityEngine;

namespace SonicDash.UI.Content
{
	public class CharacterSelectedInfoAbilityLevel : MonoBehaviour
	{
		[SerializeField]
		private int m_level;

		public int Level
		{
			get
			{
				return m_level + 1;
			}
			set
			{
			}
		}

		public string ScoreBonusShortDescription
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.ScoreBonusShortDescription;
			}
			set
			{
			}
		}

		public string ScoreBonusValue
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.ScoreBonusValueLevels[m_level];
			}
			set
			{
			}
		}

		public string XPBonusValue
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.XPvalue(m_level);
			}
			set
			{
			}
		}

		public Color AbilitiesLevelsBackgroundGradientStart
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.AbilitiesLevelsInfo[m_level].m_backgroundGradientStart;
			}
			set
			{
			}
		}

		public Color AbilitiesLevelsBackgroundGradientEnd
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.AbilitiesLevelsInfo[m_level].m_backgroundGradientEnd;
			}
			set
			{
			}
		}

		public Color AbilitiesLevelsColor
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.AbilitiesLevelsInfo[m_level].m_lvlColor;
			}
			set
			{
			}
		}

		public Color AbilitiesLevelsColorText
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.AbilitiesLevelsInfo[m_level].m_textColor;
			}
			set
			{
			}
		}

		public Color AbilitiesLevelsValueGradientStart
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.AbilitiesLevelsInfo[m_level].m_valueGradientStart;
			}
			set
			{
			}
		}

		public Color AbilitiesLevelsValueGradientEnd
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.AbilitiesLevelsInfo[m_level].m_valueGradientEnd;
			}
			set
			{
			}
		}
	}
}
