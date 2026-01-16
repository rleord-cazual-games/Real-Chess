using System;

namespace SonicDash.Utils
{
	public class EnumUtilities
	{
		public static T AdjustValue<T>(T initialValue, int adjustBy) where T : struct, IConvertible
		{
			int num = Enum.GetNames(typeof(T)).Length;
			int num2 = (int)(object)initialValue;
			num2 = (num2 + adjustBy) % num;
			if (num2 < 0)
			{
				num2 += num;
			}
			return (T)(object)num2;
		}

		public static void AdjustValue<T>(ref T enumValue, int adjustBy) where T : struct, IConvertible
		{
			enumValue = AdjustValue(enumValue, adjustBy);
		}

		public static T Parse<T>(string enumName)
		{
			return (T)Enum.Parse(typeof(T), enumName);
		}

		public static T SafeParse<T>(string enumName)
		{
			try
			{
				return (T)Enum.Parse(typeof(T), enumName);
			}
			catch
			{
				return (T)(object)0;
			}
		}

		public static int GetCount<T>()
		{
			return Enum.GetNames(typeof(T)).Length;
		}

		public static string[] GetNames<T>()
		{
			return Enum.GetNames(typeof(T));
		}

		public static T[] GetValues<T>()
		{
			return Enum.GetValues(typeof(T)) as T[];
		}

		public static T[] ToArray<T>()
		{
			return Enum.GetValues(typeof(T)) as T[];
		}
	}
}
