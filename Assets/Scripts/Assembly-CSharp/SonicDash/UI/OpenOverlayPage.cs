using UnityEngine;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Navigation/Open Overlay Page")]
	public class OpenOverlayPage : MonoBehaviour
	{
		[SerializeField]
		protected OverlayPageIdentifier m_pageToOpen;

		public void OpenPage()
		{
			if (m_pageToOpen != OverlayPageIdentifier.None)
			{
				OverlaySystem.Instance.ShowPage(m_pageToOpen);
			}
		}
	}
}
