using System;
using System.Collections.Generic;
using Hardlight.Localisation;
using Hardlight.UI;
using SonicDash.Events;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class EventBanner : MonoBehaviour
	{
		public enum EventBannerState
		{
			None = 0,
			NotEligible = 1,
			Active = 2,
			Finished = 3,
			NotStarted = 4,
			FinishingSoon = 5,
			CalculatingRewards = 6
		}

		[SerializeField]
		private Image m_eventSpecialImage;

		[SerializeField]
		private Image m_prizeImage;

		[SerializeField]
		private GameObject m_boxTag;

		[SerializeField]
		private Text m_boxTagText;

		[SerializeField]
		private Image m_bannerBackgroundImage;

		[SerializeField]
		private Image m_bannerImage;

		[SerializeField]
		private Image m_insertImage;

		[SerializeField]
		private Text m_titleText;

		[SerializeField]
		private Text m_eventLabelText;

		[SerializeField]
		private GameObject m_timeLeftLabel;

		[SerializeField]
		private Text m_timeLeftLabelText;

		[SerializeField]
		private GameObject m_timeStartLabel;

		[SerializeField]
		private Text m_timeStartLabelText;

		[SerializeField]
		private GameObject m_progress;

		[SerializeField]
		private Image m_fill;

		[SerializeField]
		private GameObject m_progressLabel;

		[SerializeField]
		private GameObject m_rankingProgressLabel;

		[SerializeField]
		private GameObject m_ranking;

		[SerializeField]
		private Image m_rankingPanel;

		[SerializeField]
		private Text m_rankText;

		[SerializeField]
		private Text m_totalText;

		[SerializeField]
		private GameObject m_runButton;

		[SerializeField]
		private GameObject m_infoButton;

		[SerializeField]
		private GameObject m_calculatingRibbon;

		[SerializeField]
		private GameObject m_comingSoonRibbon;

		[SerializeField]
		private GameObject m_finishedRibbon;

		[SerializeField]
		private GameObject m_lockedUntilLevelRibbon;

		[SerializeField]
		private PropertyReference m_prizeText;

		[SerializeField]
		private Text m_prizeTextLabel;

		[SerializeField]
		private GameObject m_EventIconParant;

		[SerializeField]
		private GameObject m_prizeInfoParant;

		[SerializeField]
		private Image m_dailyIcon;

		[SerializeField]
		private Image m_globalIcon;

		[SerializeField]
		private Image m_progressIcon;

		[SerializeField]
		private Image m_rankingIcon;

		[SerializeField]
		private AnimationCurve m_finishingSoonCurve;

		[SerializeField]
		private List<StateToThemeMapping> m_eventStateToThemeMapping;

		private SonicDash.Events.Event m_myEvent;

		private float m_flashTime;

		private EventBannerState m_previousState;

		public void Setup(SonicDash.Events.Event theEvent)
		{
			m_myEvent = theEvent;
			Refresh();
			if (theEvent != null)
			{
				DoIcons(theEvent);
				CalculateStateThenUpdateContent(theEvent);
				DoRightBar(theEvent);
				DoProgress(theEvent);
				base.gameObject.SetActive(true);
			}
			else
			{
				base.gameObject.SetActive(false);
			}
		}

		private void Update()
		{
			Refresh();
		}

		private void OnEnable()
		{
			m_previousState = EventBannerState.None;
		}

		public void Refresh()
		{
			m_flashTime += Time.deltaTime;
			if (m_flashTime > 1f)
			{
				m_flashTime -= 1f;
			}
			CalculateStateThenUpdateContent(m_myEvent);
			if (m_myEvent != null)
			{
				DoTitle(m_myEvent);
				DoRanking(m_myEvent);
				DoProgress(m_myEvent);
				DoRightBar(m_myEvent);
			}
		}

		public void ShowEventInfo()
		{
			if (ServerDispatch.EnsureConnectionNotifyUser(null))
			{
				EventInfo.SetEvent(m_myEvent);
				MonoSingleton<EventsController>.Instance.DelayedRefreshEventData(m_myEvent.EventId, 0f);
				MenuSystem.Instance.MoveToPage(MenuPageIdentifier.Events_Info);
			}
		}

		private void DoRightBar(SonicDash.Events.Event theEvent)
		{
			if (!(m_prizeImage != null))
			{
				return;
			}
			int quantity = 0;
			string theType = "GoldRing";
			theEvent.TopPrize(out theType, out quantity);
			m_prizeImage.sprite = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeImage(theType);
			if (m_prizeText != null)
			{
				m_prizeText.Set(MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeText(theType));
			}
			if (m_boxTag != null)
			{
				m_boxTag.SetActive(quantity > 1);
				if (m_boxTagText != null)
				{
					m_boxTagText.text = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_PRIZE_MULTIPLIER), quantity);
				}
			}
		}

		private void DoIcons(SonicDash.Events.Event theEvent)
		{
			m_dailyIcon.gameObject.SetActive(theEvent.EventClassification == EventDefinition.Classification.Daily);
			m_globalIcon.gameObject.SetActive(theEvent.EventClassification == EventDefinition.Classification.Global);
			m_progressIcon.gameObject.SetActive(theEvent.EventClassification == EventDefinition.Classification.Progress);
			m_rankingIcon.gameObject.SetActive(theEvent.EventClassification == EventDefinition.Classification.Ranking);
		}

		private void DoTitle(SonicDash.Events.Event theEvent)
		{
			if (m_titleText != null)
			{
				m_titleText.text = theEvent.Title;
			}
			if (m_eventLabelText != null)
			{
				m_eventLabelText.text = theEvent.Info;
			}
			bool flag = m_timeLeftLabel != null && m_timeLeftLabel.activeSelf;
			bool flag2 = m_timeStartLabel != null && m_timeStartLabel.activeSelf;
			if (flag || flag2)
			{
				string text = theEvent.TimeStatus();
				if (flag)
				{
					m_timeLeftLabelText.text = text;
				}
				if (flag2)
				{
					m_timeStartLabelText.text = text;
				}
			}
		}

		private void DoProgress(SonicDash.Events.Event theEvent)
		{
			bool flag = theEvent.EventClassification != EventDefinition.Classification.Ranking;
			if (m_progress != null)
			{
				m_progress.SetActive(flag);
			}
			if (flag)
			{
				if (m_fill != null)
				{
					m_fill.fillAmount = theEvent.PercentageComplete() / 100f;
				}
				if (m_progressLabel != null)
				{
					HLLocalisedString component = m_progressLabel.gameObject.GetComponent<HLLocalisedString>();
					component.FormatString(((int)theEvent.PercentageComplete()/*cast due to .constrained prefix*/).ToString());
				}
			}
		}

		private void DoRanking(SonicDash.Events.Event theEvent)
		{
			bool flag = theEvent.EventClassification == EventDefinition.Classification.Ranking;
			if (m_ranking != null)
			{
				m_ranking.SetActive(flag);
			}
			if (!flag)
			{
				return;
			}
			int position = 0;
			int total = 0;
			theEvent.LocalPlayerRanking(out position, out total);
			if (m_rankText != null)
			{
				if (position > 0)
				{
					m_rankText.text = position.ToString();
				}
				else
				{
					m_rankText.text = "--";
				}
			}
			if (m_totalText != null)
			{
				m_totalText.text = "/" + total;
			}
		}

		private void SetLeftTimeAlpha(float a)
		{
			Color color = m_timeLeftLabelText.color;
			color.a = a;
			m_timeLeftLabelText.color = color;
		}

		private void CalculateStateThenUpdateContent(SonicDash.Events.Event theEvent)
		{
			EventBannerState state = EventBannerState.Active;
			if (theEvent != null)
			{
				if (theEvent.HasFinished())
				{
					state = EventBannerState.Finished;
				}
				else if (!theEvent.HasStarted())
				{
					state = EventBannerState.NotStarted;
				}
				else if (theEvent.TimeRemaining.TotalMinutes < 60.0)
				{
					state = EventBannerState.FinishingSoon;
				}
				else if (theEvent.TimeRemaining <= TimeSpan.Zero && MonoSingleton<EventsController>.Instance.HasEnteredEvent(theEvent.EventId))
				{
					state = EventBannerState.CalculatingRewards;
				}
				if (!theEvent.IsEligible())
				{
					state = EventBannerState.NotEligible;
				}
			}
			UpdateContent(theEvent, state);
		}

		public void UpdateContent(SonicDash.Events.Event theEvent, EventBannerState state)
		{
			bool flag = false;
			if (state != m_previousState)
			{
				flag = true;
				m_previousState = state;
			}
			if (flag)
			{
				if (m_progress != null)
				{
					m_progress.SetActive(false);
				}
				if (m_ranking != null)
				{
					m_ranking.SetActive(false);
				}
				m_timeLeftLabel.SetActive(false);
				m_timeStartLabel.SetActive(false);
				m_runButton.SetActive(false);
				m_infoButton.SetActive(false);
				m_calculatingRibbon.SetActive(false);
				m_comingSoonRibbon.SetActive(false);
				m_finishedRibbon.SetActive(false);
				if ((bool)m_lockedUntilLevelRibbon)
				{
					m_lockedUntilLevelRibbon.SetActive(false);
				}
				SetLeftTimeAlpha(1f);
			}
			if (flag)
			{
				switch (state)
				{
				case EventBannerState.NotEligible:
					m_timeLeftLabel.SetActive(true);
					if ((bool)m_lockedUntilLevelRibbon)
					{
						m_lockedUntilLevelRibbon.SetActive(true);
					}
					if (theEvent != null)
					{
						BroadcastMessage("UpdateRequiredLevel", theEvent.Def.RequiredXP);
					}
					break;
				case EventBannerState.Finished:
					m_finishedRibbon.SetActive(true);
					m_infoButton.SetActive(true);
					break;
				case EventBannerState.NotStarted:
					m_timeStartLabel.SetActive(true);
					m_comingSoonRibbon.SetActive(true);
					break;
				case EventBannerState.CalculatingRewards:
					m_calculatingRibbon.SetActive(true);
					break;
				default:
					m_timeLeftLabel.SetActive(true);
					m_runButton.SetActive(true);
					break;
				}
			}
			if (state == EventBannerState.FinishingSoon && m_finishingSoonCurve != null)
			{
				float leftTimeAlpha = m_finishingSoonCurve.Evaluate(m_flashTime);
				SetLeftTimeAlpha(leftTimeAlpha);
			}
			if (flag)
			{
				string themeId = "default";
				if (theEvent != null)
				{
					themeId = theEvent.Def.SpecialTheme;
				}
				UpdateBannerFromTheme(theEvent, themeId, state);
			}
		}

		private void UpdateBannerFromTheme(SonicDash.Events.Event thisEvent, string themeId, EventBannerState state)
		{
			string themeState = ConvertEventStateToThemeState(state);
			if (MonoSingleton<EventThemeController>.Instance != null)
			{
				EventStateThemeSetting themeSettings = MonoSingleton<EventThemeController>.Instance.GetThemeSettings(themeState, themeId);
				if (themeSettings != null)
				{
					ApplyThemeSettings(themeSettings, thisEvent);
				}
			}
		}

		private string ConvertEventStateToThemeState(EventBannerState state)
		{
			if (m_eventStateToThemeMapping != null)
			{
				for (int i = 0; i < m_eventStateToThemeMapping.Count; i++)
				{
					if (m_eventStateToThemeMapping[i].m_eventState == state)
					{
						return m_eventStateToThemeMapping[i].m_themeState;
					}
				}
			}
			return "active";
		}

		private void ApplyThemeSettings(EventStateThemeSetting themeSettings, SonicDash.Events.Event thisEvent = null)
		{
			if (m_bannerBackgroundImage != null)
			{
				Hardlight.UI.Gradient component = m_bannerBackgroundImage.GetComponent<Hardlight.UI.Gradient>();
				if (component != null)
				{
					component.StartColour = themeSettings.m_banner_background_StartColour;
					component.EndColour = themeSettings.m_banner_background_EndColour;
				}
			}
			Hardlight.UI.Gradient component2 = m_bannerImage.GetComponent<Hardlight.UI.Gradient>();
			if (component2 != null)
			{
				component2.StartColour = themeSettings.m_banner_startColour;
				component2.EndColour = themeSettings.m_banner_endColour;
			}
			if (m_rankingPanel != null)
			{
				Hardlight.UI.Gradient component3 = m_rankingPanel.GetComponent<Hardlight.UI.Gradient>();
				if (component3 != null)
				{
					component3.StartColour = themeSettings.m_banner_startColour;
					component3.EndColour = themeSettings.m_banner_endColour;
				}
			}
			if (m_insertImage != null)
			{
				m_insertImage.color = themeSettings.m_banner_insetColour;
			}
			m_dailyIcon.color = themeSettings.m_banner_typeColour;
			m_globalIcon.color = themeSettings.m_banner_typeColour;
			m_progressIcon.color = themeSettings.m_banner_typeColour;
			m_rankingIcon.color = themeSettings.m_banner_typeColour;
			if (m_EventIconParant != null)
			{
				m_EventIconParant.SetActive(themeSettings.m_banner_typeImageActive);
			}
			if (m_prizeInfoParant != null)
			{
				m_prizeInfoParant.SetActive(themeSettings.m_banner_prizeImageActive);
			}
			if (m_eventSpecialImage.gameObject != null)
			{
				m_eventSpecialImage.gameObject.SetActive(themeSettings.m_banner_specialImageActive);
				if (themeSettings.m_banner_specialImageActive && themeSettings.m_banner_specialImage != null)
				{
					m_eventSpecialImage.sprite = themeSettings.m_banner_specialImage;
				}
				else if (thisEvent != null)
				{
					m_eventSpecialImage.sprite = thisEvent.Image;
				}
			}
			m_titleText.color = themeSettings.m_banner_textColour;
			BetterOutline component4 = m_titleText.GetComponent<BetterOutline>();
			if (component4 != null)
			{
				component4.effectColor = themeSettings.m_banner_textEffectColour;
			}
			m_eventLabelText.color = themeSettings.m_banner_textSecondaryColour;
			m_prizeTextLabel.color = themeSettings.m_banner_textTertiaryColour;
			Text component5 = m_progressLabel.GetComponent<Text>();
			if (component5 != null)
			{
				component5.color = themeSettings.m_banner_textSecondaryColour;
			}
			component5 = m_rankingProgressLabel.GetComponent<Text>();
			if (component5 != null)
			{
				component5.color = themeSettings.m_banner_textSecondaryColour;
			}
			m_timeLeftLabelText.color = themeSettings.m_banner_textTertiaryColour;
			m_timeStartLabelText.color = themeSettings.m_banner_textTertiaryColour;
		}
	}
}
