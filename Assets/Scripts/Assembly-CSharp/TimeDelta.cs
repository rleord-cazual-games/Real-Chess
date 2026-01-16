using UnityEngine;

public class TimeDelta : MonoBehaviour
{
	private static float s_timeDelta;

	private static float s_previousTime;

	private static float s_maximumTimeStep = 0.1f;

	public static float Independent
	{
		get
		{
			return s_timeDelta;
		}
	}

	public static float Delta
	{
		get
		{
			return Time.deltaTime;
		}
	}

	public static float Fixed
	{
		get
		{
			return Time.fixedDeltaTime;
		}
	}

	public void Start()
	{
		s_timeDelta = 0f;
		s_previousTime = Time.realtimeSinceStartup;
	}

	public void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		s_timeDelta = (realtimeSinceStartup - s_previousTime) * TimeScaler.System;
		s_timeDelta = Mathf.Clamp(s_timeDelta, 0f, s_maximumTimeStep);
		s_previousTime = realtimeSinceStartup;
	}
}
