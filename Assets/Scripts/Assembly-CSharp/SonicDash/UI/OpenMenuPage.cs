using UnityEngine;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Navigation/Open Menu Page")]
	public class OpenMenuPage : MonoBehaviour
	{
		[SerializeField]
		protected MenuPageIdentifier m_pageToOpen;

		[SerializeField]
		protected bool m_replaceCurrent;

		public void OpenPage()
		{
			if (m_pageToOpen != MenuPageIdentifier.None)
			{
				MenuSystem.Instance.MoveToPage(m_pageToOpen, m_replaceCurrent);
			}
		}
	}
}
