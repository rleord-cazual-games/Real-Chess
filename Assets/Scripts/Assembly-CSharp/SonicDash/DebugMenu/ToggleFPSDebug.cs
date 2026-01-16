using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class ToggleFPSDebug : MonoBehaviour
	{
		private enum FPSDebugType
		{
			Default = 0,
			Lock_To_60 = 1,
			Lock_To_30 = 2,
			Lock_To_20 = 3,
			Noof = 4
		}

		private FPSDebugType m_fpsDebugType;

		[DefaultPropertyValue("FPS: Default")]
		public string ButtonText { get; set; }

		public void Toggle()
		{
			m_fpsDebugType++;
			if (m_fpsDebugType == FPSDebugType.Noof)
			{
				m_fpsDebugType = FPSDebugType.Default;
			}
			UpdateButtonText();
			UpdateFPS();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Toggle);
			UpdateButtonText();
		}

		public void UpdateButtonText()
		{
			switch (m_fpsDebugType)
			{
			case FPSDebugType.Lock_To_60:
				ButtonText = "FPS: 60fps";
				break;
			case FPSDebugType.Lock_To_30:
				ButtonText = "FPS: 30fps";
				break;
			case FPSDebugType.Lock_To_20:
				ButtonText = "FPS: 20fps";
				break;
			default:
				ButtonText = "FPS: Default";
				break;
			}
		}

		public void UpdateFPS()
		{
			switch (m_fpsDebugType)
			{
			case FPSDebugType.Lock_To_60:
				MonoSingleton<FrameTime>.Instance.DebugOverrideTargetFrameRates(60);
				break;
			case FPSDebugType.Lock_To_30:
				MonoSingleton<FrameTime>.Instance.DebugOverrideTargetFrameRates(30);
				break;
			case FPSDebugType.Lock_To_20:
				MonoSingleton<FrameTime>.Instance.DebugOverrideTargetFrameRates(20);
				break;
			default:
				MonoSingleton<FrameTime>.Instance.ResetTargetFrameRates();
				break;
			}
		}
	}
}
