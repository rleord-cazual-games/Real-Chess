using SonicDash.Constants;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleTAILSLockButtonHandler : MonoBehaviour
	{
		private const CharacterDefines.Type charType = CharacterDefines.Type.Tails;

		[DefaultPropertyValue("UNLOCK TAILS - for FREE!!!")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			if (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Tails))
			{
				MonoSingleton<CharacterUnLocks>.Instance.Lock(CharacterDefines.Type.Tails);
			}
			else
			{
				MonoSingleton<CharacterUnLocks>.Instance.UnLock(CharacterDefines.Type.Tails);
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
			ButtonText = ((!MonoSingleton<CharacterUnLocks>.Instance || !MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Tails)) ? "UNLOCK TAILS - for FREE!!!" : "LOCK TAILS");
		}

		public void UpdateButtonText()
		{
			RedoButtonText();
			ToggleTAILSPurchaseButtonHandler toggleTAILSPurchaseButtonHandler = Object.FindObjectOfType<ToggleTAILSPurchaseButtonHandler>();
			toggleTAILSPurchaseButtonHandler.RedoButtonText();
		}
	}
}
