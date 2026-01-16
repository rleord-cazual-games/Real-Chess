using UnityEngine;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Navigation/Toggle Menu Page")]
	public class ToggleMenuPage : MonoBehaviour
	{
		[SerializeField]
		protected MenuPageIdentifier m_pageToOpen;

		[SerializeField]
		protected bool m_replaceCurrent;

		[SerializeField]
		protected MenuPageIdentifier m_defaultPreviousPage;

		public void OpenPage()
		{
			MenuPage currentPage = MenuSystem.Instance.CurrentPage;
			if (m_pageToOpen == MenuPageIdentifier.None)
			{
				return;
			}
			MenuPage guiPageIfLoaded = GuiPageRegistry.Instance.GetGuiPageIfLoaded<MenuPage>((int)m_pageToOpen);
			if (currentPage == null || currentPage != guiPageIfLoaded)
			{
				MenuSystem.Instance.MoveToPage(m_pageToOpen, m_replaceCurrent);
			}
			else if (MenuSystem.Instance.CanMoveBack)
			{
				if (MenuSystem.Instance.CanLeaveCurrentPage())
				{
					MenuSystem.Instance.MoveToPreviousPage();
				}
			}
			else if (m_defaultPreviousPage != MenuPageIdentifier.None)
			{
				MenuSystem.Instance.MoveToPage(m_defaultPreviousPage, true);
			}
			else
			{
				MenuSystem.Instance.MoveToPage(MenuPageIdentifier.settings, false);
			}
		}
	}
}
