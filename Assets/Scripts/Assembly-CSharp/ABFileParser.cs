using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

public static class ABFileParser
{
	public static byte[] Key = Encoding.UTF8.GetBytes("3Gn_3CNrc0\"'Prc0");

	public static byte[] InitialisationVector = Encoding.UTF8.GetBytes("7%o18m'b~)mQD%o1");

	public static string DecryptABTest(byte[] ciphertext)
	{
		string text = null;
		using (AesManaged aesManaged = new AesManaged())
		{
			aesManaged.Key = Key;
			aesManaged.IV = InitialisationVector;
			aesManaged.Mode = CipherMode.CBC;
			aesManaged.BlockSize = 128;
			aesManaged.Padding = PaddingMode.Zeros;
			ICryptoTransform cryptoTransform = aesManaged.CreateDecryptor();
			return Encoding.UTF8.GetString(cryptoTransform.TransformFinalBlock(ciphertext, 0, ciphertext.Length));
		}
	}

	public static byte[] EncryptABTest(string abtest)
	{
		byte[] array = null;
		using (AesManaged aesManaged = new AesManaged())
		{
			aesManaged.Key = Key;
			aesManaged.IV = InitialisationVector;
			aesManaged.Mode = CipherMode.CBC;
			aesManaged.BlockSize = 128;
			aesManaged.Padding = PaddingMode.Zeros;
			ICryptoTransform cryptoTransform = aesManaged.CreateEncryptor();
			byte[] bytes = Encoding.UTF8.GetBytes(abtest);
			return cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
		}
	}

	public static ABTesting.ABObject[] ParseABTestFile(byte[] file)
	{
		try
		{
			string text = DecryptABTest(file);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return ParseUnencryptedABTestFile(text);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static ABTesting.ABObject[] ParseUnencryptedABTestFile(string abTestFile)
	{
		List<ABTesting.ABObject> list = new List<ABTesting.ABObject>();
		HLNetObjectMap hLNetObjectMap = HLNetJSONSerializer.Decode<HLNetObjectMap>(abTestFile);
		if (hLNetObjectMap == null)
		{
			return list.ToArray();
		}
		foreach (DictionaryEntry item in hLNetObjectMap)
		{
			ABTesting.ABObject aBObject = new ABTesting.ABObject((string)item.Key);
			list.Add(aBObject);
			HLNetObjectMap hLNetObjectMap2 = (HLNetObjectMap)item.Value;
			foreach (DictionaryEntry item2 in hLNetObjectMap2)
			{
				ABTesting.ABComponent aBComponent = new ABTesting.ABComponent();
				aBObject.m_components.Add(aBComponent);
				HLNetObjectMap hLNetObjectMap3 = (HLNetObjectMap)item2.Value;
				foreach (DictionaryEntry item3 in hLNetObjectMap3)
				{
					string text = (string)item3.Key;
					if (text == "component_type")
					{
						aBComponent.m_componentType = (string)item3.Value;
						continue;
					}
					if (text == "component_index")
					{
						aBComponent.m_componentIndex = (int)(long)item3.Value;
						continue;
					}
					HLNetObjectMap hLNetObjectMap4 = (HLNetObjectMap)item3.Value;
					string propertyValue = (string)hLNetObjectMap4["value"];
					DateTime? endTime = null;
					if (hLNetObjectMap4.ContainsKey("endTime"))
					{
						endTime = DateTime.ParseExact((string)hLNetObjectMap4["endTime"], "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
					}
					string expiredValue = null;
					if (hLNetObjectMap4.ContainsKey("expiredValue"))
					{
						expiredValue = (string)hLNetObjectMap4["expiredValue"];
					}
					aBComponent.m_properties.Add(new ABTesting.PropertyOverride(text, propertyValue, endTime, expiredValue));
				}
			}
		}
		return list.ToArray();
	}
}
