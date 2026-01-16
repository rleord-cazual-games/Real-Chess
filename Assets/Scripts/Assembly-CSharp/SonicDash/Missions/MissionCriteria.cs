using System;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Gameplay;
using SonicDash.Player;
using UnityEngine;

namespace SonicDash.Missions
{
	[Serializable]
	public class MissionCriteria : IComparable<MissionCriteria>
	{
		public enum CriteriaType
		{
			CriteriaDistance = 0,
			CriteriaCollectRings = 1,
			CriteriaBankRings = 2,
			CriteriaScore = 3,
			CriteriaDestroyEnemy = 4,
			CriteriaDestroyBee = 5,
			CriteriaDestroyCrab = 6,
			CriteriaDestroyMotoBug = 7,
			CriteriaUseDash = 8,
			CriteriaDashDistance = 9,
			CriteriaUseRevive = 10,
			CriteriaChangeLanes = 11,
			CriteriaSwapCharacters = 12,
			CriteriaUseSprite = 13,
			CriteriaUseConsumableSprite = 14,
			CriteriaUseDurableSprite = 15,
			CriteriaJump = 16,
			CriteriaJumpObstacle = 17,
			CriteriaJumpEnemy = 18,
			CriteriaRoll = 19,
			CriteriaRollDistance = 20,
			CriteriaDropRings = 21,
			CriteriaUsedSpring = 22,
			CriteriaCollectOrbs = 23,
			CriteriaUsedPowerup = 24,
			CriteriaUsedDashpad = 25,
			CriteriaEnteredHoop = 26,
			CriteriaComboLength = 27,
			CriteriaUseEnerbeam = 28,
			CriteriaEnerbeamDistance = 29,
			CriteriaRailDistance = 30,
			CriteriaNearMiss = 31,
			CriteriaSmashObjectsDuringDash = 32,
			CriteriaUseMagnet = 33,
			CriteriaUseX2Multiplier = 34,
			CriteriaUseShield = 35,
			CriteriaCollectRingsWithMagnet = 36,
			CriteriaAvoidDamageDistance = 37,
			CriteriaUseEvolvedSprite = 38,
			CriteriaAccumulateCombo = 39,
			CriteriaDestroyMines = 40,
			CriteriaCharacterLevel = 41,
			CriteriaHitEggman = 42
		}

		[SerializeField]
		private string m_key;

		[SerializeField]
		private Sprite m_image;

		[SerializeField]
		private LanguageStringIdentifier m_infoText;

		[SerializeField]
		private LanguageStringIdentifier m_goalText;

		[SerializeField]
		private CriteriaType m_type;

		[SerializeField]
		private PlayerStats.Stat m_playerStat = PlayerStats.Stat.DistanceRun_Run;

		[SerializeField]
		private bool m_usePlayerStat = true;

		public string Key
		{
			get
			{
				return m_key;
			}
			set
			{
				m_key = value;
			}
		}

		public string InfoText
		{
			get
			{
				return (!(HLLanguage.Strings != null)) ? null : HLLanguage.Strings.GetString(m_infoText);
			}
		}

		public string GoalText
		{
			get
			{
				return (!(HLLanguage.Strings != null)) ? null : HLLanguage.Strings.GetString(m_goalText);
			}
		}

		public Sprite Image
		{
			get
			{
				return m_image;
			}
			set
			{
				m_image = value;
			}
		}

		public LanguageStringIdentifier InfoStringId
		{
			get
			{
				return m_infoText;
			}
			set
			{
				m_infoText = value;
			}
		}

		public LanguageStringIdentifier GoalStringId
		{
			get
			{
				return m_goalText;
			}
			set
			{
				m_goalText = value;
			}
		}

		public CriteriaType Type
		{
			get
			{
				return m_type;
			}
			set
			{
				m_type = value;
			}
		}

		public PlayerStats.Stat PlayerStat
		{
			get
			{
				return m_playerStat;
			}
			set
			{
				m_playerStat = value;
			}
		}

		public bool UsePlayerStat
		{
			get
			{
				return m_usePlayerStat;
			}
			set
			{
				m_usePlayerStat = value;
			}
		}

		public MissionCriteria(string keyValue)
		{
			m_key = keyValue;
		}

		public int CompareTo(MissionCriteria compare)
		{
			return m_key.CompareTo(compare.m_key);
		}

		public long GetProgress()
		{
			if (m_usePlayerStat)
			{
				return MonoSingleton<PlayerStats>.Instance.GetStat(m_playerStat);
			}
			switch (m_type)
			{
			case CriteriaType.CriteriaScore:
				return MonoSingleton<Scoring>.Instance.GetTotalScore();
			case CriteriaType.CriteriaComboLength:
				return MonoSingleton<Combo>.Instance.MaxComboAmountThisRun;
			case CriteriaType.CriteriaCharacterLevel:
				if (PlayerState.Instance != null && MonoSingleton<Team>.Instance != null && MonoSingleton<Team>.Instance.CurrentCharacter != null)
				{
					CharacterDefines.Type characterType = MonoSingleton<Team>.Instance.CurrentCharacter.GetCharacterType();
					return PlayerState.Instance.GetCharacterState(characterType).UpgradableLevel + 1;
				}
				return 0L;
			default:
				return 0L;
			}
		}

		public long GetStartingProgress()
		{
			switch (m_type)
			{
			case CriteriaType.CriteriaScore:
				return 0L;
			case CriteriaType.CriteriaComboLength:
				return 0L;
			case CriteriaType.CriteriaCharacterLevel:
				return 0L;
			default:
				return GetProgress();
			}
		}

		public bool IsPeakCriteria()
		{
			CriteriaType type = m_type;
			if (type == CriteriaType.CriteriaComboLength)
			{
				return true;
			}
			return false;
		}
	}
}
