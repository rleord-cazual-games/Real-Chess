namespace SonicDash.UI
{
	public sealed class DialogSystem : PageStackSystem<DialogPage>
	{
		public static readonly DialogSystem Instance = new DialogSystem();

		private DialogSystem()
		{
		}

		public void ShowPage(DialogPageIdentifier identifier, object data = null, OnPageLoaded onLoadedCallback = null)
		{
			AddPage((int)identifier, data, onLoadedCallback, false);
		}

		public void EnqueuePage(DialogPageIdentifier identifier, object data = null, OnPageLoaded onLoadedCallback = null)
		{
			AddPageAtBase((int)identifier, data, onLoadedCallback);
		}

		public void EnqueuePageAfterCurrent(DialogPageIdentifier identifier, object data = null, OnPageLoaded onLoadedCallback = null)
		{
			AddPageBeforeCurrent((int)identifier, data, onLoadedCallback);
		}

		public void CloseCurrentPage()
		{
			CloseCurrent(true);
		}

		public new void CloseAllPages()
		{
			base.CloseAllPages();
		}

		public void CloseAllPagesExcept(DialogPageIdentifier identifier)
		{
			CloseAllPagesExcept((int)identifier);
		}

		public bool IsPageOpen(DialogPageIdentifier identifier)
		{
			return IsPageInStack((int)identifier);
		}
	}
}
