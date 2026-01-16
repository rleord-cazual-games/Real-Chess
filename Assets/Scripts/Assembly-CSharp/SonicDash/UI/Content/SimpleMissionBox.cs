using SonicDash.Missions;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class SimpleMissionBox : MonoBehaviour
	{
		private int m_progress = -1;

		private const string progressString = "{0}%";

		[SerializeField]
		private Image m_progressBar;

		[SerializeField]
		private Text m_progressPercent;

		[SerializeField]
		private Text m_description;

		[SerializeField]
		private bool m_IsChainA = true;

		[SerializeField]
		private bool m_refreshInUpdate;

		private Mission m_mission;

		private void OnEnable()
		{
			Refresh(true);
		}

		private void Update()
		{
			if (m_refreshInUpdate)
			{
				Refresh(false);
			}
		}

		public void Refresh(bool fullRefresh)
		{
			m_mission = MonoSingleton<MissionManager>.Instance.GetCurrentMission(m_IsChainA);
			if (m_mission != null)
			{
				base.gameObject.SetActive(true);
				if (fullRefresh)
				{
					m_mission.GetProgressFromPlayerState();
				}
				float num = m_mission.CalculateProgressFactor();
				int num2 = Mathf.RoundToInt(Mathf.Clamp01(num) * 100f);
				if (num2 != m_progress || fullRefresh)
				{
					if (m_progressBar != null)
					{
						m_progressBar.fillAmount = num;
					}
					if (m_progressPercent != null)
					{
						m_progressPercent.text = string.Format("{0}%", num2);
					}
					m_progress = num2;
				}
				if (m_description != null && fullRefresh)
				{
					m_description.text = m_mission.Description;
				}
			}
			else
			{
				base.gameObject.SetActive(false);
			}
		}
	}
}
