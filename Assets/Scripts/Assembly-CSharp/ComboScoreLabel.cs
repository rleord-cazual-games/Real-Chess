using UnityEngine;
using UnityEngine.UI;

public class ComboScoreLabel : MonoBehaviour
{
	private Text m_text;

	[DefaultPropertyValue("2001")]
	public string Score { get; set; }

	private void Awake()
	{
		m_text = GetComponent<Text>();
	}

	private void OnEnable()
	{
		m_text.text = Score.ToString();
	}

	public void Deactivate()
	{
		base.gameObject.SetActive(false);
	}
}
