using SonicDash.Constants;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleKNUCKLESPurchaseButtonHandler : MonoBehaviour
	{
		private const CharacterDefines.Type charType = CharacterDefines.Type.Knuckles;

		private const int characterCostRedStarRings = 10;

		[DefaultPropertyValue("BUY KNUCKLES")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			if (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Knuckles))
			{
				using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Lock Knuckles"))
				{
					MonoSingleton<CharacterUnLocks>.Instance.Lock(CharacterDefines.Type.Knuckles);
					playerStateWriter.PlayerState.AddFreeRedStarRings(10);
					ToggleTAILSPurchaseButtonHandler toggleTAILSPurchaseButtonHandler = Object.FindObjectOfType<ToggleTAILSPurchaseButtonHandler>();
					toggleTAILSPurchaseButtonHandler.RedoButtonText();
				}
			}
			else if (CanAffordPurchase())
			{
				using (PlayerStateWriter playerStateWriter2 = new PlayerStateWriter("Unlock Knuckles"))
				{
					MonoSingleton<CharacterUnLocks>.Instance.UnLock(CharacterDefines.Type.Knuckles);
					playerStateWriter2.PlayerState.SpendRedStarRings(10);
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
			if (PlayerState.Instance.RedStarRings >= 10)
			{
				return true;
			}
			return false;
		}

		public void RedoButtonText()
		{
			if (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(CharacterDefines.Type.Knuckles))
			{
				ButtonText = string.Format("RETURN KNUCKLES {0} RSR", 10);
			}
			else if (CanAffordPurchase())
			{
				ButtonText = string.Format("BUY KNUCKLES {0} RSR", 10);
			}
			else
			{
				ButtonText = string.Format("KNUCKLES UNAFFORDABLE {0} RSR", 10);
			}
		}

		public void UpdateButtonText()
		{
			RedoButtonText();
			ToggleKNUCKLESLockButtonHandler toggleKNUCKLESLockButtonHandler = Object.FindObjectOfType<ToggleKNUCKLESLockButtonHandler>();
			toggleKNUCKLESLockButtonHandler.RedoButtonText();
		}
	}
}
