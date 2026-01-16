using SonicDash.Constants;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleAMYLockButtonHandler : MonoBehaviour
	{
		private const CharacterDefines.Type charType = CharacterDefines.Type.Amy;

		[DefaultPropertyValue("UNLOCK AMY")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			if (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Amy))
			{
				MonoSingleton<CharacterUnLocks>.Instance.Lock(CharacterDefines.Type.Amy);
			}
			else
			{
				MonoSingleton<CharacterUnLocks>.Instance.UnLock(CharacterDefines.Type.Amy);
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
			ButtonText = ((!MonoSingleton<CharacterUnLocks>.Instance || !MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Amy)) ? "UNLOCK AMY" : "LOCK AMY");
		}
	}
}
