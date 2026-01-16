using SonicDash.Constants;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugResetToOneChar : MonoBehaviour
	{
		public void Click()
		{
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("DebugResetToOneChar"))
			{
				playerStateWriter.PlayerState.SetCharacterSlots(new CharacterDefines.Type[3]
				{
					CharacterDefines.Type.None,
					CharacterDefines.Type.Sonic,
					CharacterDefines.Type.None
				});
			}
		}

		protected void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
