using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using HLPlugin;
using UnityEngine;

public class HLPropertyStore
{
	private enum FileType
	{
		Primary = 0,
		Backup = 1
	}

	private enum State
	{
		None = 0,
		Loading = 1,
		Saving = 2,
		Reset = 3
	}

	private static string m_key;

	private static byte[] m_encryptionKey;

	public static byte[] InitialisationVector;

	private const string PropertyStore_SaveEvent = "OnPropertyStoreSave";

	private const string PropertyStore_LoadEvent = "OnPropertyStoreLoad";

	private static State s_currentState;

	public static HLPropertyList ActiveProperties { get; private set; }

	public static string FileName { get; private set; }

	public static byte SaveVersion { get; private set; }

	public static int UnencryptedSaveVersion { get; private set; }

	public static int ClientVersion { get; set; }

	public static string Key
	{
		get
		{
			return m_key;
		}
		set
		{
			m_key = value;
			byte[] bytes = Encoding.UTF8.GetBytes(m_key);
			string text = Convert.ToBase64String(bytes);
			m_encryptionKey = Encoding.UTF8.GetBytes(text.ToCharArray(), 0, 16);
		}
	}

	public static bool CanSave
	{
		get
		{
			return s_currentState == State.None;
		}
	}

	static HLPropertyStore()
	{
		m_key = string.Empty;
		m_encryptionKey = null;
		InitialisationVector = Encoding.UTF8.GetBytes("7%o18m'b~)mQD%o1");
		s_currentState = State.None;
		ActiveProperties = new HLPropertyList();
		FileName = "save";
		SaveVersion = 3;
		UnencryptedSaveVersion = 2;
		Key = "This should be changed";
	}

	private static byte[] Encrypt(string abtest)
	{
		using (AesManaged aesManaged = new AesManaged())
		{
			aesManaged.Key = m_encryptionKey;
			aesManaged.IV = InitialisationVector;
			aesManaged.Mode = CipherMode.CBC;
			aesManaged.BlockSize = 128;
			aesManaged.Padding = PaddingMode.Zeros;
			ICryptoTransform cryptoTransform = aesManaged.CreateEncryptor();
			byte[] bytes = Encoding.UTF8.GetBytes(abtest);
			return cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
		}
	}

	private static string Decrypt(byte[] ciphertext)
	{
		string text = null;
		using (AesManaged aesManaged = new AesManaged())
		{
			aesManaged.Key = m_encryptionKey;
			aesManaged.IV = InitialisationVector;
			aesManaged.Mode = CipherMode.CBC;
			aesManaged.BlockSize = 128;
			aesManaged.Padding = PaddingMode.Zeros;
			ICryptoTransform cryptoTransform = aesManaged.CreateDecryptor();
			return Encoding.UTF8.GetString(cryptoTransform.TransformFinalBlock(ciphertext, 0, ciphertext.Length));
		}
	}

	public static void Save()
	{
		if (s_currentState == State.None)
		{
			s_currentState = State.Saving;
			ActiveProperties.Properties.Clear();
			HLEventDispatch.GenerateEvent("OnPropertyStoreSave", ActiveProperties);
			SavePropertyData();
			s_currentState = State.None;
		}
	}

	public static void Load()
	{
		if (s_currentState == State.None)
		{
			s_currentState = State.Loading;
			bool flag = LoadPropertyData(FileType.Primary);
			if (!flag)
			{
				flag = LoadPropertyData(FileType.Backup);
			}
			if (!flag)
			{
				ActiveProperties.Properties.Clear();
			}
			HLEventDispatch.GenerateEvent("OnPropertyStoreLoad", ActiveProperties);
			s_currentState = State.None;
		}
	}

	public static void ResetState()
	{
		s_currentState = State.None;
	}

	public static void Reset()
	{
		if (s_currentState == State.None)
		{
			s_currentState = State.Reset;
			ActiveProperties.Properties.Clear();
			HLEventDispatch.GenerateEvent("OnPropertyStoreLoad", ActiveProperties);
			s_currentState = State.None;
		}
	}

	public static void DebugWipeSaveFile()
	{
		File.Delete(GetFilePath(FileType.Primary));
		File.Delete(GetFilePath(FileType.Backup));
	}

	public static string GetSaveFileAsWholeString()
	{
		string filePath = GetFilePath(FileType.Primary);
		using (TextReader textReader = File.OpenText(filePath))
		{
			return textReader.ReadToEnd();
		}
	}

	private static void SavePropertyData()
	{
		StringBuilder stringBuilder = new StringBuilder(string.Format("{0}\n{1}\n", ClientVersion, ActiveProperties.Properties.Count));
		foreach (HLPropertyList.Property property in ActiveProperties.Properties)
		{
			stringBuilder.AppendLine(property.m_nameCRC.ToString());
			stringBuilder.AppendLine(property.m_value);
		}
		byte[] array = Encrypt(stringBuilder.ToString());
		string filePath = GetFilePath(FileType.Primary);
		bool flag = false;
		bool flag2 = true;
		while (!flag)
		{
			try
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(File.OpenWrite(filePath)))
				{
					binaryWriter.Write(SaveVersion);
					binaryWriter.Write(array.Length);
					binaryWriter.Write(array, 0, array.Length);
				}
				flag = true;
				if (flag2)
				{
				}
			}
			catch (IOException)
			{
				if (flag2)
				{
					Resources.UnloadUnusedAssets();
					GC.Collect();
				}
				Thread.Sleep(10);
			}
			flag2 = false;
		}
		try
		{
			string filePath2 = GetFilePath(FileType.Backup);
			File.Copy(filePath, filePath2, true);
		}
		catch (IOException)
		{
		}
	}

	private static bool LoadPropertyData(FileType fileType)
	{
		string filePath = GetFilePath(fileType);
		if (!File.Exists(filePath))
		{
			return false;
		}
		using (FileStream fileStream = File.OpenRead(filePath))
		{
			int num = fileStream.ReadByte();
			if (num == SaveVersion)
			{
				return ParseSaveFileVersionEncrypted(fileStream);
			}
		}
		bool result = false;
		using (TextReader textReader = File.OpenText(filePath))
		{
			string text = textReader.ReadLine();
			if (text == null)
			{
				return false;
			}
			int result2 = 0;
			if (!int.TryParse(text, out result2) || result2 != UnencryptedSaveVersion)
			{
				return false;
			}
			result = false;
			if (result2 == 2)
			{
				string text2 = textReader.ReadLine();
				if (text2 == null)
				{
					return false;
				}
				int result3 = 0;
				if (!int.TryParse(text2, out result3) || result3 != ClientVersion)
				{
					return false;
				}
				result = ParseSaveFileVersion2(textReader);
			}
		}
		return result;
	}

	private static string GetFilePath(FileType fileType)
	{
		string text = null;
		if (fileType == FileType.Primary)
		{
			return string.Format("{0}/{1}", Application.persistentDataPath, FileName);
		}
		return string.Format("{0}/{1}-backup", Application.persistentDataPath, FileName);
	}

	private static uint GenerateContentCRC(string contentToHash)
	{
		StringBuilder stringBuilder = new StringBuilder(contentToHash);
		stringBuilder.Append(Key);
		stringBuilder.Append(Utils.GetDeviceId());
		string crcSource = stringBuilder.ToString();
		return HLCRC32.Generate(crcSource, HLCRC32.Case.AsIs);
	}

	private static bool ParseSaveFileVersion2(TextReader textReader)
	{
		string text = textReader.ReadLine();
		if (text == null)
		{
			return false;
		}
		string text2 = textReader.ReadLine();
		if (text2 == null)
		{
			return false;
		}
		int result = 0;
		if (!int.TryParse(text, out result))
		{
			return false;
		}
		uint result2 = 0u;
		if (!uint.TryParse(text2, out result2))
		{
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder();
		ActiveProperties.Properties.Clear();
		ActiveProperties.Properties.Capacity = result;
		for (int i = 0; i < result; i++)
		{
			string text3 = textReader.ReadLine();
			string text4 = textReader.ReadLine();
			if (text3 == null || text4 == null)
			{
				return false;
			}
			stringBuilder.AppendLine(text3);
			stringBuilder.AppendLine(text4);
			uint result3 = 0u;
			if (!uint.TryParse(text3, out result3))
			{
				return false;
			}
			ActiveProperties.AddProperty(null, result3, text4);
		}
		string contentToHash = stringBuilder.ToString();
		uint num = GenerateContentCRC(contentToHash);
		if (num != result2)
		{
			return false;
		}
		return true;
	}

	private static bool ParseSaveFileVersionEncrypted(FileStream stream)
	{
		using (BinaryReader binaryReader = new BinaryReader(stream))
		{
			int count = binaryReader.ReadInt32();
			byte[] ciphertext = binaryReader.ReadBytes(count);
			string text = Decrypt(ciphertext);
			int num = text.IndexOf('\n', 0);
			if (num == -1)
			{
				return false;
			}
			string text2 = text.Substring(0, num);
			if (text2 == null)
			{
				return false;
			}
			int result = 0;
			if (!int.TryParse(text2, out result) || result != ClientVersion)
			{
				return false;
			}
			int num2 = num + 1;
			int num3 = text.IndexOf('\n', num2);
			if (num3 == -1)
			{
				return false;
			}
			string text3 = text.Substring(num2, num3 - num2);
			if (text3 == null)
			{
				return false;
			}
			int result2 = 0;
			if (!int.TryParse(text3, out result2))
			{
				return false;
			}
			int num4 = num3 + 1;
			string text4 = text.Substring(num4, text.Length - num4);
			string[] array = text4.Replace("\r\n", "\n").Split('\n');
			ActiveProperties.Properties.Clear();
			ActiveProperties.Properties.Capacity = result2;
			for (int i = 0; i < result2; i++)
			{
				string text5 = array[i * 2];
				string text6 = array[i * 2 + 1];
				if (text5 == null || text6 == null)
				{
					return false;
				}
				uint result3 = 0u;
				if (!uint.TryParse(text5, out result3))
				{
					return false;
				}
				ActiveProperties.AddProperty(null, result3, text6);
			}
		}
		return true;
	}
}
