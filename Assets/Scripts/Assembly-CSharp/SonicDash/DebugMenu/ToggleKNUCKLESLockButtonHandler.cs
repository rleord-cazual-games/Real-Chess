using SonicDash.Constants;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleKNUCKLESLockButtonHandler : MonoBehaviour
	{
		private const CharacterDefines.Type charType = CharacterDefines.Type.Knuckles;

		[DefaultPropertyValue("UNLOCK KNUCKLES - for FREE!!!")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			if (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Knuckles))
			{
				MonoSingleton<CharacterUnLocks>.Instance.Lock(CharacterDefines.Type.Knuckles);
			}
			else
			{
				MonoSingleton<CharacterUnLocks>.Instance.UnLock(CharacterDefines.Type.Knuckles);
			}
			UpdateButtonText();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Toggle);
			RedoButtonText();
		}

		public void RedoButtonText()
		{
			ButtonText = ((!MonoSingleton<CharacterUnLocks>.Instance || !MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Knuckles)) ? "UNLOCK KNUCKLES - for FREE!!!" : "LOCK KNUCKLES");
		}

		public void UpdateButtonText()
		{
			RedoButtonText();
			ToggleKNUCKLESPurchaseButtonHandler toggleKNUCKLESPurchaseButtonHandler = Object.FindObjectOfType<ToggleKNUCKLESPurchaseButtonHandler>();
			toggleKNUCKLESPurchaseButtonHandler.RedoButtonText();
		}
	}
}
