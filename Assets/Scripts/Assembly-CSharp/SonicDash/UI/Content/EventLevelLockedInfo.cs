using Hardlight.Localisation;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	[RequireComponent(typeof(Text))]
	public class EventLevelLockedInfo : MonoBehaviour
	{
		private Text m_Text;

		private void Awake()
		{
			m_Text = GetComponent<Text>();
		}

		private void UpdateRequiredLevel(int requiredLevel)
		{
			string text = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.CHARACTER_UNLOCK_REQUIREMENTS), requiredLevel);
			m_Text.text = text;
		}
	}
}
