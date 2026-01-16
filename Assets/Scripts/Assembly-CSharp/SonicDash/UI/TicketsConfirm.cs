using Hardlight.Localisation;
using UnityEngine;

namespace SonicDash.UI
{
	public class TicketsConfirm : MonoSingleton<TicketsConfirm>
	{
		[SerializeField]
		private PropertyReference m_refilledText;

		[SerializeField]
		private PropertyReference m_maximumText;

		private static bool s_refilled = false;

		public static string s_title = string.Empty;

		[DefaultPropertyValue("Ticket Dialog Title")]
		public string m_title
		{
			get
			{
				return s_title;
			}
			set
			{
			}
		}

		public static void SetRefilled(bool refilled)
		{
			s_refilled = refilled;
			if (s_refilled)
			{
				s_title = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TICKET_REFILLED);
			}
			else
			{
				s_title = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TICKET_FULL);
			}
		}

		public void ShowInfo()
		{
			if (s_refilled)
			{
				if (m_refilledText != null)
				{
					m_refilledText.Set(true);
				}
				if (m_maximumText != null)
				{
					m_maximumText.Set(false);
				}
			}
			else
			{
				if (m_refilledText != null)
				{
					m_refilledText.Set(false);
				}
				if (m_maximumText != null)
				{
					m_maximumText.Set(true);
				}
			}
		}
	}
}
