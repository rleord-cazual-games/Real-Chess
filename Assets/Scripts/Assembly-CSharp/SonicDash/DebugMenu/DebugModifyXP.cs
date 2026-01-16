using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugModifyXP : MonoBehaviour
	{
		[SerializeField]
		private int m_modifyAmount = 100;

		public int XP
		{
			get
			{
				return PlayerState.Instance.XP;
			}
			set
			{
			}
		}

		public void Click()
		{
			using (NonCriticalPlayerStateWriter nonCriticalPlayerStateWriter = new NonCriticalPlayerStateWriter())
			{
				nonCriticalPlayerStateWriter.PlayerState.AddXP(m_modifyAmount);
				nonCriticalPlayerStateWriter.PlayerState.SetProgressLadderAnimatedXPAmount(Mathf.Min(PlayerState.Instance.XP, PlayerState.Instance.ProgressLadderAnimatedXPAmount));
			}
			HLEventDispatch.GenerateEvent("DebugXPValueTweaked");
		}

		protected void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
