using UnityEngine;

namespace SonicDash.DebugToggle
{
	public class DebugToggler : MonoBehaviour
	{
		private bool m_enableOnActivate;

		private void Awake()
		{
			base.gameObject.SetActive(false);
		}

		public void SetDebugObjectActive(bool isActive)
		{
			if (isActive)
			{
				if (m_enableOnActivate)
				{
					base.gameObject.SetActive(true);
				}
			}
			else
			{
				m_enableOnActivate = base.gameObject.activeSelf;
				base.gameObject.SetActive(false);
			}
		}
	}
}
