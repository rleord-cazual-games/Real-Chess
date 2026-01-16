using Hardlight.Localisation;
using UnityEngine;

namespace SonicDash.UI
{
	public class WonVipDialog : MonoBehaviour
	{
		public int VipHours { get; set; }

		public bool VipExtension { get; set; }

		[DefaultPropertyValue(true)]
		[HideInInspector]
		public bool m_showRewardText { get; set; }

		public string VipDescription
		{
			get
			{
				if (HLLanguage.Strings != null)
				{
					LanguageStringIdentifier stringID = ((!VipExtension) ? LanguageStringIdentifier.INBOX_VIP_DESCRIPTION : LanguageStringIdentifier.INBOX_VIP_EXTRA_DESCRIPTION);
					return string.Format(HLLanguage.Strings.GetString(stringID), VipHours);
				}
				return "VIP Prize Text";
			}
			private set
			{
			}
		}

		public bool showRewardText
		{
			set
			{
				m_showRewardText = ((VipHours != 0) ? true : false);
			}
		}
	}
}
