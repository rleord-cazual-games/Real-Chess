using System;
using UnityEngine;

namespace SonicDash.Utils
{
	public class Tweens : MonoBehaviour
	{
		public enum Method
		{
			Linear = 0,
			EaseIn = 1,
			EaseOut = 2,
			EaseInOut = 3,
			BounceIn = 4,
			BounceOut = 5
		}

		public static float Sample(Method method, float ratio)
		{
			return Sample(method, ratio, false);
		}

		public static float Sample(Method method, float ratio, bool steeperCurves)
		{
			float num = Mathf.Clamp01(ratio);
			switch (method)
			{
			case Method.EaseIn:
				num = 1f - Mathf.Sin((float)Math.PI / 2f * (1f - num));
				if (steeperCurves)
				{
					num *= num;
				}
				break;
			case Method.EaseOut:
				num = Mathf.Sin((float)Math.PI / 2f * num);
				if (steeperCurves)
				{
					num = 1f - num;
					num = 1f - num * num;
				}
				break;
			case Method.EaseInOut:
				num -= Mathf.Sin(num * ((float)Math.PI * 2f)) / ((float)Math.PI * 2f);
				if (steeperCurves)
				{
					num = num * 2f - 1f;
					float num2 = Mathf.Sign(num);
					num = 1f - Mathf.Abs(num);
					num = 1f - num * num;
					num = num2 * num * 0.5f + 0.5f;
				}
				break;
			case Method.BounceIn:
				num = BounceLogic(num);
				break;
			case Method.BounceOut:
				num = 1f - BounceLogic(1f - num);
				break;
			}
			return num;
		}

		private static float BounceLogic(float val)
		{
			val = ((val < 0.363636f) ? (7.5685f * val * val) : ((val < 0.727272f) ? (7.5625f * (val -= 0.545454f) * val + 0.75f) : ((!(val < 0.90909f)) ? (7.5625f * (val -= 0.9545454f) * val + 63f / 64f) : (7.5625f * (val -= 0.818181f) * val + 0.9375f))));
			return val;
		}
	}
}
