using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

internal class CTNet
{
	public class Status
	{
		private const int first = 0;

		public const int OK = 0;

		public const int BadHandshake = 1;

		public const int NotEnoughCurrency = 2;

		public const int UnsupportedVersion = 3;

		public const int PlayerStateConflict = 4;

		public const int NotFound = 5;

		public const int ClaimedByMe = 6;

		public const int ClaimedByOther = 7;

		public const int ServerBusy = 9;
	}

	public const int Version = 23;

	private static string m_authenticationToken;

	private static long m_localPlayerId = -1L;

	private static bool m_useClientCompression = true;

	private static string m_dumpFile = "/ctnet_log.txt";

	public static string BaseURL
	{
		get
		{
			return ServerURLs.MainServer;
		}
	}

	public static string AuthenticationToken
	{
		get
		{
			return m_authenticationToken;
		}
		set
		{
			m_authenticationToken = value;
		}
	}

	public static long LocalPlayerId
	{
		get
		{
			return m_localPlayerId;
		}
		set
		{
			m_localPlayerId = value;
		}
	}

	public static bool IsLoggedIn
	{
		get
		{
			return m_authenticationToken != null;
		}
	}

	public static bool UseClientCompression
	{
		get
		{
			return m_useClientCompression;
		}
		set
		{
			m_useClientCompression = value;
		}
	}

	public static void InitLogJSON()
	{
		if (HLBuildConfiguration.Current == HLBuildConfiguration.Build.Distribution)
		{
			return;
		}
		try
		{
			string path = Application.persistentDataPath + m_dumpFile;
			using (StreamWriter streamWriter = new StreamWriter(path, false))
			{
				streamWriter.WriteLine("Log started at " + DateTime.Now.ToLongTimeString());
				streamWriter.WriteLine("BaseURL: " + ServerURLs.MainServer);
				streamWriter.Close();
			}
			string path2 = Application.persistentDataPath + "/json/";
			if (!Directory.Exists(path2))
			{
				Directory.CreateDirectory(path2);
			}
		}
		catch (Exception)
		{
		}
	}

	public static void LogJSON(string Op, string jsonText)
	{
		if (HLBuildConfiguration.Current == HLBuildConfiguration.Build.Distribution)
		{
			return;
		}
		try
		{
			string path = Application.persistentDataPath + m_dumpFile;
			using (StreamWriter streamWriter = new StreamWriter(path, true))
			{
				string text = "[" + Op + "] ";
				streamWriter.WriteLine("\n" + text + "=========================================================================".Substring(text.Length));
				streamWriter.WriteLine(jsonText);
				streamWriter.Close();
			}
		}
		catch (Exception)
		{
		}
	}

	public static void RecordJSON(string requestName, string jsonText)
	{
		if (HLBuildConfiguration.Current == HLBuildConfiguration.Build.Distribution)
		{
			return;
		}
		try
		{
			string path = Application.persistentDataPath + "/json/" + requestName + ".json";
			using (StreamWriter streamWriter = new StreamWriter(path, false))
			{
				streamWriter.WriteLine(jsonText);
				streamWriter.Close();
			}
		}
		catch (Exception)
		{
		}
	}

	public static string GetLogFileAsWholeString()
	{
		if (HLBuildConfiguration.Current != HLBuildConfiguration.Build.Distribution)
		{
			string path = Application.persistentDataPath + m_dumpFile;
			using (TextReader textReader = File.OpenText(path))
			{
				return textReader.ReadToEnd();
			}
		}
		return "Use BUILD_DEVELOPMENT";
	}

	public static HLNetHTTPRequest CreatePostRequest(string url, string jsonString, bool authHeader)
	{
		bool isCompressed = false;
		int length = jsonString.Length;
		jsonString = HLNetCrypto.Encode(jsonString, out isCompressed);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (authHeader)
		{
			dictionary["HL-Auth"] = AuthenticationToken;
		}
		if (isCompressed)
		{
			dictionary["HL-Ctrl"] = length.ToString();
		}
		return HLNetHTTPRequest.CreatePostRequest(url, jsonString, dictionary);
	}

	public static HLNetHTTPRequest CreateGetRequest(string url)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["HL-Auth"] = AuthenticationToken;
		return HLNetHTTPRequest.CreateGetRequest(url, dictionary);
	}
}
