using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugModifyGM : MonoBehaviour
	{
		[SerializeField]
		private int m_modifyAmount = 1;

		public float GlobalMultiplier
		{
			get
			{
				return PlayerState.Instance.GlobalMultiplier;
			}
			set
			{
			}
		}

		public void Click()
		{
			using (NonCriticalPlayerStateWriter nonCriticalPlayerStateWriter = new NonCriticalPlayerStateWriter())
			{
				nonCriticalPlayerStateWriter.PlayerState.SetGlobalMultiplier(GlobalMultiplier + (float)m_modifyAmount);
			}
		}

		protected void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
