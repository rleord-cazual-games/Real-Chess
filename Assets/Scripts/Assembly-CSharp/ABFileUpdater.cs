using System;
using System.Collections;
using System.IO;
using UnityEngine;

public class ABFileUpdater : MonoSingleton<ABFileUpdater>
{
	private const string FileName = "LocalABTest";

	[SerializeField]
	private string m_localOverrideFile;

	private static DateTime? s_timeToUpdate;

	public static bool IsUpToDate { get; private set; }

	public static IEnumerator RequestFileFromServer(string baseURL, string cohort)
	{
		string serverFileLocation = baseURL + cohort + ".json";
		serverFileLocation = serverFileLocation.Replace(" ", "%20");
		if (string.IsNullOrEmpty(cohort))
		{
			MonoSingleton<ABFileUpdater>.Instance.GetLocalABFile();
			yield break;
		}
		WWW fileDownloadRequest = new WWW(serverFileLocation);
		yield return fileDownloadRequest;
		if (fileDownloadRequest.error != null)
		{
			MonoSingleton<ABFileUpdater>.Instance.GetLocalABFile();
			yield break;
		}
		string path = string.Format("{0}/{1}", Application.persistentDataPath, "LocalABTest");
		File.WriteAllBytes(path, fileDownloadRequest.bytes);
		s_timeToUpdate = ABTesting.SetOverrides(ABFileParser.ParseABTestFile(fileDownloadRequest.bytes));
		IsUpToDate = true;
	}

	private void GetLocalABFile()
	{
		string path = string.Format("{0}/{1}", Application.persistentDataPath, "LocalABTest");
		if (File.Exists(path))
		{
			byte[] file = File.ReadAllBytes(path);
			s_timeToUpdate = ABTesting.SetOverrides(ABFileParser.ParseABTestFile(file));
		}
		else
		{
			ABTesting.SetOverrides(null);
		}
	}

	private void Update()
	{
		DateTime? dateTime = s_timeToUpdate;
		if (dateTime.HasValue)
		{
			DateTime? dateTime2 = s_timeToUpdate;
			if ((dateTime2.Value - HLTime.GetCurrentTime().CurrentTime).TotalSeconds <= 0.0)
			{
				s_timeToUpdate = ABTesting.ApplyAllOverrides();
			}
		}
	}
}
