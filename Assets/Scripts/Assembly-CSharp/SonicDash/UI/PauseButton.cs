using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class PauseButton : MonoBehaviour
	{
		private void Start()
		{
			HLEventDispatch.RegisterInterest("OnGamePause", this);
			HLEventDispatch.RegisterInterest("OnGameUnpause", this);
		}

		private void OnDisable()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void Event_OnGamePause()
		{
			Button component = base.gameObject.GetComponent<Button>();
			if (component != null)
			{
				component.interactable = false;
			}
		}

		private void Event_OnGameUnpause()
		{
			Button component = base.gameObject.GetComponent<Button>();
			if (component != null)
			{
				component.interactable = true;
			}
		}

		public void Press()
		{
			if (!DialogSystem.Instance.IsPageOpen(DialogPageIdentifier.revive))
			{
				MonoSingleton<PauseSystem>.Instance.RequestPause(true);
			}
		}
	}
}
