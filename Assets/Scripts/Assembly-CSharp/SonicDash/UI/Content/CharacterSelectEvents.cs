using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class CharacterSelectEvents : MonoBehaviour
	{
		private CharacterSelectPage.SelectMode m_selectedMode = CharacterSelectPage.SelectMode.CharacterCentre;

		[SerializeField]
		private UnityEvent m_OnEnableLeft = new UnityEvent();

		[SerializeField]
		private UnityEvent m_OnEnableCentre = new UnityEvent();

		[SerializeField]
		private UnityEvent m_OnEnableRight = new UnityEvent();

		private bool m_enabled;

		protected void OnEnable()
		{
			m_selectedMode = CharacterSelectPage.ScreenSelectMode;
		}

		public void FireEvents()
		{
			m_enabled = true;
		}

		private void LateUpdate()
		{
			if (m_enabled)
			{
				if (m_selectedMode == CharacterSelectPage.SelectMode.CharacterLeft)
				{
					m_OnEnableLeft.Invoke();
				}
				if (m_selectedMode == CharacterSelectPage.SelectMode.CharacterCentre)
				{
					m_OnEnableCentre.Invoke();
				}
				if (m_selectedMode == CharacterSelectPage.SelectMode.CharacterRight)
				{
					m_OnEnableRight.Invoke();
				}
				m_enabled = false;
			}
		}
	}
}
