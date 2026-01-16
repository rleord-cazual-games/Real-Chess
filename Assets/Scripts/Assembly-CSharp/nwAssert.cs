using System.Diagnostics;
using UnityEngine;

public class nwAssert
{
	public delegate bool OnConditionFailed(string failureMessage, Object owner);

	public const bool Fail = false;

	private const string AssertConditional = "UNITY_EDITOR";

	private static OnConditionFailed s_onConditionFailed;

	[Conditional("UNITY_EDITOR")]
	public static void True(bool conditionalTest, string failureMessage)
	{
	}

	[Conditional("UNITY_EDITOR")]
	public static void True(bool conditionalTest, string failureMessage, Object owner)
	{
		if (conditionalTest)
		{
			return;
		}
		bool flag = true;
		if (s_onConditionFailed != null)
		{
			flag = s_onConditionFailed(failureMessage, owner);
		}
		if (flag)
		{
			UnityEngine.Debug.LogException(new UnityException(failureMessage), owner);
			if (!Application.isEditor)
			{
				UnityEngine.Debug.DebugBreak();
			}
			else
			{
				UnityEngine.Debug.Break();
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void SetConditionalDelegate(OnConditionFailed conditionalDelegate)
	{
		s_onConditionFailed = conditionalDelegate;
	}
}
