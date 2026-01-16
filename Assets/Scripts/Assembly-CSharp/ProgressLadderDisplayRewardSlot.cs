using SonicDash.Progress;
using UnityEngine;
using UnityEngine.UI;

public class ProgressLadderDisplayRewardSlot : MonoBehaviour
{
	[SerializeField]
	public ProgressLadderManager.RewardType m_rewardType;

	[SerializeField]
	public string m_name = "Slot_0";

	[SerializeField]
	public Image m_image;

	[SerializeField]
	public Text m_text;

	public void SetText(string text)
	{
		if (text != null)
		{
			m_text.text = text;
		}
		else
		{
			m_text.text = string.Empty;
		}
	}

	public void SetImage(Sprite sprite)
	{
		if (m_image != null)
		{
			m_image.sprite = sprite;
		}
	}
}
