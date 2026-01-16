using System.Diagnostics;
using UnityEngine;

public class HLAssert
{
	[Conditional("BUILD_DEVELOPMENT")]
	[Conditional("UNITY_EDITOR")]
	public static void True(bool test, string message)
	{
		if (!test)
		{
			if (Application.isEditor && !Application.isPlaying)
			{
				throw new UnityException(message);
			}
			UnityEngine.Debug.LogError(message);
			UnityEngine.Debug.Break();
		}
	}

	[Conditional("BUILD_DEVELOPMENT")]
	[Conditional("UNITY_EDITOR")]
	public static void Fail(string message)
	{
	}

	[Conditional("BUILD_DEVELOPMENT")]
	[Conditional("UNITY_EDITOR")]
	public static void NotInvalidFloat(float f, string msg)
	{
	}

	[Conditional("BUILD_DEVELOPMENT")]
	[Conditional("UNITY_EDITOR")]
	public static void NotInvalid(Vector3 v, string msg)
	{
	}

	[Conditional("BUILD_DEVELOPMENT")]
	[Conditional("UNITY_EDITOR")]
	public static void NotInvalid(Quaternion q, string msg)
	{
	}

	[Conditional("BUILD_DEVELOPMENT")]
	[Conditional("UNITY_EDITOR")]
	public static void NotInvalid(LightweightTransform t, string msg)
	{
	}

	[Conditional("BUILD_DEVELOPMENT")]
	[Conditional("UNITY_EDITOR")]
	public static void NotInvalid(Transform t, string msg)
	{
	}
}
