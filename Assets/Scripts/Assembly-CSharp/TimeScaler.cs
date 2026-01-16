using UnityEngine;

public class TimeScaler : MonoSingleton<TimeScaler>
{
	private static float s_gameScale = 1f;

	private static float s_pauseScale = 1f;

	private static TimeScaler s_scaler;

	[Range(0f, 4f)]
	[SerializeField]
	private float m_systemScale = 1f;

	[Range(0f, 4f)]
	[SerializeField]
	private float m_gamePlayScale = 1f;

	public static float Game
	{
		get
		{
			return s_gameScale;
		}
		set
		{
			s_gameScale = value;
			MonoSingleton<TimeScaler>.Instance.SetTimeScale();
		}
	}

	public static float Pause
	{
		get
		{
			return s_pauseScale;
		}
		set
		{
			s_pauseScale = value;
			MonoSingleton<TimeScaler>.Instance.SetTimeScale();
		}
	}

	public static float System
	{
		get
		{
			return s_scaler.m_systemScale;
		}
	}

	private void Start()
	{
		s_scaler = this;
		SetTimeScale();
	}

	private void LateUpdate()
	{
		SetTimeScale();
	}

	private void SetTimeScale()
	{
		Time.timeScale = m_systemScale * s_gameScale * s_pauseScale * m_gamePlayScale;
	}

	public static void FreezeGame()
	{
		MonoSingleton<TimeScaler>.Instance.m_gamePlayScale = 0f;
	}

	public static void UnfreezeGame()
	{
		MonoSingleton<TimeScaler>.Instance.m_gamePlayScale = 1f;
	}
}
