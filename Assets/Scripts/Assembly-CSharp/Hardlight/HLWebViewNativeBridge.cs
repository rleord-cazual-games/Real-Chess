using UnityEngine;

namespace Hardlight
{
	public class HLWebViewNativeBridge : IHLWebViewNativeBridge
	{
		private AndroidJavaClass m_androidInterface;

		public void Initialise(HLWebView componentOwner)
		{
			m_androidInterface = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.webview.HLWebView");
			m_androidInterface.CallStatic("Unity_Initialise", componentOwner.gameObject.name);
		}

		public void ConfigureTitleBar(float barR, float barG, float barB, float titleR, float titleG, float titleB, string title, bool closeButtonOnLeft, bool closeButtonIsAnX)
		{
		}

		public void ConfigureWebView(float backgroundR, float backgroundG, float backgroundB, bool showSystemNavigation)
		{
			try
			{
				m_androidInterface.CallStatic("Unity_ConfigureWebView", backgroundR, backgroundG, backgroundB, showSystemNavigation);
			}
			catch (AndroidJavaException)
			{
			}
		}

		public void PrepareWebViewHeaderField(string field, string val)
		{
			try
			{
				m_androidInterface.CallStatic("Unity_PrepareWebViewHeaderField", field, val);
			}
			catch (AndroidJavaException)
			{
			}
		}

		public void OpenWebView(string url, bool showTitleBar, string exitCommand, bool allowExternalLinks)
		{
			try
			{
				m_androidInterface.CallStatic("Unity_OpenWebView", url, exitCommand, allowExternalLinks);
			}
			catch (AndroidJavaException)
			{
			}
		}

		public void OpenWebViewWithHTML(string html, string baseURL, bool showTitleBar, string exitCommand)
		{
			try
			{
				m_androidInterface.CallStatic("Unity_OpenWebViewWithHTML", html, baseURL, exitCommand);
			}
			catch (AndroidJavaException)
			{
			}
		}
	}
}
