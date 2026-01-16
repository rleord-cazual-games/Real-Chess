using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugAddInboxRewards : MonoBehaviour
	{
		public void Click()
		{
			MonoSingleton<InboxManager>.Instance.AddTestRewards();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
