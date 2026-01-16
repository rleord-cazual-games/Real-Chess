using SonicDash.Constants;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.Player;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class ResultsCharacterBonuses : MonoBehaviour
	{
		private struct BonusBlockInfo
		{
			public bool m_active;

			public float m_scoreBonus;

			public Color m_gradientStart;

			public Color m_gradientEnd;
		}

		[SerializeField]
		private Scoring.ScoreCriteria m_criteriaLane = Scoring.ScoreCriteria.Combo;

		private BonusBlockInfo[] m_infoBlocks = new BonusBlockInfo[3];

		private int m_numCharsThisLane;

		public bool OnlyOneCharacter
		{
			get
			{
				return m_numCharsThisLane == 1;
			}
			set
			{
			}
		}

		public bool Slot0_Active
		{
			get
			{
				return m_infoBlocks[0].m_active;
			}
			set
			{
			}
		}

		public float Slot0_ScoreBonus
		{
			get
			{
				return m_infoBlocks[0].m_scoreBonus;
			}
			set
			{
			}
		}

		public string Slot0_ScoreBonusAsPercentageString
		{
			get
			{
				return string.Format("+{0}%", (m_infoBlocks[0].m_scoreBonus - 1f) * 100f);
			}
			set
			{
			}
		}

		public Color Slot0_GradientStart
		{
			get
			{
				return m_infoBlocks[0].m_gradientStart;
			}
			set
			{
			}
		}

		public Color Slot0_GradientEnd
		{
			get
			{
				return m_infoBlocks[0].m_gradientEnd;
			}
			set
			{
			}
		}

		public bool Slot1_Active
		{
			get
			{
				return m_infoBlocks[1].m_active;
			}
			set
			{
			}
		}

		public float Slot1_ScoreBonus
		{
			get
			{
				return m_infoBlocks[1].m_scoreBonus;
			}
			set
			{
			}
		}

		public string Slot1_ScoreBonusAsPercentageString
		{
			get
			{
				return string.Format("+{0}%", (m_infoBlocks[1].m_scoreBonus - 1f) * 100f);
			}
			set
			{
			}
		}

		public Color Slot1_GradientStart
		{
			get
			{
				return m_infoBlocks[1].m_gradientStart;
			}
			set
			{
			}
		}

		public Color Slot1_GradientEnd
		{
			get
			{
				return m_infoBlocks[1].m_gradientEnd;
			}
			set
			{
			}
		}

		public bool Slot2_Active
		{
			get
			{
				return m_infoBlocks[2].m_active;
			}
			set
			{
			}
		}

		public float Slot2_ScoreBonus
		{
			get
			{
				return m_infoBlocks[2].m_scoreBonus;
			}
			set
			{
			}
		}

		public string Slot2_ScoreBonusAsPercentageString
		{
			get
			{
				return string.Format("+{0}%", (m_infoBlocks[2].m_scoreBonus - 1f) * 100f);
			}
			set
			{
			}
		}

		public Color Slot2_GradientStart
		{
			get
			{
				return m_infoBlocks[2].m_gradientStart;
			}
			set
			{
			}
		}

		public Color Slot2_GradientEnd
		{
			get
			{
				return m_infoBlocks[2].m_gradientEnd;
			}
			set
			{
			}
		}

		public void GatherInfoForBlocks()
		{
			m_numCharsThisLane = 0;
			for (int i = 0; i < m_infoBlocks.Length; i++)
			{
				m_infoBlocks[i].m_active = false;
				m_infoBlocks[i].m_scoreBonus = 0f;
				CharacterDefines.Type characterType = MonoSingleton<Team>.Instance.GetCharacterType(i);
				if (characterType != CharacterDefines.Type.None && MonoSingleton<CharacterAbilityLevels>.Instance != null && MonoSingleton<CharacterAbilityLevels>.Instance.ThisCriteriaAffectsScore(characterType, m_criteriaLane))
				{
					float upgradableMultiplier = MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableMultiplier(characterType, m_criteriaLane);
					if (upgradableMultiplier != 0f)
					{
						m_numCharsThisLane++;
						m_infoBlocks[i].m_active = true;
						m_infoBlocks[i].m_scoreBonus = upgradableMultiplier;
						m_infoBlocks[i].m_gradientStart = MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(characterType).GradientStart;
						m_infoBlocks[i].m_gradientEnd = MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(characterType).GradientEnd;
					}
				}
			}
		}
	}
}
