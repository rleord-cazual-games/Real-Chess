using UnityEngine;

namespace SonicDash.UI
{
	[RequireComponent(typeof(GuiPage))]
	public class RequestBloomTransition : MonoBehaviour
	{
		private GuiPage m_page;

		[SerializeField]
		private float m_transitionTime = 0.25f;

		[SerializeField]
		private bool m_stopAtWhite = true;

		private GuiPage Page
		{
			get
			{
				if (m_page == null)
				{
					m_page = GetComponent<GuiPage>();
				}
				return m_page;
			}
		}

		public void RequestTransition()
		{
			if (Application.isPlaying)
			{
				float halfDuration = ((!(m_transitionTime > 0f)) ? Page.PageTransitionDelay : m_transitionTime);
				MonoSingleton<MenuBloomTransition>.Instance.StartTransition(halfDuration, m_stopAtWhite);
			}
		}

		public void FinishTransition()
		{
			if (Application.isPlaying)
			{
				MonoSingleton<MenuBloomTransition>.Instance.FinishTransition();
			}
		}
	}
}
