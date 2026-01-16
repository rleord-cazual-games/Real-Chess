using Hardlight.Localisation;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	[RequireComponent(typeof(Text))]
	public class RedStarRingsLabel : MonoBehaviour
	{
		private Text m_Text;

		private void OnEnable()
		{
			if (m_Text == null)
			{
				m_Text = GetComponent<Text>();
			}
			UpdateText();
		}

		private void UpdateText()
		{
			if (MonoSingleton<PowerUpManager>.Instance != null)
			{
				string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.RED_STAR_RING_DAILY_GOAL);
				m_Text.text = string.Format(format, MonoSingleton<PowerUpManager>.Instance.RSRCollectedToday, MonoSingleton<PowerUpManager>.Instance.m_rsrMaxPerDay);
			}
		}
	}
}
