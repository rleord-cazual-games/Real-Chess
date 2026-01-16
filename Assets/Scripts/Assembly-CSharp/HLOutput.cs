using System.Diagnostics;
using UnityEngine;

public class HLOutput : MonoBehaviour
{
	private const bool AddFrameCount = true;

	[Conditional("BUILD_DEVELOPMENT")]
	public static void Log(object message)
	{
		UnityEngine.Debug.Log(Process(message));
	}

	[Conditional("BUILD_DEVELOPMENT")]
	public static void Log(object message, Object context)
	{
		UnityEngine.Debug.Log(Process(message), context);
	}

	[Conditional("BUILD_DEVELOPMENT")]
	public static void LogWarning(object message)
	{
		UnityEngine.Debug.LogWarning(Process(message));
	}

	[Conditional("BUILD_DEVELOPMENT")]
	public static void LogWarning(object message, Object context)
	{
		UnityEngine.Debug.LogWarning(Process(message), context);
	}

	[Conditional("BUILD_DEVELOPMENT")]
	public static void LogError(object message)
	{
		UnityEngine.Debug.LogError(Process(message));
	}

	[Conditional("BUILD_DEVELOPMENT")]
	public static void LogError(object message, Object context)
	{
		UnityEngine.Debug.LogError(Process(message), context);
	}

	private static object Process(object message)
	{
		return string.Format("{0}: {1}", Time.frameCount, (string)message);
	}
}
