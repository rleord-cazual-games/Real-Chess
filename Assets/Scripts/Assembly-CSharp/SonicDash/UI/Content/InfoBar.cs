using System;
using SonicDash.Missions;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class InfoBar : MonoSingleton<InfoBar>
	{
		[Serializable]
		public class TransitionAnimation
		{
			public GameObject m_object;

			public AnimationClip m_infoBarOnAnim;

			public AnimationClip m_infoBarOffAnim;

			public bool m_showAtStartOfRun;
		}

		[SerializeField]
		private float m_infoBarDisplayTime = 5f;

		[SerializeField]
		private Text m_missionNameText;

		[SerializeField]
		private TransitionAnimation[] m_animList;

		private float m_timer;

		private void Start()
		{
			HLEventDispatch.RegisterInterest("ShowMissionCompleted", this);
			HLEventDispatch.RegisterInterest("ShowEventCompleted", this);
		}

		private void Update()
		{
			if (m_timer > 0f)
			{
				m_timer -= Time.deltaTime;
				if (m_timer <= 0f)
				{
					HideMissionInfoBar();
				}
			}
		}

		public void ShowAtStartOfRun()
		{
			for (int i = 0; i < m_animList.Length; i++)
			{
				if (m_animList[i].m_object != null)
				{
					m_animList[i].m_object.SetActive(m_animList[i].m_showAtStartOfRun);
				}
			}
			HideMissionInfoBar();
		}

		private void ShowMissionInfoBar(string name)
		{
			m_timer = m_infoBarDisplayTime;
			for (int i = 0; i < m_animList.Length; i++)
			{
				if (m_animList[i].m_object != null)
				{
					m_animList[i].m_object.SetActive(true);
					Animator component = m_animList[i].m_object.GetComponent<Animator>();
					if (component != null && m_animList[i].m_infoBarOnAnim != null)
					{
						component.Play(m_animList[i].m_infoBarOnAnim.name);
					}
				}
			}
			if (m_missionNameText.text != null)
			{
				m_missionNameText.text = name;
			}
		}

		private void HideMissionInfoBar()
		{
			m_timer = 0f;
			for (int i = 0; i < m_animList.Length; i++)
			{
				if (m_animList[i].m_object != null)
				{
					Animator component = m_animList[i].m_object.GetComponent<Animator>();
					if (component != null && m_animList[i].m_infoBarOffAnim != null)
					{
						component.Play(m_animList[i].m_infoBarOffAnim.name, -1, 0f);
					}
				}
			}
		}

		private void Event_ShowMissionCompleted(Mission mission)
		{
			ShowMissionInfoBar(mission.Description);
		}

		private void Event_ShowEventCompleted(string displayText)
		{
			ShowMissionInfoBar(displayText);
		}
	}
}
