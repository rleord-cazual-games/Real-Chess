using SonicDash.UI;
using UnityEngine;

namespace SonicDash
{
	public class FrameTime : MonoSingleton<FrameTime>
	{
		private int m_gameFrameRate;

		private int m_menuFrameRate;

		protected override void Awake()
		{
			base.Awake();
			ResetTargetFrameRates();
			HLEventDispatch.RegisterInterest("MenuSystemOpened", this);
			HLEventDispatch.RegisterInterest("MenuSystemClosed", this);
		}

		private void ApplyTargetFrameRate(int frameRate)
		{
			Application.targetFrameRate = frameRate;
		}

		private void Event_MenuSystemOpened()
		{
			ApplyTargetFrameRate(m_menuFrameRate);
		}

		private void Event_MenuSystemClosed()
		{
			ApplyTargetFrameRate(m_gameFrameRate);
		}

		public void ResetTargetFrameRates()
		{
			m_gameFrameRate = ((!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.Target60FPS)) ? 30 : 60);
			Time.fixedDeltaTime = 1f / (float)m_gameFrameRate;
			m_menuFrameRate = 60;
			if (MenuSystem.Instance.IsOpen)
			{
				ApplyTargetFrameRate(m_menuFrameRate);
			}
			else
			{
				ApplyTargetFrameRate(m_gameFrameRate);
			}
		}

		public void DebugOverrideTargetFrameRates(int frameRate)
		{
			m_menuFrameRate = (m_gameFrameRate = frameRate);
			ApplyTargetFrameRate(frameRate);
		}
	}
}
