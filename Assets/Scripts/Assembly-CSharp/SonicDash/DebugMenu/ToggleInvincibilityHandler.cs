using SonicDash.Player;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleInvincibilityHandler : MonoBehaviour
	{
		[DefaultPropertyValue("Invincibility: OFF")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			MonoSingleton<CharacterDefaultParameters>.Instance.m_characterParameters.m_debugInvincible = !MonoSingleton<CharacterDefaultParameters>.Instance.m_characterParameters.m_debugInvincible;
			UpdateButtonText();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Toggle);
			RedoButtonText();
		}

		public void RedoButtonText()
		{
			if (MonoSingleton<CharacterDefaultParameters>.Instance.m_characterParameters.m_debugInvincible)
			{
				ButtonText = "Invincibility: ON";
			}
			else
			{
				ButtonText = "Invincibility: OFF";
			}
		}

		public void UpdateButtonText()
		{
			RedoButtonText();
		}
	}
}
