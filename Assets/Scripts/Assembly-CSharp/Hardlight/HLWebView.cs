using System;
using UnityEngine;

namespace Hardlight
{
	public class HLWebView : MonoSingleton<HLWebView>
	{
		[SerializeField]
		private bool m_initialiseOnBoot = true;

		private HLWebViewNativeBridge m_webViewNativeBridge;

		private Action<string> m_exitCallback;

		protected override void Awake()
		{
			base.Awake();
			if (m_initialiseOnBoot)
			{
				EnsureInitialised();
			}
		}

		private void EnsureInitialised()
		{
			if (m_webViewNativeBridge == null)
			{
				m_webViewNativeBridge = new HLWebViewNativeBridge();
				m_webViewNativeBridge.Initialise(this);
			}
		}

		public void ConfigureTitleBar(float barR, float barG, float barB, float titleR, float titleG, float titleB, string title, bool closeButtonOnLeft, bool closeButtonIsAnX)
		{
			EnsureInitialised();
			m_webViewNativeBridge.ConfigureTitleBar(barR, barG, barB, titleR, titleG, titleB, title, closeButtonOnLeft, closeButtonIsAnX);
		}

		public void ConfigureWebView(float backgroundR, float backgroundG, float backgroundB, bool showSystemNavigation)
		{
			EnsureInitialised();
			m_webViewNativeBridge.ConfigureWebView(backgroundR, backgroundG, backgroundB, showSystemNavigation);
		}

		public void PrepareWebViewHeaderField(string field, string val)
		{
			EnsureInitialised();
			m_webViewNativeBridge.PrepareWebViewHeaderField(field, val);
		}

		public void OpenWebView(string url, bool showTitleBar, string exitCommand, bool allowExternalLinks, Action<string> exitCallback = null)
		{
			EnsureInitialised();
			m_exitCallback = exitCallback;
			m_webViewNativeBridge.OpenWebView(url, showTitleBar, exitCommand, allowExternalLinks);
		}

		public void OpenWebViewWithHTML(string html, string baseURL, bool showTitleBar, string exitCommand, Action<string> exitCallback = null)
		{
			EnsureInitialised();
			m_exitCallback = exitCallback;
			m_webViewNativeBridge.OpenWebViewWithHTML(html, baseURL, showTitleBar, exitCommand);
		}

		public void Native_WebViewClosed(string exitCode)
		{
			if (m_exitCallback != null)
			{
				m_exitCallback(exitCode);
			}
		}
	}
}
