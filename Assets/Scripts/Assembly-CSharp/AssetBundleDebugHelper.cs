using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class AssetBundleDebugHelper : MonoBehaviour
{
	private Text m_text;

	private void Start()
	{
		m_text = base.gameObject.GetComponent<Text>();
	}

	private void Update()
	{
		if (!(m_text != null))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0}\n", "1811822973");
		stringBuilder.AppendFormat("{0}\n", "com.sega.sonicboomandroid");
		stringBuilder.AppendLine(string.Empty);
		foreach (KeyValuePair<string, AssetBundleManager.AssetBundleRef> content in AssetBundleManager.Contents)
		{
			stringBuilder.AppendFormat("{0}\n", content.Key);
			stringBuilder.AppendFormat("\t- CRC : {0} .. isReady : {1}\n", content.Value.m_crc.ToString("X"), (content.Value.m_assetBundle != null).ToString());
			stringBuilder.AppendFormat("\t- isLatest : {0} .. loadInProgress : {1}\n", content.Value.m_isLatest.ToString(), content.Value.m_loadInProgress.ToString());
			stringBuilder.AppendLine(string.Empty);
		}
		m_text.text = stringBuilder.ToString();
	}
}
