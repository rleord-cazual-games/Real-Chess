using UnityEngine;

namespace SonicDash.UI
{
	public class RequestPause : MonoBehaviour
	{
		public void Pause()
		{
			MonoSingleton<PauseSystem>.Instance.RequestPause(true);
		}

		public void Unpause()
		{
			MonoSingleton<PauseSystem>.Instance.RequestUnpause();
		}

		public void Quit()
		{
			MonoSingleton<PauseSystem>.Instance.RequestQuit();
		}
	}
}
