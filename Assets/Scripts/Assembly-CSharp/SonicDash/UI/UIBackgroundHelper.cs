using UnityEngine;

namespace SonicDash.UI
{
	public class UIBackgroundHelper : MonoBehaviour
	{
		public void SetDefaultBackground()
		{
			MonoSingleton<GuiBackgroundManager>.Instance.SetUIBackgroundToDefault();
		}

		public void SetDarkBackground()
		{
			MonoSingleton<GuiBackgroundManager>.Instance.SetUIBackgroundToDark();
		}
	}
}
