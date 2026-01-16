using UnityEngine;

namespace SonicDash.AgeRangeLimit
{
	public class AgeLimitHelper : MonoBehaviour
	{
		public bool CanChangeAge { get; private set; }

		private void OnEnable()
		{
			CanChangeAge = MonoSingleton<AgeLimitManager>.Instance.CanChangeAge;
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("PlayersAgeRangeSet", this);
		}

		private void Event_PlayersAgeRangeSet(PlayerStateWriter writer)
		{
			OnEnable();
		}
	}
}
