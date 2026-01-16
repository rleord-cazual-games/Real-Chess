using SonicDash.UI;
using UnityEngine;

public class ReturnToStartUIHelper : MonoBehaviour
{
	public void ReturnToStart()
	{
		MonoSingleton<GuiInitializer>.Instance.ResetToInitialMenuPage();
	}
}
