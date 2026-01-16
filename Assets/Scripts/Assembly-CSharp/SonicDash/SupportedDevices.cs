using UnityEngine;

namespace SonicDash
{
	public class SupportedDevices : MonoSingleton<SupportedDevices>
	{
		public enum Type
		{
			iUnsupported = 0,
			iPhone4 = 1,
			iPad2 = 2,
			iPadMini1 = 3,
			iPhone4S = 4,
			iPad3 = 5,
			iPhone5 = 6,
			iPod5 = 7,
			iPad4 = 8,
			iPadAir = 9,
			iPadMini2 = 10,
			iPhone5S = 11,
			iPhone5C = 12,
			iPhone6 = 13,
			iPhone6Plus = 14,
			iFuture = 15,
			AndroidHi = 16,
			AndroidMid = 17,
			AndroidLo = 18,
			AndroidUltraLo = 19
		}

		private static Type? m_androidType;

		[SerializeField]
		private Type m_testAsDevice = Type.iPhone6Plus;

		[SerializeField]
		private int m_androidUltraLowMemoryCutOff = 300;

		public static Type getCurrentDeviceType()
		{
			if (!m_androidType.HasValue)
			{
				m_androidType = DetectAndroidType();
			}
			return m_androidType.Value;
		}

		private static Type? DetectOverrideTypeForDevice(string model)
		{
			if (model == null)
			{
				return null;
			}
			if (model.Contains("GT-I9500") || model.Contains("GT-I9505") || model.Contains("GT-I9505X") || model.Contains("GT-I9506") || model.Contains("GT-I9507") || model.Contains("GT-I9507V") || model.Contains("GT-I9508") || model.Contains("GT-I9508C") || model.Contains("GT-I9508V") || model.Contains("GT-I9515") || model.Contains("GT-I9515L") || model.Contains("SAMSUNG-SGH-I337") || model.Contains("SAMSUNG-SGH-I337Z") || model.Contains("SC-04E") || model.Contains("SCH-I545") || model.Contains("SCH-I545L") || model.Contains("SCH-I545PP") || model.Contains("SCH-I959") || model.Contains("SCH-R970") || model.Contains("SCH-R970C") || model.Contains("SCH-R970X") || model.Contains("SGH-I337M") || model.Contains("SGH-M919") || model.Contains("SGH-M919V") || model.Contains("SGH-S970G") || model.Contains("SHV-E300K") || model.Contains("SHV-E300L") || model.Contains("SHV-E300S") || model.Contains("SHV-E330K") || model.Contains("SHV-E330L") || model.Contains("SM-S975L") || model.Contains("SPH-L720") || model.Contains("SPH-L720T"))
			{
				return Type.AndroidMid;
			}
			if (model.Contains("GT-N7100") || model.Contains("GT-N7100T") || model.Contains("GT-N7102") || model.Contains("GT-N7102i") || model.Contains("GT-N7105") || model.Contains("GT-N7105T") || model.Contains("GT-N7108") || model.Contains("GT-N7108D") || model.Contains("SAMSUNG-SGH-I317") || model.Contains("SC-02E") || model.Contains("SCH-I605") || model.Contains("SCH-N719") || model.Contains("SCH-R950") || model.Contains("SGH-I317M") || model.Contains("SGH-T889") || model.Contains("SGH-T889V") || model.Contains("SHV-E250K") || model.Contains("SHV-E250L") || model.Contains("SHV-E250S") || model.Contains("SPH-L900"))
			{
				return Type.AndroidMid;
			}
			if (model.Contains("Nexus 7"))
			{
				if (SystemInfo.systemMemorySize <= 1536)
				{
					return Type.AndroidLo;
				}
				return Type.AndroidMid;
			}
			return null;
		}

		private static Type DetectAndroidType()
		{
			Type? type = DetectOverrideTypeForDevice(SystemInfo.deviceModel);
			if (type.HasValue)
			{
				return type.Value;
			}
			int systemMemorySize = SystemInfo.systemMemorySize;
			if (systemMemorySize < MonoSingleton<SupportedDevices>.Instance.m_androidUltraLowMemoryCutOff)
			{
				return Type.AndroidUltraLo;
			}
			int graphicsShaderLevel = SystemInfo.graphicsShaderLevel;
			if (systemMemorySize <= 1536 || graphicsShaderLevel <= 20)
			{
				return Type.AndroidLo;
			}
			if (SystemInfo.processorCount < 4 && !SystemInfo.graphicsDeviceVersion.Contains("3.1") && !SystemInfo.graphicsDeviceVersion.Contains("3.2"))
			{
				return Type.AndroidMid;
			}
			return Type.AndroidHi;
		}
	}
}
