using SonicDash.UI;
using UnityEngine;

namespace SonicDash.DebugMenu
{
	public class ToggleTestEnerbeam : MonoBehaviour
	{
		[SerializeField]
		private PropertyReference m_buttonText;

		[SerializeField]
		public bool m_debugInvincible;

		public void Toggle()
		{
			if ((bool)MonoSingleton<PowerUpManager>.Instance)
			{
				UpdateButtonText();
			}
		}

		private void UpdateButtonText()
		{
			if (m_buttonText == null)
			{
			}
		}
	}
}
