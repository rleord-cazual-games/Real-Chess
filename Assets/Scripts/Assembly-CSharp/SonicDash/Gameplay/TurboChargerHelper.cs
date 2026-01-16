using System;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.Gameplay
{
	public class TurboChargerHelper : MonoBehaviour
	{
		[SerializeField]
		private UnityEvent m_onTurboChargeRewarded;

		[SerializeField]
		private UnityEvent m_onTurboChargeRemoved;

		[SerializeField]
		private bool m_editorTestInternetConnected = true;

		[SerializeField]
		private bool m_editorTestAdReady = true;

		public bool IsTurboChargerPermittedForThisUser
		{
			get
			{
				return MonoSingleton<TurboCharger>.Instance.IsTurboChargerPermittedForThisUser();
			}
			set
			{
			}
		}

		public bool IsTurboChargeAdReadyForThisUser
		{
			get
			{
				return MonoSingleton<TurboCharger>.Instance.IsTurboChargeAdReadyForThisUser();
			}
			set
			{
			}
		}

		public bool HasInternetConnection
		{
			get
			{
				return ServerDispatch.GetConnectionState() != ServerDispatch.ConnectionState.NoInternet;
			}
			set
			{
			}
		}

		[DefaultPropertyValue(false)]
		public bool HasTurboChargeAdditionalMultiplier
		{
			get
			{
				return MonoSingleton<TurboCharger>.Instance.HasTurboChargeAdditionalMultiplier();
			}
			set
			{
			}
		}

		[DefaultPropertyValue(false)]
		public float CurrentTurboChargeAdditionalMultiplier
		{
			get
			{
				return MonoSingleton<TurboCharger>.Instance.GetCurrentTurboChargeAdditionalMultiplier();
			}
			set
			{
			}
		}

		[DefaultPropertyValue(false)]
		public bool IsCurrentTurboChargeAdditionalMultiplierAtMaximum
		{
			get
			{
				return MonoSingleton<TurboCharger>.Instance.IsCurrentTurboChargeAdditionalMultiplierAtMaximum();
			}
			set
			{
			}
		}

		public bool IsCurrentTurboChargeAdditionalMultiplierBelowMaximum
		{
			get
			{
				return !IsCurrentTurboChargeAdditionalMultiplierAtMaximum;
			}
			set
			{
			}
		}

		public string CurrentTurboChargeAdditionalMultiplierString
		{
			get
			{
				if (HasTurboChargeAdditionalMultiplier)
				{
					return string.Format("+{0}", CurrentTurboChargeAdditionalMultiplier.ToString());
				}
				return string.Empty;
			}
			set
			{
			}
		}

		public string TurboChargeTimeRemainingString
		{
			get
			{
				TimeSpan remainingTurboChargeTime = MonoSingleton<TurboCharger>.Instance.GetRemainingTurboChargeTime();
				return TimeDisplayUtility.FormatTimeRemainingSimple(remainingTurboChargeTime);
			}
			set
			{
			}
		}

		public string BaseGlobalMultiplier
		{
			get
			{
				return string.Format("x{0}", PlayerState.Instance.GlobalMultiplier.ToString());
			}
			set
			{
			}
		}

		public string BoostedGlobalMultiplierString
		{
			get
			{
				float globalMultiplier = PlayerState.Instance.GlobalMultiplier;
				return string.Format("x{0}", (globalMultiplier + CurrentTurboChargeAdditionalMultiplier).ToString());
			}
			set
			{
			}
		}

		private void Awake()
		{
			HLEventDispatch.RegisterInterest("OnTurboChargeModified", this);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void Event_OnTurboChargeModified()
		{
			if (!IsTurboChargerPermittedForThisUser)
			{
				return;
			}
			if (HasTurboChargeAdditionalMultiplier)
			{
				if (m_onTurboChargeRewarded != null)
				{
					m_onTurboChargeRewarded.Invoke();
				}
			}
			else if (m_onTurboChargeRemoved != null)
			{
				m_onTurboChargeRemoved.Invoke();
			}
		}
	}
}
