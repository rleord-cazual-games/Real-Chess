using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugCrash : MonoBehaviour
	{
		public GameObject m_crasher;

		public void Click()
		{
			m_crasher.SetActive(true);
		}

		protected void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
