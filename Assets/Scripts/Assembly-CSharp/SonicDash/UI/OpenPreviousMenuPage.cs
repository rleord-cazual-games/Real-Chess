using UnityEngine;

namespace SonicDash.UI
{
	public class OpenPreviousMenuPage : MonoBehaviour
	{
		[SerializeField]
		protected MenuPageIdentifier m_defaultPage;

		private MenuPageIdentifier m_prevDefaultPage;

		public void OpenPage()
		{
			if (MenuSystem.Instance.CanMoveBack)
			{
				if (MenuSystem.Instance.CanLeaveCurrentPage())
				{
					MenuSystem.Instance.MoveToPreviousPage();
				}
			}
			else if (m_defaultPage != MenuPageIdentifier.None)
			{
				MenuSystem.Instance.MoveToPage(m_defaultPage, true);
			}
			else
			{
				MenuSystem.Instance.MoveToPage(MenuPageIdentifier.settings, false);
			}
		}

		public void PushDefaultPage(MenuPageIdentifier defaultPage)
		{
			m_prevDefaultPage = m_defaultPage;
			m_defaultPage = defaultPage;
		}

		public void PopDefaultPage()
		{
			m_defaultPage = m_prevDefaultPage;
			m_prevDefaultPage = MenuPageIdentifier.None;
		}

		public MenuPageIdentifier GetDefaultPage()
		{
			return m_defaultPage;
		}
	}
}
