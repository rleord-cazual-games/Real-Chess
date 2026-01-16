using SonicDash.Inventory;
using SonicDash.Sprites;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugUnlockSpritesHandler : MonoBehaviour
	{
		public void Click()
		{
			SpriteDefinition[] allEnabledSprites = MonoSingleton<SpriteDatabase>.Instance.GetAllEnabledSprites();
			using (PlayerStateWriter writer = new PlayerStateWriter("DebugUnlockSpritesHandler"))
			{
				for (int i = 0; i < allEnabledSprites.Length; i++)
				{
					if (MonoSingleton<SpriteDatabase>.Instance.IsSpriteEnabledInGame(allEnabledSprites[i]))
					{
						SpriteInstance spriteInstance = MonoSingleton<SpriteInventory>.Instance.CreateSpriteInstance(allEnabledSprites[i]);
						MonoSingleton<SpriteInventory>.Instance.Add(spriteInstance, writer);
					}
				}
			}
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Debug Unlock Sprite Slots"))
			{
				for (int j = 0; j < 3; j++)
				{
					playerStateWriter.PlayerState.SetSpriteSlotUnlocked(j, true);
				}
			}
		}

		protected void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
