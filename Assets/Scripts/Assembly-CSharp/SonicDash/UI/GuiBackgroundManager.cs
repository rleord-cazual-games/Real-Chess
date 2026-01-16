using UnityEngine;

namespace SonicDash.UI
{
	public class GuiBackgroundManager : MonoSingleton<GuiBackgroundManager>
	{
		[SerializeField]
		private GameObject m_defaultBackground;

		[SerializeField]
		private GameObject m_darkbackground;

		private void Start()
		{
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("EndRunning", this);
		}

		private void Event_StartRunning()
		{
			if (m_darkbackground != null)
			{
				m_darkbackground.SetActive(false);
			}
			if (m_defaultBackground != null)
			{
				m_defaultBackground.SetActive(false);
			}
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			SetUIBackgroundToDefault();
		}

		public void SetUIBackgroundToDefault()
		{
			if (m_darkbackground != null)
			{
				m_darkbackground.SetActive(false);
			}
			if (m_defaultBackground != null)
			{
				m_defaultBackground.SetActive(true);
			}
		}

		public void SetUIBackgroundToDark()
		{
			if (m_darkbackground != null)
			{
				m_darkbackground.SetActive(true);
			}
			if (m_defaultBackground != null)
			{
				m_defaultBackground.SetActive(false);
			}
		}
	}
}
