using SonicDash.Constants;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleTAILSPurchaseButtonHandler : MonoBehaviour
	{
		private const CharacterDefines.Type charType = CharacterDefines.Type.Tails;

		private const int characterCostRedStarRings = 20;

		[DefaultPropertyValue("BUY TAILS")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			if (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Tails))
			{
				using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Lock Tails"))
				{
					MonoSingleton<CharacterUnLocks>.Instance.Lock(CharacterDefines.Type.Tails);
					playerStateWriter.PlayerState.AddFreeRedStarRings(20);
					ToggleKNUCKLESPurchaseButtonHandler toggleKNUCKLESPurchaseButtonHandler = Object.FindObjectOfType<ToggleKNUCKLESPurchaseButtonHandler>();
					toggleKNUCKLESPurchaseButtonHandler.RedoButtonText();
				}
			}
			else if (CanAffordPurchase())
			{
				using (PlayerStateWriter playerStateWriter2 = new PlayerStateWriter("Unlock Knuckles"))
				{
					MonoSingleton<CharacterUnLocks>.Instance.UnLock(CharacterDefines.Type.Tails);
					playerStateWriter2.PlayerState.SpendRedStarRings(20);
				}
			}
			UpdateButtonText();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Toggle);
			RedoButtonText();
		}

		private bool CanAffordPurchase()
		{
			if (PlayerState.Instance.RedStarRings >= 20)
			{
				return true;
			}
			return false;
		}

		public void RedoButtonText()
		{
			if (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Tails))
			{
				ButtonText = string.Format("RETURN TAILS {0} RSR", 20);
			}
			else if (CanAffordPurchase())
			{
				ButtonText = string.Format("BUY TAILS {0} RSR", 20);
			}
			else
			{
				ButtonText = string.Format("TAILS UNAFFORDABLE {0} RSR", 20);
			}
		}

		public void UpdateButtonText()
		{
			RedoButtonText();
			ToggleTAILSLockButtonHandler toggleTAILSLockButtonHandler = Object.FindObjectOfType<ToggleTAILSLockButtonHandler>();
			toggleTAILSLockButtonHandler.RedoButtonText();
		}
	}
}
