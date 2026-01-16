using UnityEngine;

namespace SonicDash
{
	public class ShowIfDev : MonoBehaviour
	{
		private void Awake()
		{
			base.gameObject.SetActive(false);
		}
	}
}
