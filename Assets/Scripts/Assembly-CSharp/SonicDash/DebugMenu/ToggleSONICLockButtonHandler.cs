using SonicDash.Constants;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleSONICLockButtonHandler : MonoBehaviour
	{
		private const CharacterDefines.Type charType = CharacterDefines.Type.Sonic;

		[DefaultPropertyValue("UNLOCK SONIC")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			if (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Sonic))
			{
				MonoSingleton<CharacterUnLocks>.Instance.Lock(CharacterDefines.Type.Sonic);
			}
			else
			{
				MonoSingleton<CharacterUnLocks>.Instance.UnLock(CharacterDefines.Type.Sonic);
			}
			UpdateButtonText();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Toggle);
			UpdateButtonText();
		}

		private void UpdateButtonText()
		{
			ButtonText = ((!MonoSingleton<CharacterUnLocks>.Instance || !MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Sonic)) ? "UNLOCK SONIC" : "LOCK SONIC");
		}
	}
}
