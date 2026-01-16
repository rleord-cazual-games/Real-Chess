using System;
using System.Collections;
using SonicDash.FTUE;
using SonicDash.Missions;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class IngameMission : MonoBehaviour
	{
		[Serializable]
		public class MissionDetails
		{
			[SerializeField]
			public GameObject m_mission;

			[SerializeField]
			public AnimationClip m_startAnim;

			[SerializeField]
			public AnimationClip m_leaveAnim;
		}

		[SerializeField]
		public MissionDetails m_singleMission;

		[SerializeField]
		public MissionDetails m_leftMission;

		[SerializeField]
		public MissionDetails m_rightMission;

		[SerializeField]
		public MissionDetails m_redStarRings;

		[SerializeField]
		private float m_timeBetweenPanels = 1f;

		[SerializeField]
		private float m_timePanelsOnScreen = 3f;

		private bool m_showMissions;

		private int m_activeMissions;

		[SerializeField]
		private bool m_showRSRRemaining = true;

		private bool m_closing;

		public void ShowMissions()
		{
			m_showMissions = true;
			m_closing = false;
			m_activeMissions = 0;
			MissionDetails missionDetails = m_singleMission;
			MissionDetails missionDetails2 = m_leftMission;
			MissionDetails missionDetails3 = m_rightMission;
			if (MonoSingleton<MissionManager>.Instance.GetCurrentMission(true) == null)
			{
				missionDetails2 = null;
			}
			if (MonoSingleton<MissionManager>.Instance.GetCurrentMission(false) == null)
			{
				missionDetails3 = null;
			}
			if (missionDetails2 != null && missionDetails3 != null)
			{
				missionDetails = null;
			}
			if (missionDetails2 == null && missionDetails3 == null && missionDetails == null)
			{
				return;
			}
			if (missionDetails != null)
			{
				StartCoroutine(ShowMission(missionDetails, null));
				StartCoroutine(HideMission(missionDetails, null));
				if (m_showRSRRemaining)
				{
					Invoke("ActivateRedStarRingsOverlay", m_timeBetweenPanels);
				}
			}
			else
			{
				if (UnityEngine.Random.value < 0.5f || missionDetails3 == null)
				{
					StartCoroutine(ShowMission(missionDetails2, missionDetails3));
					StartCoroutine(HideMission(missionDetails2, missionDetails3));
				}
				else
				{
					StartCoroutine(ShowMission(missionDetails3, missionDetails2));
					StartCoroutine(HideMission(missionDetails3, missionDetails2));
				}
				if (m_showRSRRemaining)
				{
					Invoke("ActivateRedStarRingsOverlay", m_timeBetweenPanels * 0.5f);
				}
			}
			if (m_showRSRRemaining && m_redStarRings != null)
			{
				StartCoroutine(HideMission(m_redStarRings, null));
			}
			if (m_activeMissions == 0 && !m_closing)
			{
				Invoke("ActivateFriendScoreOverlay", 1f);
			}
		}

		public void Close()
		{
			m_closing = true;
		}

		private void ActivateFriendScoreOverlay()
		{
			if (MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(FTUEManager.Phase.FTUE_Run_With_Second_Character))
			{
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_friend_score);
			}
		}

		private void ActivateRedStarRingsOverlay()
		{
			if (m_redStarRings != null)
			{
				StartCoroutine(ShowMission(m_redStarRings, null));
			}
		}

		public void HideMissions()
		{
			m_showMissions = false;
			if (m_singleMission != null)
			{
				m_singleMission.m_mission.SetActive(false);
			}
			if (m_leftMission != null)
			{
				m_leftMission.m_mission.SetActive(false);
			}
			if (m_rightMission != null)
			{
				m_rightMission.m_mission.SetActive(false);
			}
			if (m_redStarRings != null)
			{
				m_redStarRings.m_mission.SetActive(false);
			}
		}

		public IEnumerator ShowMission(MissionDetails mission, MissionDetails nextMission)
		{
			if (!m_showMissions)
			{
				yield break;
			}
			if (mission != null)
			{
				mission.m_mission.SetActive(true);
				if (mission.m_startAnim != null)
				{
					MissionBox component = mission.m_mission.GetComponent<MissionBox>();
					if (component != null)
					{
						component.Refresh(true);
					}
					Animator component2 = mission.m_mission.GetComponent<Animator>();
					component2.Play(mission.m_startAnim.name, 0, 0f);
					m_activeMissions++;
				}
			}
			if (nextMission != null)
			{
				yield return new WaitForSeconds(m_timeBetweenPanels);
				StartCoroutine(ShowMission(nextMission, null));
			}
		}

		public IEnumerator HideMission(MissionDetails mission, MissionDetails nextMission)
		{
			if (nextMission != null)
			{
				StartCoroutine(HideMission(nextMission, null));
			}
			if (mission != null)
			{
				if (m_showMissions)
				{
					yield return new WaitForSeconds(m_timePanelsOnScreen);
					if (mission.m_leaveAnim != null)
					{
						Animator missionAnimator = mission.m_mission.GetComponent<Animator>();
						missionAnimator.Play(mission.m_leaveAnim.name, 0, 0f);
						float length = mission.m_leaveAnim.length;
						yield return new WaitForSeconds(length);
						m_activeMissions--;
					}
				}
				mission.m_mission.SetActive(false);
			}
			if (m_activeMissions == 0 && !m_closing)
			{
				Invoke("ActivateFriendScoreOverlay", 1f);
			}
		}
	}
}
