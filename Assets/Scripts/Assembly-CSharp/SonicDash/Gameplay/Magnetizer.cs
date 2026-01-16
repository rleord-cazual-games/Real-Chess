using System;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Objects;
using SonicDash.Player;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class Magnetizer : MonoSingleton<Magnetizer>
	{
		public enum MagneticObject
		{
			Rings = 0,
			All = 1
		}

		[Serializable]
		public class MagnetizerCharacterSetup
		{
			public bool m_enabled = true;

			public CharacterDefines.Type m_character;

			public MagneticObject m_magneticObjects;

			public float m_atractionTimeToReachCharacter = 0.5f;

			public float m_atractionDistance = 15f;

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

			private bool m_active { get; set; }
		}

		[SerializeField]
		private float m_magnetDistance = 15f;

		[SerializeField]
		private float m_magnetTimeToReach = 0.5f;

		[SerializeField]
		private MagnetizerCharacterSetup[] m_characterSetups;

		private bool m_activeAsPowerup;

		private MagneticObject m_magnetizerMagneticObjects;

		public float GetAttractionTime(CharacterDefines.Type characterType)
		{
			int charID = -1;
			if (GetCurrentCharacterSetupID(ref charID))
			{
				return m_characterSetups[charID].m_atractionTimeToReachCharacter;
			}
			return 1f;
		}

		public void UpdateStrings(HLLanguageStrings languageStrings)
		{
			for (int i = 0; i < m_characterSetups.Length; i++)
			{
				LanguageStringIdentifier stringID = (LanguageStringIdentifier)Enum.Parse(typeof(LanguageStringIdentifier), m_characterSetups[i].m_abilityNameStringID);
				m_characterSetups[i].m_abilityName = languageStrings.GetString(stringID);
			}
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("EndRunning", this);
			HLEventDispatch.RegisterInterest("OnDashActivated", this);
			HLEventDispatch.RegisterInterest("OnDashEnded", this);
			HLEventDispatch.RegisterInterest("EnterTunnel", this);
			HLEventDispatch.RegisterInterest("ExitTunnel", this);
			HLEventDispatch.RegisterInterest("OnMagnetActivated", this);
			HLEventDispatch.RegisterInterest("OnMagnetEnded", this);
			HLEventDispatch.RegisterInterest("OnRevive", this);
		}

		private void Update()
		{
			if (!(MonoSingleton<Team>.Instance == null))
			{
				if (m_activeAsPowerup)
				{
					LightWeightRingStreak.MagnetizeRingsAtDistanceFromCharacter(MonoSingleton<Team>.Instance.CurrentCharacter.CurrentPosition, m_magnetDistance, m_magnetTimeToReach, m_magnetizerMagneticObjects);
				}
				int charID = -1;
				if (GetCurrentCharacterSetupID(ref charID) && m_characterSetups[charID].Active)
				{
					LightWeightRingStreak.MagnetizeRingsAtDistanceFromCharacter(MonoSingleton<Team>.Instance.CurrentCharacter.CurrentPosition, m_characterSetups[charID].m_atractionDistance, m_characterSetups[charID].m_atractionTimeToReachCharacter, m_characterSetups[charID].m_magneticObjects);
				}
			}
		}

		private bool GetCurrentCharacterSetupID(ref int charID)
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
			m_activeAsPowerup = false;
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			int charID = -1;
			if (GetCurrentCharacterSetupID(ref charID))
			{
				m_characterSetups[charID].Active = false;
			}
			m_activeAsPowerup = false;
		}

		private void Event_OnRevive()
		{
			Event_EndRunning(null, string.Empty);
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

		private void Event_EnterTunnel()
		{
			if (MonoSingleton<Dashing>.Instance.IsDashing)
			{
				Event_OnDashEnded();
			}
		}

		private void Event_ExitTunnel()
		{
			if (MonoSingleton<Dashing>.Instance.IsDashing)
			{
				Event_OnDashActivated();
			}
		}

		private void Event_OnMagnetActivated(MagneticObject magnetType)
		{
			m_activeAsPowerup = true;
			m_magnetizerMagneticObjects = magnetType;
		}

		private void Event_OnMagnetEnded()
		{
			m_activeAsPowerup = false;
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
