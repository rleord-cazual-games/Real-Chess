using Hardlight.UI;
using UnityEngine;
using UnityEngine.UI;

public class EventInfoRewardThemeUpdate : MonoBehaviour
{
	[SerializeField]
	private Hardlight.UI.Gradient m_bannerGradient;

	[SerializeField]
	private Image m_bannerInset;

	[SerializeField]
	private Text m_bannerProgressAmountText;

	[SerializeField]
	private Text m_bannerPercentRewardText;

	[SerializeField]
	private Text m_bannerRewardNumberText;

	[SerializeField]
	private Text m_bannerRewardNameText;

	[SerializeField]
	private BetterOutline m_bannerPercentRewardTextOutline;

	[SerializeField]
	private Hardlight.UI.Gradient m_bannerProgressMarker;

	[SerializeField]
	private Hardlight.UI.Gradient m_bannerInnerCircle;

	[SerializeField]
	private Hardlight.UI.Gradient m_bannerCompleteOuterCircle;

	[SerializeField]
	private Hardlight.UI.Gradient m_bannerCompleteInnerCircle;

	[SerializeField]
	private Text m_bannerCompleteRewardNumberText;

	[SerializeField]
	private Text m_bannerCompleteRewardText;

	public void SetContent(EventStateThemeSetting activeThemeSettings)
	{
		if (activeThemeSettings != null)
		{
			m_bannerGradient.StartColour = activeThemeSettings.m_banner_startColour;
			m_bannerGradient.EndColour = activeThemeSettings.m_banner_endColour;
			m_bannerInset.color = activeThemeSettings.m_banner_insetColour;
			m_bannerPercentRewardText.color = activeThemeSettings.m_banner_textColour;
			m_bannerProgressAmountText.color = activeThemeSettings.m_banner_textSecondaryColour;
			m_bannerPercentRewardTextOutline.effectColor = activeThemeSettings.m_banner_textEffectColour;
			m_bannerRewardNumberText.color = activeThemeSettings.m_banner_textSecondaryColour;
			m_bannerInnerCircle.StartColour = activeThemeSettings.m_page_progressMarker_StartColour;
			m_bannerInnerCircle.EndColour = activeThemeSettings.m_page_progressMarker_EndColour;
			m_bannerProgressMarker.StartColour = activeThemeSettings.m_page_progressMarkerOutline_StartColour;
			m_bannerProgressMarker.EndColour = activeThemeSettings.m_page_progressMarkerOutline_EndColour;
			m_bannerRewardNameText.color = activeThemeSettings.m_banner_textTertiaryColour;
			m_bannerCompleteRewardNumberText.color = activeThemeSettings.m_page_progressMarkerComplete_TextColour;
			m_bannerCompleteRewardText.color = activeThemeSettings.m_banner_textSecondaryColour;
			if (m_bannerCompleteOuterCircle != null)
			{
				m_bannerCompleteOuterCircle.StartColour = activeThemeSettings.m_page_progressMarkerOutline_StartColour;
			}
			if (m_bannerCompleteOuterCircle != null)
			{
				m_bannerCompleteOuterCircle.EndColour = activeThemeSettings.m_page_progressMarkerOutline_EndColour;
			}
			m_bannerCompleteInnerCircle.StartColour = activeThemeSettings.m_page_progressMarkerComplete_StartColour;
			m_bannerCompleteInnerCircle.EndColour = activeThemeSettings.m_page_progressMarkerComplete_EndColour;
		}
	}
}
