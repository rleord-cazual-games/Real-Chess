using SonicDash.Player;
using UnityEngine;

public class CharacterSwitchEvents : MonoBehaviour
{
	public void StartLoadingNextZone()
	{
		MonoSingleton<Team>.Instance.FreezeGame();
	}
}
