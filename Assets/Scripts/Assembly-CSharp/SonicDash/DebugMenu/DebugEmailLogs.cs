using HLPlugin;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugEmailLogs : MonoBehaviour
	{
		public string m_emailAddress = "sorchard@sega.co.uk";

		protected void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}

		public void Click()
		{
			EmailLogs();
		}

		private string MyEscapeURL(string url)
		{
			return WWW.EscapeURL(url).Replace("+", "%20");
		}

		private void EmailLogs()
		{
			string text = MyEscapeURL("SonicBoom IDs and Logs");
			string text2 = MyEscapeURL(string.Format("Player ID: {0}\nDevice ID: {1}\n\n", ServerDispatch.SafeLocalPlayerID.ToString(), HLPlugin.Utils.GetDeviceId()));
			string text3 = MyEscapeURL("SAVE FILE: \n" + HLPropertyStore.GetSaveFileAsWholeString());
			string text4 = MyEscapeURL("\nCTNet LOG: \n" + CTNet.GetLogFileAsWholeString());
			Application.OpenURL("mailto:" + m_emailAddress + "?subject=" + text + "&body=" + text2 + text3 + text4);
		}
	}
}
