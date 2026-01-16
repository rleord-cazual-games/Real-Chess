using UnityEngine;

namespace SonicDash.UI
{
	public class DialogSpriteInventoryHelper : MonoBehaviour
	{
		public static void OpenDialogSpriteInventory(DialogSpriteInventory.DisplayProperties displayProperties)
		{
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.sprite_inventory_popups, displayProperties);
		}
	}
}
