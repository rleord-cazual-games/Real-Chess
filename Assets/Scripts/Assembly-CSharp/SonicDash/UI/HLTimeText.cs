using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class HLTimeText : MonoBehaviour
	{
		public float updateInterval = 1f;

		private float m_timeleft;

		private Text m_text;

		protected void Start()
		{
			m_text = GetComponent<Text>();
			if (!m_text)
			{
				base.enabled = false;
			}
			else
			{
				m_timeleft = updateInterval;
			}
		}

		protected void Update()
		{
			m_timeleft -= Time.unscaledDeltaTime;
			if ((double)m_timeleft <= 0.0)
			{
				HLTime.HLDateTime currentTime = HLTime.GetCurrentTime();
				string text = string.Format("HLTime: {0:MM/dd/yy H:mm:ss}", currentTime.CurrentTime);
				m_text.text = text;
				if (currentTime.IsTrustedTime)
				{
					m_text.color = Color.green;
				}
				else
				{
					m_text.color = Color.red;
				}
				m_timeleft = updateInterval;
			}
		}
	}
}
