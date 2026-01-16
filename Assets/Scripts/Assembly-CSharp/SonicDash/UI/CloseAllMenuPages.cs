using UnityEngine;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Navigation/Close All Menu Pages")]
	public class CloseAllMenuPages : MonoBehaviour
	{
		public void CloseAllPages()
		{
			MenuSystem.Instance.CloseAllPages();
		}
	}
}
