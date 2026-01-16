using UnityEngine;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Navigation/Close Dialog Page")]
	public class CloseDialogPage : MonoBehaviour
	{
		[SerializeField]
		private bool m_closeAllDialogs;

		public void ClosePage()
		{
			if (m_closeAllDialogs)
			{
				DialogSystem.Instance.CloseAllPages();
			}
			else
			{
				DialogSystem.Instance.CloseCurrentPage();
			}
		}
	}
}
