using System;
using System.Collections.Generic;
using Hardlight;
using Hardlight.Localisation;
using SonicDash.Events;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class EventsMenu : MenuPage
	{
		[SerializeField]
		private List<EventBanner> m_generatedEventBannerList;

		[SerializeField]
		public GameObject m_eventBanner;

		[SerializeField]
		public GameObject m_eventsPanel;

		private float m_refreshTime;

		private bool m_showTickets;

		private bool m_forcingPreviousMenu;

		public static EventsMenu Instance { get; private set; }

		public string EventMenuTitle
		{
			get
			{
				if (HLLanguage.Strings == null)
				{
					return "5 tickets available. Next ticket in 3:45";
				}
				int num = ((PlayerState.Instance != null) ? PlayerState.Instance.Tickets : 0);
				int num2 = ((MonoSingleton<TicketManager>.Instance != null) ? MonoSingleton<TicketManager>.Instance.MaxPlayerTickets : 0);
				if (num >= num2)
				{
					string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.EVENT_TITLE_TICKETS_FULL);
					return string.Format(format, num);
				}
				TimeSpan timeUntilNextTicket = MonoSingleton<TicketManager>.Instance.GetTimeUntilNextTicket();
				if (num <= 0)
				{
					string format2 = HLLanguage.Strings.GetString(LanguageStringIdentifier.EVENT_TITLE_TICKETS_NONE);
					return string.Format(format2, timeUntilNextTicket.Minutes.ToString("0"), timeUntilNextTicket.Seconds.ToString("00"));
				}
				string format3 = HLLanguage.Strings.GetString(LanguageStringIdentifier.EVENT_TITLE_TICKETS_AVAILABLE);
				return string.Format(format3, num, timeUntilNextTicket.Minutes.ToString("0"), timeUntilNextTicket.Seconds.ToString("00"));
			}
			set
			{
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Instance = this;
		}

		public override void Show(object parameters)
		{
			if (!MonoSingleton<Vendor>.Instance.CanPurchaseWithIncentivisedAd())
			{
				MonoSingleton<Vendor>.Instance.RequestIncentivisedAd();
			}
			m_forcingPreviousMenu = false;
			m_showTickets = true;
			ShowTickets();
			base.Show(parameters);
			m_refreshTime = MonoSingleton<EventsController>.Instance.EventRefreshTime;
			Refresh();
			if (ServerDispatch.EnsureConnectionNotifyUser(null) && MonoSingleton<EventsController>.Instance.AskToEnableEventFinishNotification)
			{
				MonoSingleton<EventsController>.Instance.AskToEnableEventFinishNotification = false;
			}
			MonoSingleton<EventsController>.Instance.ClearNumNewEvents();
			if (!Ads.IsPlayerPurchaseMade)
			{
				Ads.DisplayBanner(false, false);
			}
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
			Ads.CloseBanner(false);
		}

		private void Update()
		{
			if (!(MenuSystem.Instance.CurrentPage == this))
			{
				return;
			}
			m_refreshTime -= Time.deltaTime;
			if (m_refreshTime <= 0f)
			{
				m_refreshTime += MonoSingleton<EventsController>.Instance.EventRefreshTime;
				MonoSingleton<EventsController>.Instance.RefreshEvents();
				RectTransform rectTransform = (RectTransform)m_eventsPanel.transform;
				for (int i = 0; i < rectTransform.childCount; i++)
				{
					Transform child = rectTransform.GetChild(i);
					if (child.gameObject.tag == "Event Banner")
					{
						EventBanner componentInChildren = child.gameObject.GetComponentInChildren<EventBanner>(true);
						componentInChildren.Refresh();
					}
				}
			}
			ShowTickets();
		}

		public void Refresh()
		{
			if (m_eventsPanel == null)
			{
				return;
			}
			ClearDisplayItems();
			RectTransform rectTransform = (RectTransform)m_eventsPanel.transform;
			List<SonicDash.Events.Event> list = new List<SonicDash.Events.Event>();
			MonoSingleton<EventsController>.Instance.GetVisibleEvents(list);
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				SonicDash.Events.Event obj = list[i];
				if (!obj.Def.IsHiddenEvent)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(m_eventBanner);
					RectTransform rectTransform2 = (RectTransform)gameObject.transform;
					rectTransform2.SetParent(rectTransform, false);
					EventBanner componentInChildren = rectTransform2.gameObject.GetComponentInChildren<EventBanner>(true);
					m_generatedEventBannerList.Add(componentInChildren);
					componentInChildren.Setup(obj);
				}
			}
			GameObject gameObject2 = rectTransform.parent.gameObject;
			ScrollRectOptimiser component = gameObject2.GetComponent<ScrollRectOptimiser>();
			if ((bool)component)
			{
				component.SetDirty();
			}
		}

		public void ClearDisplayItems()
		{
			if (m_generatedEventBannerList != null)
			{
				for (int i = 0; i < m_generatedEventBannerList.Count; i++)
				{
					GameObject obj = m_generatedEventBannerList[i].transform.parent.gameObject;
					UnityEngine.Object.Destroy(obj);
				}
				m_generatedEventBannerList.Clear();
			}
			else
			{
				m_generatedEventBannerList = new List<EventBanner>();
			}
		}

		public void PullDownRefresh()
		{
			MonoSingleton<EventsController>.Instance.RefreshEvents();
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
			MenuHud component = guiPageIfLoaded.gameObject.GetComponent<MenuHud>();
			if (component != null)
			{
				component.ShowTickets();
				if (!MenuSystem.Instance.CanMoveBack)
				{
					component.PushPreviousMenuPage(MenuPageIdentifier.landing);
					m_forcingPreviousMenu = true;
				}
			}
			m_showTickets = false;
		}
	}
}
