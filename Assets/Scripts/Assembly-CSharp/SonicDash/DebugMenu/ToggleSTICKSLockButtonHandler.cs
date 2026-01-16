using SonicDash.Constants;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleSTICKSLockButtonHandler : MonoBehaviour
	{
		private const CharacterDefines.Type charType = CharacterDefines.Type.Sticks;

		[DefaultPropertyValue("UNLOCK STICKS")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			if (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Sticks))
			{
				MonoSingleton<CharacterUnLocks>.Instance.Lock(CharacterDefines.Type.Sticks);
			}
			else
			{
				MonoSingleton<CharacterUnLocks>.Instance.UnLock(CharacterDefines.Type.Sticks);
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
			ButtonText = ((!MonoSingleton<CharacterUnLocks>.Instance || !MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Sticks)) ? "UNLOCK STICKS" : "LOCK STICKS");
		}
	}
}
