using UnityEngine;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Navigation/Open Dialog Page")]
	public class OpenDialogPage : MonoBehaviour
	{
		public enum OpeningBehaviour
		{
			Immediate = 0,
			Enqueue = 1,
			EnqueueAfterCurrent = 2
		}

		[SerializeField]
		protected DialogPageIdentifier m_pageToOpen;

		[SerializeField]
		protected OpeningBehaviour m_openingBehaviour;

		public void OpenPage()
		{
			if (m_pageToOpen != DialogPageIdentifier.None)
			{
				if (m_openingBehaviour == OpeningBehaviour.Immediate)
				{
					DialogSystem.Instance.ShowPage(m_pageToOpen);
				}
				else if (m_openingBehaviour == OpeningBehaviour.Enqueue)
				{
					DialogSystem.Instance.EnqueuePage(m_pageToOpen);
				}
				else if (m_openingBehaviour == OpeningBehaviour.EnqueueAfterCurrent)
				{
					DialogSystem.Instance.EnqueuePageAfterCurrent(m_pageToOpen);
				}
			}
		}
	}
}
