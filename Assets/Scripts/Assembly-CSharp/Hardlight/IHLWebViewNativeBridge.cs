namespace Hardlight
{
	public interface IHLWebViewNativeBridge
	{
		void Initialise(HLWebView componentOwner);

		void ConfigureTitleBar(float barR, float barG, float barB, float titleR, float titleG, float titleB, string title, bool closeButtonOnLeft, bool closeButtonIsAnX);

		void ConfigureWebView(float backgroundR, float backgroundG, float backgroundB, bool showSystemNavigation);

		void PrepareWebViewHeaderField(string field, string val);

		void OpenWebView(string url, bool showTitleBar, string exitCommand, bool allowExternalLinks);

		void OpenWebViewWithHTML(string html, string baseURL, bool showTitleBar, string exitCommand);
	}
}
