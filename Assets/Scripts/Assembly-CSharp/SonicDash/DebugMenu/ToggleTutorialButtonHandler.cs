using SonicDash.FTUE;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleTutorialButtonHandler : MonoBehaviour
	{
		[DefaultPropertyValue("Reset Tutorials")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			UpdateButtonText();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Toggle);
			UpdateButtonText();
		}

		private void UpdateButtonText()
		{
			ButtonText = ((!MonoSingleton<FTUEManager>.Instance || !MonoSingleton<FTUEManager>.Instance.GameplayTutorialInProgress) ? "Reset Tutorials" : "Complete Tutorials");
		}
	}
}
