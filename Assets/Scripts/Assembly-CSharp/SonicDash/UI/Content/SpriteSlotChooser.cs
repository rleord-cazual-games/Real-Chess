using UnityEngine;

namespace SonicDash.UI.Content
{
	public class SpriteSlotChooser : MonoBehaviour
	{
		public void SetSelectedSpriteSlot(int index)
		{
			SpriteSelectPage.Instance.SetDesiredSlot(index);
		}
	}
}
