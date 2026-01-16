using UnityEngine;

namespace SonicDash.AgeRangeLimit
{
	public class AgeLimit : MonoBehaviour
	{
		[SerializeField]
		private FeatureAgeRangeGated m_featureAgeRangeGated;

		private void Start()
		{
			HLEventDispatch.RegisterInterest("PlayersAgeRangeSet", this);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		public void OnEnable()
		{
			base.gameObject.SetActive(!MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(m_featureAgeRangeGated));
		}

		private void Event_PlayersAgeRangeSet(PlayerStateWriter writer)
		{
			OnEnable();
		}
	}
}
