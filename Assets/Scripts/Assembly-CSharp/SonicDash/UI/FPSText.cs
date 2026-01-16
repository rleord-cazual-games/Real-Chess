using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class FPSText : MonoBehaviour
	{
		public float updateInterval = 0.5f;

		private float m_accum;

		private int m_frames;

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
			m_timeleft -= Time.deltaTime;
			m_accum += Time.timeScale / Time.deltaTime;
			m_frames++;
			if ((double)m_timeleft <= 0.0)
			{
				float num = m_accum / (float)m_frames;
				string text = string.Format("{0:F2} FPS", num);
				m_text.text = text;
				if (num < 30f)
				{
					m_text.color = Color.yellow;
				}
				else if (num < 10f)
				{
					m_text.color = Color.red;
				}
				else
				{
					m_text.color = Color.white;
				}
				m_timeleft = updateInterval;
				m_accum = 0f;
				m_frames = 0;
			}
		}
	}
}
