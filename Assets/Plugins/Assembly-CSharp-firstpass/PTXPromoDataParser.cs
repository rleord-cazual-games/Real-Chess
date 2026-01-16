using System;
using System.Collections.Generic;
using PTXPMiniJSON;
using UnityEngine;

public static class PTXPromoDataParser
{
	private static object FindProperty(Dictionary<string, object> dic, string propertyName)
	{
		string text = propertyName;
		text += "-android";
		object value = null;
		dic.TryGetValue(text, out value);
		if (value == null)
		{
			dic.TryGetValue(propertyName, out value);
		}
		return value;
	}

	private static bool GetPropertyAsBool(Dictionary<string, object> dic, string propertyName, bool defaultValue)
	{
		object obj = FindProperty(dic, propertyName);
		if (obj == null)
		{
			return defaultValue;
		}
		int num = Convert.ToInt32(obj.ToString());
		return num != 0;
	}

	private static int GetPropertyAsInt(Dictionary<string, object> dic, string propertyName, int defaultValue)
	{
		object obj = FindProperty(dic, propertyName);
		if (obj == null)
		{
			return defaultValue;
		}
		return Convert.ToInt32(obj.ToString());
	}

	private static string GetPropertyAsString(Dictionary<string, object> dic, string propertyName)
	{
		object obj = FindProperty(dic, propertyName);
		if (obj == null)
		{
			return null;
		}
		return obj.ToString();
	}

	private static List<object> GetPropertyAsObjList(Dictionary<string, object> dic, string propertyName)
	{
		object obj = FindProperty(dic, propertyName);
		if (obj == null)
		{
			return null;
		}
		return obj as List<object>;
	}

	private static Dictionary<string, object> GetPropertyAsDic(Dictionary<string, object> dic, string propertyName)
	{
		object obj = FindProperty(dic, propertyName);
		if (obj == null)
		{
			return null;
		}
		return obj as Dictionary<string, object>;
	}

	public static PTXPromoMetaData ParseMetadata(string downloadedMetadata)
	{
		Dictionary<string, object> dictionary = null;
		dictionary = Json.Deserialize(downloadedMetadata) as Dictionary<string, object>;
		if (dictionary == null)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : Invalid JSON");
			return null;
		}
		Dictionary<string, object> propertyAsDic = GetPropertyAsDic(dictionary, PTXPromo.Config.RouterPropertyName);
		if (propertyAsDic == null)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : missing " + PTXPromo.Config.RouterPropertyName);
			return null;
		}
		string text = ParseVersionRouter(propertyAsDic);
		if (string.IsNullOrEmpty(text))
		{
			PTXPromo.DebugLog("PTXPromoDataParser : missing metaRoot specified from " + PTXPromo.Config.RouterPropertyName);
			return null;
		}
		Dictionary<string, object> propertyAsDic2 = GetPropertyAsDic(dictionary, propertyAsDic[text].ToString());
		if (propertyAsDic2 == null)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : missing metaRoot: " + text);
			return null;
		}
		PTXPromoMetaData pTXPromoMetaData = new PTXPromoMetaData();
		pTXPromoMetaData.IsSystemEnabled = GetPropertyAsBool(propertyAsDic2, "SystemEnabled", false);
		pTXPromoMetaData.launchButtonMeta.FirstAd = GetPropertyAsString(propertyAsDic2, "FirstAd");
		pTXPromoMetaData.PressToPlayString = FindPressToPlayString(dictionary, PTXPromo.Config.LanguageId);
		List<object> propertyAsObjList = GetPropertyAsObjList(propertyAsDic2, "Ads");
		if (propertyAsObjList == null)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : missing Ads array in metaRoot " + text);
			return null;
		}
		List<PTXPromoAd> list = new List<PTXPromoAd>();
		foreach (object item in propertyAsObjList)
		{
			string text2 = item.ToString();
			Dictionary<string, object> propertyAsDic3 = GetPropertyAsDic(dictionary, text2);
			if (propertyAsDic3 == null)
			{
				PTXPromo.DebugLog("PTXPromoDataParser : missing ad " + text2 + " in metaRoot " + text);
				continue;
			}
			PTXPromoAd pTXPromoAd = ParseAdData(text2, propertyAsDic3);
			if (pTXPromoAd != null)
			{
				list.Add(pTXPromoAd);
			}
		}
		pTXPromoMetaData.allAds = list.ToArray();
		return pTXPromoMetaData;
	}

	private static string ParseVersionRouter(Dictionary<string, object> vRouter)
	{
		List<string> list = new List<string>(vRouter.Keys);
		string text = null;
		Version version = null;
		foreach (string item in list)
		{
			Version version2 = new Version(item);
			int num = version2.CompareTo(PTXPromo.Config.AppVersion);
			if (num == 0)
			{
				text = item;
				break;
			}
			if (num < 0)
			{
				if (version == null)
				{
					text = item;
					version = version2;
				}
				else if (version2.CompareTo(version) > 0)
				{
					text = item;
					version = version2;
				}
			}
		}
		PTXPromo.DebugLog("PTXPromoDataParser.ParseVersionRouter decided on: " + text + " which equates to : " + vRouter[text]);
		return text;
	}

	private static PTXPromoAd ParseAdData(string adName, Dictionary<string, object> adData)
	{
		if (!GetPropertyAsBool(adData, "enabled", false))
		{
			PTXPromo.DebugLog("PTXPromoDataParser : ad not enabled: " + adName);
			return null;
		}
		string propertyAsString = GetPropertyAsString(adData, "storelink");
		if (string.IsNullOrEmpty(propertyAsString))
		{
			PTXPromo.DebugLog("PTXPromoDataParser : missing storelink property in ad " + adName);
			return null;
		}
		Dictionary<string, object> propertyAsDic = GetPropertyAsDic(adData, "iconimage");
		if (propertyAsDic == null)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : missing iconimage in ad " + adName);
			return null;
		}
		PTXPromoTexture pTXPromoTexture = ParseTexture(propertyAsDic);
		if (pTXPromoTexture == null)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : no iconimage found in ad " + adName);
			return null;
		}
		List<object> propertyAsObjList = GetPropertyAsObjList(adData, "mainimages");
		if (propertyAsObjList == null)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : missing mainimages in ad " + adName);
			return null;
		}
		if (propertyAsObjList.Count == 0)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : no mainimages found in ad " + adName);
			return null;
		}
		PTXPromoTexture pTXPromoTexture2 = ParseMainImage(propertyAsObjList);
		if (pTXPromoTexture2 == null)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : no mainimages found in ad " + adName);
			return null;
		}
		return new PTXPromoAd(adName, pTXPromoTexture, pTXPromoTexture2, propertyAsString);
	}

	private static PTXPromoTexture ParseTexture(Dictionary<string, object> texData)
	{
		int propertyAsInt = GetPropertyAsInt(texData, "width", 0);
		int propertyAsInt2 = GetPropertyAsInt(texData, "height", 0);
		if (propertyAsInt == 0 || propertyAsInt2 == 0)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : ad is missing width and height information");
			return null;
		}
		string propertyAsString = GetPropertyAsString(texData, "url");
		if (string.IsNullOrEmpty(propertyAsString))
		{
			PTXPromo.DebugLog("PTXPromoDataParser : ad is missing url");
			return null;
		}
		return new PTXPromoTexture(propertyAsString, new Vector2(propertyAsInt, propertyAsInt2));
	}

	private static PTXPromoTexture ParseMainImage(List<object> mainImages)
	{
		float num = Screen.width;
		float num2 = Screen.height;
		float num3 = (float)Math.Round(num2 / num, 2);
		PTXPromoTexture pTXPromoTexture = null;
		float num4 = 0f;
		float num5 = 0f;
		foreach (object mainImage in mainImages)
		{
			PTXPromoTexture pTXPromoTexture2 = ParseTexture(mainImage as Dictionary<string, object>);
			if (pTXPromoTexture2 != null)
			{
				float x = pTXPromoTexture2.Resolution.x;
				float y = pTXPromoTexture2.Resolution.y;
				float num6 = (float)Math.Round(y / x, 2);
				if (num6 == num3 && x == num && y == num2)
				{
					return pTXPromoTexture2;
				}
				bool flag = Mathf.Abs(num3 - num6) < Mathf.Abs(num3 - num5);
				bool flag2 = Mathf.Abs(num2 - y) < Mathf.Abs(num2 - num4);
				if (pTXPromoTexture == null || flag || (num6 == num5 && flag2))
				{
					num4 = y;
					num5 = num6;
					pTXPromoTexture = pTXPromoTexture2;
				}
			}
		}
		return pTXPromoTexture;
	}

	private static string FindPressToPlayString(Dictionary<string, object> metaData, string languageID)
	{
		Dictionary<string, object> propertyAsDic = GetPropertyAsDic(metaData, "PressToPlayString");
		if (propertyAsDic == null)
		{
			PTXPromo.DebugLog("PTXPromoDataParser : missing PressToPlayString localised strings");
			return null;
		}
		string propertyAsString = GetPropertyAsString(propertyAsDic, languageID);
		if (string.IsNullOrEmpty(propertyAsString))
		{
			propertyAsString = GetPropertyAsString(propertyAsDic, "default");
		}
		return propertyAsString;
	}
}
