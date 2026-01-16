using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class EventInfo : MenuPage
	{
		[SerializeField]
		public EventInfoThemeUpdater m_themeUpdater;

		[SerializeField]
		private GameObject m_label;

		[SerializeField]
		private GameObject m_timeLeft;

		[SerializeField]
		private GameObject m_progressScrollPanel;

		[SerializeField]
		private GameObject m_leaderboardPanel;

		[SerializeField]
		private GameObject m_progress;

		[SerializeField]
		private GameObject m_daily;

		[SerializeField]
		private GameObject m_global;

		[SerializeField]
		private float m_awardGap = 32f;

		[SerializeField]
		private GameObject m_run;

		[SerializeField]
		private PropertyReference m_runCost;

		[SerializeField]
		private PropertyReference m_leagueRank;

		[SerializeField]
		private PropertyReference m_leagueRankText;

		[SerializeField]
		private Image m_leagueRankIcon;

		[SerializeField]
		private PropertyReference m_toggleLeaderboardButton;

		[SerializeField]
		private PropertyReference m_topContentProgress;

		[SerializeField]
		private PropertyReference m_topContentRanking;

		[SerializeField]
		private PropertyReference m_topContentRankingText;

		[SerializeField]
		private PropertyReference m_tabProgressEvent;

		[SerializeField]
		private PropertyReference m_tabProgressInfo;

		[SerializeField]
		private Text m_tabProgressText;

		[SerializeField]
		private PropertyReference m_tabGlobalEvent;

		[SerializeField]
		private PropertyReference m_tabGlobalInfo;

		[SerializeField]
		private LeaderboardUIController m_tabUILeaderboard;

		[SerializeField]
		private UnityEvent m_OnOutOfTickets = new UnityEvent();

		[SerializeField]
		private GameObject m_eventRewardPrefab;

		[SerializeField]
		private Transform m_eventRewardParent;

		[SerializeField]
		private GameObject m_tutorialContent;

		[SerializeField]
		private Text m_topTutorialText;

		[SerializeField]
		private Text m_bottomTutorialText;

		private List<EventPrizebox> m_eventRewardList;

		private SonicDash.Events.Event m_lastEventProcessed;

		private float m_refreshTime;

		private int m_refresh;

		private bool m_showTickets;

		private bool m_forcingPreviousMenu;

		private static SonicDash.Events.Event s_myEvent;

		public static EventInfo Instance { get; private set; }

		public static SonicDash.Events.Event Event
		{
			get
			{
				return s_myEvent;
			}
		}

		public GameObject Label
		{
			get
			{
				return m_label;
			}
			set
			{
				m_label = value;
			}
		}

		public GameObject TimeLeft
		{
			get
			{
				return m_timeLeft;
			}
			set
			{
				m_timeLeft = value;
			}
		}

		public GameObject ProgressScrollPanel
		{
			get
			{
				return m_progressScrollPanel;
			}
			set
			{
				m_progressScrollPanel = value;
			}
		}

		public GameObject Progress
		{
			get
			{
				return m_progress;
			}
			set
			{
				m_progress = value;
			}
		}

		public GameObject Leaderboard
		{
			get
			{
				return m_leaderboardPanel;
			}
			set
			{
				m_leaderboardPanel = value;
			}
		}

		public GameObject Daily
		{
			get
			{
				return m_daily;
			}
			set
			{
				m_daily = value;
			}
		}

		public GameObject Global
		{
			get
			{
				return m_global;
			}
			set
			{
				m_global = value;
			}
		}

		public GameObject RunButton
		{
			get
			{
				return m_run;
			}
			set
			{
				m_run = value;
			}
		}

		public float AwardGap
		{
			get
			{
				return m_awardGap;
			}
			set
			{
				m_awardGap = value;
			}
		}

		public GameObject EventRewardPrefab
		{
			get
			{
				return m_eventRewardPrefab;
			}
			set
			{
				m_eventRewardPrefab = value;
			}
		}

		public Transform EventRewardParent
		{
			get
			{
				return m_eventRewardParent;
			}
			set
			{
				m_eventRewardParent = value;
			}
		}

		public GameObject TutorialContent
		{
			get
			{
				return m_tutorialContent;
			}
			set
			{
				m_tutorialContent = value;
			}
		}

		public Text TopTutorialText
		{
			get
			{
				return m_topTutorialText;
			}
			set
			{
				m_topTutorialText = value;
			}
		}

		public Text BottomTutorialText
		{
			get
			{
				return m_bottomTutorialText;
			}
			set
			{
				m_bottomTutorialText = value;
			}
		}

		public static void SetEvent(SonicDash.Events.Event myEvent)
		{
			s_myEvent = myEvent;
		}

		public int GetRefresh()
		{
			return m_refresh;
		}

		protected override void Awake()
		{
			base.Awake();
			Instance = this;
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (!MonoSingleton<Vendor>.Instance.CanPurchaseWithIncentivisedAd())
			{
				MonoSingleton<Vendor>.Instance.RequestIncentivisedAd();
			}
			m_showTickets = true;
			m_forcingPreviousMenu = false;
			ShowTickets();
		}

		public override void Hide()
		{
			OverlayPage guiPageIfLoaded = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(48440092);
			if (guiPageIfLoaded != null)
			{
				MenuHud component = guiPageIfLoaded.gameObject.GetComponent<MenuHud>();
				if (component != null)
				{
					int nextPageID = MenuSystem.Instance.NextPageID;
					if (nextPageID != 1551920947)
					{
						component.ShowInbox();
					}
					if (m_forcingPreviousMenu)
					{
						component.PopPreviousMenuPage();
					}
				}
			}
			base.Hide();
		}

		public void Setup()
		{
			SonicDash.Events.Event lastEventRun = s_myEvent;
			if (lastEventRun == null)
			{
				lastEventRun = MonoSingleton<EventsController>.Instance.GetLastEventRun();
			}
			if (lastEventRun != null)
			{
				if (m_label != null)
				{
					SetText(m_label, lastEventRun.Title);
				}
				if (m_timeLeft != null)
				{
					SetText(m_timeLeft, lastEventRun.TimeStatus());
				}
				if (m_runCost != null)
				{
					m_runCost.Set(lastEventRun.Cost);
				}
				if (m_leagueRank != null)
				{
					if (lastEventRun.EventClassification == EventDefinition.Classification.Ranking)
					{
						m_leagueRank.Set(true);
						m_leagueRankText.Set(MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank);
						if (m_leagueRankIcon != null)
						{
							Sprite rankIcon = lastEventRun.RankIcon;
							if (rankIcon != null)
							{
								m_leagueRankIcon.sprite = rankIcon;
							}
						}
					}
					else
					{
						m_leagueRank.Set(false);
					}
				}
				DoEventContainer(lastEventRun);
				ShowRunButton(lastEventRun);
				DoTabElements(lastEventRun);
				if (m_topContentProgress != null)
				{
					m_topContentProgress.Set(lastEventRun.EventClassification != EventDefinition.Classification.Ranking);
				}
				if (m_topContentRanking != null)
				{
					m_topContentRanking.Set(lastEventRun.EventClassification == EventDefinition.Classification.Ranking);
				}
				if (m_topContentRankingText != null)
				{
					m_topContentRankingText.Set(lastEventRun.Info);
				}
				if (!lastEventRun.HasFinished() && lastEventRun.TimeRemaining.TotalSeconds < (double)MonoSingleton<EventsController>.Instance.EventHurryUpWarningTime)
				{
					EventPopUp.ShowNext(EventPopUp.PopUpType.HurryUp);
					OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.event_pop_up);
				}
				if (m_themeUpdater == null)
				{
					m_themeUpdater = GetComponent<EventInfoThemeUpdater>();
				}
				if (m_themeUpdater != null && MonoSingleton<EventThemeController>.Instance != null)
				{
					EventStateThemeSetting themeSettings = MonoSingleton<EventThemeController>.Instance.GetThemeSettings(EventThemeController.m_eventInfoMenuStateId, lastEventRun.Def.SpecialTheme);
					if (themeSettings != null)
					{
						m_themeUpdater.ApplyTheme(themeSettings);
					}
				}
			}
			m_refresh = 0;
			m_refreshTime = MonoSingleton<EventsController>.Instance.EventRefreshTime;
		}

		private void Update()
		{
			if (!(MenuSystem.Instance.CurrentPage == this))
			{
				return;
			}
			SonicDash.Events.Event lastEventRun = s_myEvent;
			if (lastEventRun == null)
			{
				lastEventRun = MonoSingleton<EventsController>.Instance.GetLastEventRun();
			}
			if (lastEventRun == null)
			{
				return;
			}
			if (m_timeLeft != null)
			{
				SetText(m_timeLeft, lastEventRun.TimeStatus());
			}
			m_refreshTime -= Time.deltaTime;
			if (m_refreshTime <= 0f)
			{
				if (lastEventRun.EventClassification == EventDefinition.Classification.Global && m_global != null)
				{
					EventProgress componentInChildren = m_global.transform.GetComponentInChildren<EventProgress>();
					if (componentInChildren != null)
					{
						componentInChildren.Refresh();
					}
				}
				m_refresh++;
				m_refreshTime += MonoSingleton<EventsController>.Instance.EventRefreshTime;
			}
			ShowRunButton(lastEventRun);
			ShowTickets();
		}

		public void WarnAboutNoInternetConfirm()
		{
			MenuSystem.Instance.MoveToPage(MenuPageIdentifier.landing);
		}

		public void StartEvent()
		{
			if (s_myEvent == null)
			{
				return;
			}
			if (MonoSingleton<TicketManager>.Instance.CanRunEvent(s_myEvent))
			{
				if (ServerDispatch.EnsureConnectionNotifyUser(WarnAboutNoInternetConfirm))
				{
					if (PlayerState.Instance.Tickets - s_myEvent.Cost <= 0)
					{
						m_OnOutOfTickets.Invoke();
					}
					EventEnterDialog.SetEvent(s_myEvent);
					if (PlayerState.Instance.EnteredEvents.Contains(s_myEvent.EventId))
					{
						EventEnterDialog.EventCommence(s_myEvent);
						return;
					}
					DialogSystem.Instance.ShowPage(DialogPageIdentifier.event_enter);
					MonoSingleton<ServerDispatchEvents>.Instance.EnterEvent(s_myEvent.EventId);
				}
			}
			else
			{
				TicketsDialog.SetCurrentEvent(s_myEvent);
				DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.tickets);
			}
		}

		private void DoEventContainer(SonicDash.Events.Event theEvent)
		{
			if (m_progress != null)
			{
				m_progress.SetActive(false);
			}
			if (m_daily != null)
			{
				m_daily.SetActive(false);
			}
			if (m_global != null)
			{
				m_global.SetActive(false);
			}
			if (m_tutorialContent != null)
			{
				m_tutorialContent.SetActive(false);
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (theEvent.GetNumEntriesInLeaderboard() == 0 && !string.IsNullOrEmpty(theEvent.Def.TutorialStringTop) && !string.IsNullOrEmpty(theEvent.Def.TutorialStringBottom) && m_tutorialContent != null)
			{
				flag3 = true;
			}
			switch (theEvent.EventClassification)
			{
			case EventDefinition.Classification.Progress:
				if (flag3)
				{
					if (m_tutorialContent != null)
					{
						m_tutorialContent.SetActive(true);
						m_topTutorialText.text = HLLanguage.Strings.GetString(theEvent.Def.TutorialStringTop);
						m_bottomTutorialText.text = HLLanguage.Strings.GetString(theEvent.Def.TutorialStringBottom);
					}
				}
				else if (m_progress != null)
				{
					flag = theEvent.GetNumEntriesInLeaderboard() > 0;
					ShowProgress(m_progress, theEvent);
				}
				break;
			case EventDefinition.Classification.Ranking:
				if (flag3)
				{
					if (m_tutorialContent != null)
					{
						m_tutorialContent.SetActive(true);
						m_topTutorialText.text = HLLanguage.Strings.GetString(theEvent.Def.TutorialStringTop);
						m_bottomTutorialText.text = HLLanguage.Strings.GetString(theEvent.Def.TutorialStringBottom);
					}
				}
				else if (m_leaderboardPanel != null)
				{
					flag2 = true;
				}
				break;
			case EventDefinition.Classification.Daily:
				if (flag3)
				{
					if (m_tutorialContent != null)
					{
						m_tutorialContent.SetActive(true);
						m_topTutorialText.text = HLLanguage.Strings.GetString(theEvent.Def.TutorialStringTop);
						m_bottomTutorialText.text = HLLanguage.Strings.GetString(theEvent.Def.TutorialStringBottom);
					}
				}
				else if (m_daily != null)
				{
					m_daily.SetActive(true);
					ShowProgress(m_daily, theEvent);
				}
				break;
			case EventDefinition.Classification.Global:
				if (flag3)
				{
					if (m_tutorialContent != null)
					{
						m_tutorialContent.SetActive(true);
						m_topTutorialText.text = HLLanguage.Strings.GetString(theEvent.Def.TutorialStringTop);
						m_bottomTutorialText.text = HLLanguage.Strings.GetString(theEvent.Def.TutorialStringBottom);
					}
				}
				else if (m_global != null)
				{
					m_global.SetActive(true);
					flag = theEvent.GetNumEntriesInLeaderboard() > 0;
					ShowProgress(m_global, theEvent);
				}
				break;
			}
			if (m_toggleLeaderboardButton != null)
			{
				m_toggleLeaderboardButton.Set(flag);
			}
			if (m_progressScrollPanel != null)
			{
				m_progressScrollPanel.transform.parent.gameObject.SetActive(!flag2);
			}
			if (m_leaderboardPanel != null)
			{
				m_leaderboardPanel.SetActive(flag2);
				if (flag2)
				{
					m_leaderboardPanel.GetComponent<LeaderboardUIController>().SetupLeaderboard(false, theEvent);
				}
			}
		}

		private void DoTabElements(SonicDash.Events.Event theEvent)
		{
			bool flag = theEvent.EventClassification == EventDefinition.Classification.Global;
			bool flag2 = theEvent.EventClassification == EventDefinition.Classification.Progress;
			if (m_tabGlobalEvent != null)
			{
				m_tabGlobalEvent.Set(flag);
			}
			if (m_tabGlobalInfo != null)
			{
				m_tabGlobalInfo.Set(flag);
			}
			if (m_tabProgressEvent != null)
			{
				m_tabProgressEvent.Set(flag2);
			}
			if (m_tabProgressInfo != null)
			{
				m_tabProgressInfo.Set(flag2);
			}
			if (flag2)
			{
				m_tabUILeaderboard.SetupLeaderboard(false, theEvent);
				if (m_tabProgressText != null)
				{
					m_tabProgressText.text = theEvent.Info;
				}
			}
			else if (flag)
			{
				m_tabUILeaderboard.SetupLeaderboard(false, theEvent);
			}
		}

		private void CreateEventRewardList(SonicDash.Events.Event theEvent)
		{
			if (m_lastEventProcessed != theEvent)
			{
				if (m_eventRewardList == null)
				{
					m_eventRewardList = new List<EventPrizebox>();
				}
				else
				{
					for (int i = 0; i < m_eventRewardList.Count; i++)
					{
						Object.Destroy(m_eventRewardList[i].gameObject);
					}
					m_eventRewardList.Clear();
				}
				for (int j = 0; j < theEvent.GetNumProgressRewards(); j++)
				{
					GameObject gameObject = Object.Instantiate(m_eventRewardPrefab, Vector3.zero, Quaternion.identity);
					gameObject.transform.SetParent(m_eventRewardParent, false);
					EventPrizebox component = gameObject.GetComponent<EventPrizebox>();
					if (component != null)
					{
						component.SetPrize(j);
					}
					m_eventRewardList.Add(component);
				}
				m_lastEventProcessed = theEvent;
			}
			else if (m_lastEventProcessed != null)
			{
				for (int k = 0; k < m_eventRewardList.Count; k++)
				{
					m_eventRewardList[k].gameObject.SetActive(true);
				}
			}
		}

		private void ShowProgress(GameObject panel, SonicDash.Events.Event theEvent)
		{
			panel.SetActive(true);
			float num = float.PositiveInfinity;
			float num2 = float.NegativeInfinity;
			float num3 = float.PositiveInfinity;
			CreateEventRewardList(theEvent);
			if (m_eventRewardList != null)
			{
				for (int i = 0; i < m_eventRewardList.Count; i++)
				{
					RectTransform rectTransform = (RectTransform)m_eventRewardList[i].transform;
					num = Mathf.Min(num, rectTransform.offsetMin.y);
					num2 = Mathf.Max(num2, rectTransform.offsetMax.y);
					if (num3 == float.PositiveInfinity && (m_eventRewardList[i].Prize == 0 || !theEvent.IsProgressRewardAwarded(m_eventRewardList[i].Prize)))
					{
						num3 = rectTransform.offsetMax.y;
					}
				}
			}
			if (m_progressScrollPanel != null)
			{
				RectTransform rectTransform2 = (RectTransform)panel.transform;
				rectTransform2.sizeDelta = new Vector2(rectTransform2.sizeDelta.x, num2 - num);
				if (num3 != float.PositiveInfinity)
				{
					rectTransform2.localPosition = new Vector3(0f, num2 - num3, 0f);
				}
				ScrollRect component = m_progressScrollPanel.GetComponent<ScrollRect>();
				component.content = rectTransform2;
				RectTransform rectTransform3 = (RectTransform)m_progressScrollPanel.transform;
				rectTransform3.offsetMin = new Vector2(rectTransform3.offsetMin.x, 0f);
			}
		}

		public static float CalcPlayersRankPosition(SonicDash.Events.Event theEvent, float entryHeight, float award_gap)
		{
			int position = 0;
			int total = 0;
			theEvent.LocalPlayerRanking(out position, out total);
			if (position >= 0)
			{
				int num = theEvent.CalcRewardIndexFromRank(position);
				int numRankingRewards = theEvent.GetNumRankingRewards();
				int num2 = numRankingRewards - num;
				float num3 = (float)num2 * award_gap;
				return num3 + (float)position * entryHeight;
			}
			return 0f;
		}

		public static void SetText(GameObject obj, string theString)
		{
			Text component = obj.GetComponent<Text>();
			if (component != null)
			{
				component.text = theString;
			}
		}

		private void ShowRunButton(SonicDash.Events.Event theEvent)
		{
			if (!(m_run != null))
			{
				return;
			}
			if (theEvent == null)
			{
				m_run.SetActive(false);
			}
			else if (m_run.activeSelf)
			{
				if (theEvent.HasExpired() || !theEvent.HasStarted() || theEvent.HasFinished() || !theEvent.IsEligible())
				{
					m_run.SetActive(false);
				}
			}
			else if (MonoSingleton<TicketManager>.Instance.CanRunEvent(theEvent) && theEvent.IsEligible() && !theEvent.HasFinished() && theEvent.HasStarted())
			{
				m_run.SetActive(true);
			}
		}

		private void ShowTickets()
		{
			if (!m_showTickets)
			{
				return;
			}
			OverlayPage guiPageIfLoaded = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(48440092);
			if (!(guiPageIfLoaded != null))
			{
				return;
			}
			OpenPreviousMenuPage componentInChildren = guiPageIfLoaded.GetComponentInChildren<OpenPreviousMenuPage>();
			if (!(componentInChildren != null))
			{
				return;
			}
			MenuHud component = guiPageIfLoaded.gameObject.GetComponent<MenuHud>();
			if (component != null)
			{
				component.ShowTickets();
				if (!MenuSystem.Instance.CanMoveBack)
				{
					component.PushPreviousMenuPage(MenuPageIdentifier.events);
					m_forcingPreviousMenu = true;
				}
			}
			m_showTickets = false;
		}
	}
}
