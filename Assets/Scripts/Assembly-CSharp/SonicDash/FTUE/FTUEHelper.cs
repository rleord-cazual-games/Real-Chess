using SonicDash.Constants;
using UnityEngine;

namespace SonicDash.FTUE
{
	public class FTUEHelper : MonoBehaviour
	{
		public void StartGame()
		{
			MonoSingleton<GameFlow>.Instance.GameStartSelected(RunType.FreeRun);
		}

		public void ResetFTUETutorials()
		{
			MonoSingleton<FTUEManager>.Instance.ResetFTUETutorials();
		}

		public void SkipFTUE()
		{
			MonoSingleton<FTUEManager>.Instance.SkipFTUETutorials();
		}
	}
}
