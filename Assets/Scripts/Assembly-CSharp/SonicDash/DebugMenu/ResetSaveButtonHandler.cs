using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ResetSaveButtonHandler : MonoBehaviour
	{
		public void Click()
		{
			MonoSingleton<PlayerStateManager>.Instance.DebugClearEntirePlayerState();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
