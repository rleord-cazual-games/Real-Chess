using System;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Objects;
using SonicDash.Player;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class DashAttackController : MonoSingleton<DashAttackController>
	{
		[Serializable]
		public class DashAttackCharacterSetup
		{
			public bool m_enabled = true;

			public CharacterDefines.Type m_character;

			public float m_affectDistance = 15f;

			public int m_rings_per_enemy = 5;

			public int m_rings_per_obstacle = 5;

			private bool m_active;

			public string m_abilityNameStringID = string.Empty;

			public string m_abilityName = string.Empty;

			public bool Active
			{
				get
				{
					return m_active;
				}
				set
				{
					m_active = value;
				}
			}
		}

		[SerializeField]
		private DashAttackCharacterSetup[] m_characterSetups;

		public void Start()
		{
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("EndRunning", this);
			HLEventDispatch.RegisterInterest("OnDashActivated", this);
			HLEventDispatch.RegisterInterest("OnDashEnded", this);
		}

		public void UpdateStrings(HLLanguageStrings languageStrings)
		{
			for (int i = 0; i < m_characterSetups.Length; i++)
			{
				LanguageStringIdentifier stringID = (LanguageStringIdentifier)Enum.Parse(typeof(LanguageStringIdentifier), m_characterSetups[i].m_abilityNameStringID);
				m_characterSetups[i].m_abilityName = languageStrings.GetString(stringID);
			}
		}

		private void Update()
		{
			if (MonoSingleton<Team>.Instance == null)
			{
				return;
			}
			int charID = -1;
			if (GetCurrentCharacterSetupID(ref charID) && IsActiveForCharacter(charID))
			{
				int num = Enemy.KillOverDistance(MonoSingleton<Team>.Instance.CurrentCharacter.CurrentPosition, m_characterSetups[charID].m_affectDistance);
				AddEnemyScore(charID, num);
				if (num > 0)
				{
					MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.TriggerSmashModeKill();
				}
			}
		}

		public bool IsActiveForCharacter(int charID)
		{
			return m_characterSetups[charID].m_enabled && m_characterSetups[charID].Active;
		}

		public void AddEnemyScore(int charID, int numKilled)
		{
			MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.RingsCollected, numKilled * m_characterSetups[charID].m_rings_per_enemy);
		}

		public void AddObstacleScore(int charID, int numKilled)
		{
			MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.RingsCollected, numKilled * m_characterSetups[charID].m_rings_per_obstacle);
		}

		public bool GetCurrentCharacterSetupID(ref int charID)
		{
			for (int i = 0; i < m_characterSetups.Length; i++)
			{
				if (m_characterSetups[i].m_character == MonoSingleton<Team>.Instance.CurrentCharacterType)
				{
					charID = i;
					return true;
				}
			}
			return false;
		}

		private void Event_StartRunning()
		{
			int charID = -1;
			if (GetCurrentCharacterSetupID(ref charID))
			{
				m_characterSetups[charID].Active = false;
			}
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			int charID = -1;
			if (GetCurrentCharacterSetupID(ref charID))
			{
				m_characterSetups[charID].Active = false;
			}
		}

		private void Event_OnDashActivated()
		{
			int charID = -1;
			if (GetCurrentCharacterSetupID(ref charID))
			{
				if (m_characterSetups[charID].m_enabled)
				{
					m_characterSetups[charID].Active = true;
				}
				else
				{
					m_characterSetups[charID].Active = false;
				}
			}
		}

		private void Event_OnDashEnded()
		{
			int charID = -1;
			if (GetCurrentCharacterSetupID(ref charID))
			{
				m_characterSetups[charID].Active = false;
			}
		}

		public bool GetName(CharacterDefines.Type character, ref string name)
		{
			for (int i = 0; i < m_characterSetups.Length; i++)
			{
				if (m_characterSetups[i].m_character == character && m_characterSetups[i].m_enabled)
				{
					name = HLLanguage.Strings.GetString(m_characterSetups[i].m_abilityNameStringID);
					return true;
				}
			}
			return false;
		}
	}
}
