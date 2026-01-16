using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class PTXPDownloadManager
{
	private const string INCOMING_FOLDER = "grid_incoming";

	private List<string> m_currentlyDownloading = new List<string>();

	private MonoBehaviour m_auxBehaviour;

	public bool HasPendingDownloads
	{
		get
		{
			return m_currentlyDownloading.Count > 0;
		}
	}

	public void Initialise(MonoBehaviour auxBehaviour)
	{
		m_auxBehaviour = auxBehaviour;
		string path = Path.Combine(PTXPromo.Config.PersistentDataPath, "grid_incoming");
		if (Directory.Exists(path))
		{
			Directory.Delete(path, true);
		}
		Directory.CreateDirectory(path);
	}

	public void StartDownload(string localFileName, string localDestinationFolder, string uri, bool deleteDuplicateBeforeMoving, Action<bool> downloadCompleteCallback)
	{
		if (!m_currentlyDownloading.Contains(localFileName))
		{
			m_currentlyDownloading.Add(localFileName);
			m_auxBehaviour.StartCoroutine(DownloadFile(localFileName, localDestinationFolder, uri, deleteDuplicateBeforeMoving, downloadCompleteCallback));
		}
		else
		{
			PTXPromo.DebugLog("PTXPromoDownloadManager : File " + localFileName + " already being downloaded");
		}
	}

	public IEnumerator DownloadFile(string localFileName, string localDestinationFolder, string uri, bool deleteDuplicateBeforeMoving, Action<bool> downloadCompleteCallback)
	{
		string errorMessage = string.Empty;
		string localFolder = Path.Combine(PTXPromo.Config.PersistentDataPath, localDestinationFolder);
		if (!Directory.Exists(localFolder))
		{
			Directory.CreateDirectory(localFolder);
		}
		string localPathFileName = Path.Combine(localFolder, localFileName);
		string incomingFolder = Path.Combine(PTXPromo.Config.PersistentDataPath, "grid_incoming");
		string incomingPathFileName = Path.Combine(incomingFolder, localFileName);
		PTXPCrossPromoDownloader crossPromoDownloader = new PTXPCrossPromoDownloader(incomingPathFileName);
		using (UnityWebRequest www = new UnityWebRequest(uri))
		{
			www.downloadHandler = crossPromoDownloader;
			yield return www.Send();
			bool downloadSuccess = false;
			if (!www.isError)
			{
				PTXPromo.DebugLog("PTXPromoDownloadManager : Download success. Will move file to localDestination folder.");
				if (deleteDuplicateBeforeMoving && File.Exists(localPathFileName))
				{
					File.Delete(localPathFileName);
				}
				if (new FileInfo(incomingPathFileName).Length <= 1024)
				{
					PTXPromo.DebugLog(string.Format("PTXPromoDownloadManager : Message from server: {0}", File.ReadAllText(incomingPathFileName)));
					downloadSuccess = false;
					File.Delete(incomingPathFileName);
				}
				else
				{
					File.Move(incomingPathFileName, localPathFileName);
					downloadSuccess = true;
				}
			}
			else
			{
				errorMessage = "Asset bundle download error: " + www.error;
				PTXPromo.DebugLog(errorMessage);
				downloadSuccess = false;
				File.Delete(incomingPathFileName);
			}
			m_currentlyDownloading.Remove(localFileName);
			downloadCompleteCallback(downloadSuccess);
		}
	}
}
