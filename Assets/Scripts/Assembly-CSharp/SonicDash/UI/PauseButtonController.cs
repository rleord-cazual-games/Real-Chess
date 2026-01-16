using UnityEngine;

namespace SonicDash.UI
{
	public class PauseButtonController : MonoBehaviour
	{
		private static PauseButton[] hiddenPauseButtons = new PauseButton[0];

		public void HidePauseButtons()
		{
			hiddenPauseButtons = Object.FindObjectsOfType<PauseButton>();
			for (int i = 0; i < hiddenPauseButtons.Length; i++)
			{
				hiddenPauseButtons[i].gameObject.SetActive(false);
			}
		}

		public void ShowPauseButtons()
		{
			for (int i = 0; i < hiddenPauseButtons.Length; i++)
			{
				hiddenPauseButtons[i].gameObject.SetActive(true);
			}
		}
	}
}
