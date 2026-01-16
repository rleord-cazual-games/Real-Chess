using SonicDash.FTUE;
using SonicDash.UI;

public class CanForceMenuChange
{
	public static bool ShouldChangeMenu()
	{
		bool flag = true;
		flag &= DialogSystem.Instance.CurrentPage == null;
		flag &= !MonoSingleton<FTUEManager>.Instance.IsFTUEActive();
		return flag & !MonoSingleton<GameFlow>.Instance.RunInProgress;
	}
}
