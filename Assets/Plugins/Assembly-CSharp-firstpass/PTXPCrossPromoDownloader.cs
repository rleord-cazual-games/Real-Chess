using System.IO;
using UnityEngine.Networking;

internal class PTXPCrossPromoDownloader : DownloadHandlerScript
{
	private string m_targetFilePath;

	private Stream m_fileStream;

	public PTXPCrossPromoDownloader(string targetFilePath)
		: base(new byte[4096])
	{
		m_targetFilePath = targetFilePath;
	}

	protected override void ReceiveContentLength(int contentLength)
	{
		base.ReceiveContentLength(contentLength);
	}

	protected override float GetProgress()
	{
		return base.GetProgress();
	}

	protected override bool ReceiveData(byte[] data, int dataLength)
	{
		if (m_fileStream == null)
		{
			m_fileStream = File.OpenWrite(m_targetFilePath);
		}
		m_fileStream.Write(data, 0, dataLength);
		return true;
	}

	protected override void CompleteContent()
	{
		m_fileStream.Close();
	}
}
