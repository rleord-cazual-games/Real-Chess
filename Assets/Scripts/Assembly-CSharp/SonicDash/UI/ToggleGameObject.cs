using UnityEngine;

namespace SonicDash.UI
{
	public class ToggleGameObject : MonoBehaviour
	{
		public void Toggle()
		{
			base.gameObject.SetActive(!base.gameObject.activeInHierarchy);
		}
	}
}
