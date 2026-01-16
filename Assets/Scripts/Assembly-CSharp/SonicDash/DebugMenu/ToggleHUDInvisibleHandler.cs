using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleHUDInvisibleHandler : MonoBehaviour
	{
		[DefaultPropertyValue("HUD Invisible: OFF")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			UpdateButtonText();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Toggle);
			RedoButtonText();
		}

		public void RedoButtonText()
		{
		}

		public void UpdateButtonText()
		{
			RedoButtonText();
		}
	}
}
