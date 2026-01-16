using SonicDash.Track;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleResetDifficultyHelper : MonoBehaviour
	{
		[DefaultPropertyValue("Auto Play Resetting Difficulty: OFF")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			TracksManager.Instance.m_debugAutoRunResetDiffAndAutoSelectChar = !TracksManager.Instance.m_debugAutoRunResetDiffAndAutoSelectChar;
			UpdateButtonText();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Toggle);
			RedoButtonText();
		}

		public void RedoButtonText()
		{
			if (TracksManager.Instance.m_debugAutoRunResetDiffAndAutoSelectChar)
			{
				ButtonText = "Auto Play Resetting Difficulty: ON";
			}
			else
			{
				ButtonText = "Auto Play Resetting Difficulty: OFF";
			}
		}

		public void UpdateButtonText()
		{
			RedoButtonText();
		}
	}
}
