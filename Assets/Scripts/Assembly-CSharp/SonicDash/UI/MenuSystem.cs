namespace SonicDash.UI
{
	public sealed class MenuSystem : PageStackSystem<MenuPage>
	{
		public static readonly MenuSystem Instance = new MenuSystem();

		private MenuSystem()
		{
		}

		public void MoveToPage(MenuPageIdentifier identifier, bool replaceCurrent, OnPageLoaded onLoadedCallback = null)
		{
			AddPage((int)identifier, null, onLoadedCallback, replaceCurrent);
		}

		public void MoveToPage(MenuPageIdentifier identifier, OnPageLoaded onLoadedCallback = null)
		{
			MoveToPage(identifier, false, onLoadedCallback);
		}

		public void MoveToPageWithData(MenuPageIdentifier identifier, bool replaceCurrent, object data, OnPageLoaded onLoadedCallback = null)
		{
			AddPage((int)identifier, data, onLoadedCallback, replaceCurrent);
		}

		public new void MoveToPreviousPage()
		{
			base.MoveToPreviousPage();
		}

		public new void CloseAllPages()
		{
			base.CloseAllPages();
		}

		public new bool CanLeaveCurrentPage()
		{
			return base.CanLeaveCurrentPage();
		}

		protected override void OnPageClosing()
		{
			HLEventDispatch.GenerateEvent("MenuSystemPageClosing", base.CurrentPage);
		}

		protected override void OnPageOpening()
		{
			HLEventDispatch.GenerateEvent("MenuSystemPageOpening", base.CurrentPage);
		}

		protected override void OnPageOpened()
		{
			HLEventDispatch.GenerateEvent("MenuSystemPageOpened", base.CurrentPage);
		}

		protected override void OnPageClosed()
		{
			HLEventDispatch.GenerateEvent("MenuSystemPageClosed", base.CurrentPage);
		}

		protected override void OnNoLongerEmpty()
		{
			HLEventDispatch.GenerateEvent("MenuSystemOpened");
		}

		protected override void OnEmpty()
		{
			HLEventDispatch.GenerateEvent("MenuSystemClosed");
		}
	}
}
