using Hardlight;
using SonicDash.Events;
using SonicDash.FTUE;
using SonicDash.Missions;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class PauseScreenContent : MonoBehaviour
	{
		[SerializeField]
		private ConfirmationButton m_quitConfirmation;

		[SerializeField]
		private GameObject m_event;

		[SerializeField]
		private GameObject m_mission;

		[SerializeField]
		private GameObject m_settings;

		[SerializeField]
		private GameObject m_eventsButton;

		[SerializeField]
		private GameObject m_missionsButton;

		[SerializeField]
		private GameObject m_settingsButton;

		[SerializeField]
		private GameObject m_quitButton;

		[SerializeField]
		private Toggle m_musicToggleOn;

		[SerializeField]
		private Toggle m_sfxToggleOn;

		[SerializeField]
		public bool m_bannerHidden;

		private bool m_showingEvent;

		public void Enable()
		{
			m_showingEvent = false;
			if (m_event != null)
			{
				if (MonoSingleton<EventsController>.Instance != null && MonoSingleton<EventsController>.Instance.HasEnrolledEvent())
				{
					m_showingEvent = true;
				}
				m_event.SetActive(m_showingEvent);
			}
			if (m_eventsButton != null)
			{
				m_eventsButton.SetActive(false);
			}
			if ((bool)m_quitConfirmation)
			{
				m_quitConfirmation.m_confirmRequired = m_showingEvent;
			}
			if (m_mission != null)
			{
				MissionBox[] componentsInChildren = m_mission.GetComponentsInChildren<MissionBox>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].Refresh(true);
				}
				if (!m_showingEvent)
				{
					m_mission.SetActive(true);
				}
				else
				{
					m_mission.SetActive(false);
				}
			}
			if (m_missionsButton != null)
			{
				m_missionsButton.SetActive(false);
			}
			if (m_settings != null)
			{
				m_settings.SetActive(false);
			}
			if (m_settingsButton != null)
			{
				m_settingsButton.SetActive(true);
			}
			if (m_quitButton != null)
			{
				m_quitButton.SetActive(MonoSingleton<PauseSystem>.Instance.ShowQuitButton);
			}
			if (m_musicToggleOn != null)
			{
				m_musicToggleOn.isOn = MonoSingleton<GlobalSettings>.Instance.MusicVolume > 0f;
			}
			if (m_sfxToggleOn != null)
			{
				m_sfxToggleOn.isOn = MonoSingleton<GlobalSettings>.Instance.SfxVolume > 0f;
			}
			MonoSingleton<MissionManager>.Instance.StoreCompletedMissionProgress(null);
			if (!Ads.IsPlayerPurchaseMade)
			{
				m_bannerHidden = false;
				Ads.DisplayBanner(false, true);
			}
			else
			{
				m_bannerHidden = true;
			}
		}

		public void HidePauseMenu()
		{
			if (!m_bannerHidden)
			{
				Ads.CloseBanner(true);
			}
		}

		public void SettingsPressed()
		{
			if (m_settingsButton != null)
			{
				m_settingsButton.SetActive(false);
			}
			if (m_settings != null)
			{
				m_settings.SetActive(true);
			}
			if (m_showingEvent)
			{
				if (m_eventsButton != null)
				{
					m_eventsButton.SetActive(true);
				}
				if (m_event != null)
				{
					m_event.SetActive(false);
				}
			}
			else
			{
				if (m_missionsButton != null)
				{
					m_missionsButton.SetActive(true);
				}
				if (m_mission != null)
				{
					m_mission.SetActive(false);
				}
			}
		}

		public void MissionsPressed()
		{
			if (m_missionsButton != null)
			{
				m_missionsButton.SetActive(false);
			}
			if (m_mission != null)
			{
				m_mission.SetActive(true);
			}
			if (m_settingsButton != null)
			{
				m_settingsButton.SetActive(true);
			}
			if (m_settings != null)
			{
				m_settings.SetActive(false);
			}
		}

		public void EventsPressed()
		{
			if (m_eventsButton != null)
			{
				m_eventsButton.SetActive(false);
			}
			if (m_event != null)
			{
				m_event.SetActive(true);
			}
			if (m_settingsButton != null)
			{
				m_settingsButton.SetActive(true);
			}
			if (m_settings != null)
			{
				m_settings.SetActive(false);
			}
		}

		public void ToggleMusicVolume()
		{
			if (MonoSingleton<GlobalSettings>.Instance != null && m_musicToggleOn != null)
			{
				if (m_musicToggleOn.isOn)
				{
					MonoSingleton<GlobalSettings>.Instance.ChangeMusicVolume(1f);
				}
				else
				{
					MonoSingleton<GlobalSettings>.Instance.ChangeMusicVolume(0f);
				}
			}
		}

		public void ToggleSfxVolume()
		{
			if (MonoSingleton<GlobalSettings>.Instance != null && m_sfxToggleOn != null)
			{
				if (m_sfxToggleOn.isOn)
				{
					MonoSingleton<GlobalSettings>.Instance.ChangeSfxVolume(1f);
				}
				else
				{
					MonoSingleton<GlobalSettings>.Instance.ChangeSfxVolume(0f);
				}
			}
		}

		public void ReplayTutorial()
		{
			MonoSingleton<FTUEManager>.Instance.ReplayTutorial();
		}
	}
}
