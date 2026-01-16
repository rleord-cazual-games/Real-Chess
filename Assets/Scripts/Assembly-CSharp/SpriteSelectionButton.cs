using SonicDash.Sprites;
using UnityEngine;

public class SpriteSelectionButton : MonoBehaviour
{
	[SerializeField]
	public SpriteDefinition m_sprite;

	private void BullshitPhantomFunction()
	{
		m_sprite.Reset();
	}

	public void OnClick()
	{
	}
}
