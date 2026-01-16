using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace HLPlugin
{
	public class Utils
	{
		public static void Init()
		{
		}

		public static bool IsDeviceAdIdReady()
		{
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.HLUtils");
				return androidJavaClass.CallStatic<bool>("DeviceIdReady", new object[0]);
			}
			catch (AndroidJavaException)
			{
			}
			return false;
		}

		public static string GetDeviceAdId()
		{
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.HLUtils");
				return androidJavaClass.CallStatic<string>("GetDeviceID", new object[0]);
			}
			catch (AndroidJavaException)
			{
			}
			return GetDeviceId();
		}

		public static string GetDeviceId()
		{
			return GenerateDeviceUniqueIdentifier(false);
		}

		public static string GetDeviceIdBackup()
		{
			return SystemInfo.deviceUniqueIdentifier;
		}

		public static string GetDeviceLocale()
		{
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.HLUtils");
				return androidJavaClass.CallStatic<string>("GetCurrentLocaleString", new object[0]);
			}
			catch (AndroidJavaException)
			{
			}
			return "en_US";
		}

		public static string GetDeviceLanguageCode()
		{
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.HLUtils");
				return androidJavaClass.CallStatic<string>("GetCurrentLanguageCode", new object[0]);
			}
			catch (AndroidJavaException)
			{
			}
			return "en";
		}

		public static string GetDeviceOS()
		{
			return SystemInfo.operatingSystem;
		}

		public static string GetPushNotificationToken()
		{
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.ActivityGame");
				return androidJavaClass.CallStatic<string>("GetGCMToken", new object[0]);
			}
			catch (AndroidJavaException)
			{
			}
			return string.Empty;
		}

		public static bool IsPushNotificationTokenAvailable()
		{
			string pushNotificationToken = GetPushNotificationToken();
			return pushNotificationToken.Length > 1;
		}

		public static void OpenAppSettings()
		{
		}

		public static bool AreNotificationsEnabled()
		{
			return true;
		}

		public static string GetClientCode()
		{
			return "0,0";
		}

		private static string GetMd5Hash(string input)
		{
			if (input == string.Empty)
			{
				return string.Empty;
			}
			MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] array = mD5CryptoServiceProvider.ComputeHash(Encoding.Default.GetBytes(input));
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("x2"));
			}
			return stringBuilder.ToString();
		}

		private static string GenerateDeviceUniqueIdentifier(bool oldBehavior)
		{
			string text = string.Empty;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.content.Context");
			string text2 = androidJavaClass2.GetStatic<string>("TELEPHONY_SERVICE");
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getSystemService", new object[1] { text2 });
			bool flag = false;
			try
			{
				text = androidJavaObject2.Call<string>("getDeviceId", new object[0]);
			}
			catch (Exception)
			{
				flag = true;
			}
			if (text == null)
			{
				text = string.Empty;
			}
			if ((flag && !oldBehavior) || (!flag && text == string.Empty && oldBehavior))
			{
				AndroidJavaClass androidJavaClass3 = new AndroidJavaClass("android.provider.Settings$Secure");
				string text3 = androidJavaClass3.GetStatic<string>("ANDROID_ID");
				AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("getContentResolver", new object[0]);
				text = androidJavaClass3.CallStatic<string>("getString", new object[2] { androidJavaObject3, text3 });
				if (text == null)
				{
					text = string.Empty;
				}
			}
			if (text == string.Empty)
			{
				string text4 = "00000000000000000000000000000000";
				try
				{
					StreamReader streamReader = new StreamReader("/sys/class/net/wlan0/address");
					text4 = streamReader.ReadLine();
					streamReader.Close();
				}
				catch (Exception)
				{
				}
				text = text4.Replace(":", string.Empty);
			}
			return GetMd5Hash(text);
		}
	}
}
