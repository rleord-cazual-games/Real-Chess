using UnityEngine;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Navigation/Close Overlay Page")]
	public class CloseOverlayPage : MonoBehaviour
	{
		[SerializeField]
		protected OverlayPageIdentifier m_pageToClose;

		public void ClosePage()
		{
			if (m_pageToClose != OverlayPageIdentifier.None)
			{
				OverlaySystem.Instance.HidePage(m_pageToClose);
			}
		}
	}
}
