using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugResetAllXP : MonoBehaviour
	{
		public void Click()
		{
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("DebugResetAllXP"))
			{
				playerStateWriter.PlayerState.SetXP(0);
				playerStateWriter.PlayerState.SetProgressLadderFirstXPAmount(0);
				playerStateWriter.PlayerState.SetProgressLadderAnimatedXPAmount(0);
			}
			HLEventDispatch.GenerateEvent("PlayerStateLoadComplete", PlayerState.Instance);
		}

		protected void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
