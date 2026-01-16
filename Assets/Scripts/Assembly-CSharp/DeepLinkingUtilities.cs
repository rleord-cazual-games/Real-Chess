using System;
using System.Collections;
using SonicDash.FTUE;
using SonicDash.UI;

public class DeepLinkingUtilities
{
	public const string GoToPageNotificationAction = "GoToPage";

	public static void HandleReceivedNotifications(bool booting, string action, IDictionary userInfo)
	{
		if (userInfo == null || action == null || !(action == "GoToPage"))
		{
			return;
		}
		string value = string.Empty;
		if (userInfo.Contains("pageName"))
		{
			value = userInfo["pageName"].ToString();
		}
		if (booting)
		{
			if (!MonoSingleton<FTUEManager>.Instance.IsFTUEActive())
			{
				GuiInitializer.OverrideDefaultPage((MenuPageIdentifier)Enum.Parse(typeof(MenuPageIdentifier), value));
			}
		}
		else if (CanForceMenuChange.ShouldChangeMenu() && !string.IsNullOrEmpty(value))
		{
			MenuSystem.Instance.MoveToPage((MenuPageIdentifier)Enum.Parse(typeof(MenuPageIdentifier), value), true);
		}
	}
}
