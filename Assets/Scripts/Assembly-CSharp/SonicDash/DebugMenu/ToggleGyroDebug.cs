using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleGyroDebug : MonoBehaviour
	{
		[DefaultPropertyValue("Gyro: Enabled")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			if (SystemInfo.supportsGyroscope)
			{
				Input.gyro.enabled = !Input.gyro.enabled;
			}
			UpdateButtonText();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Toggle);
			UpdateButtonText();
		}

		public void UpdateButtonText()
		{
			ButtonText = "Gyro: " + ((!Input.gyro.enabled) ? "Disabled" : "Enabled");
		}
	}
}
