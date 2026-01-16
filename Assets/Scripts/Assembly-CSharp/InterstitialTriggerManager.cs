using System.Collections.Generic;
using CTNetTypes;
using SonicDash.Events;
using SonicDash.UI;

public class InterstitialTriggerManager : MonoSingleton<InterstitialTriggerManager>
{
	private List<InterstitialTriggerController> m_interstitialTriggers;

	protected override void Awake()
	{
		base.Awake();
		m_interstitialTriggers = new List<InterstitialTriggerController>();
		HLEventDispatch.RegisterInterest("EventDataUpdated", this, HLEventDispatch.Priority.Lowest);
		HLEventDispatch.RegisterInterest("EventDefinitionsUpdated", this, HLEventDispatch.Priority.Lowest);
		HLEventDispatch.RegisterInterest("EventDataUpToDate", this, HLEventDispatch.Priority.Lowest);
		HLEventDispatch.RegisterInterest("MenuSystemPageOpened", this);
	}

	public void CheckDialogTriggers()
	{
		List<Event> eventListWithInterstitial = MonoSingleton<EventsController>.Instance.GetEventListWithInterstitial();
		if (eventListWithInterstitial == null)
		{
			return;
		}
		eventListWithInterstitial.Sort((Event x, Event y) => y.Def.Priority.CompareTo(x.Def.Priority));
		for (int num = 0; num < eventListWithInterstitial.Count; num++)
		{
			if (!eventListWithInterstitial[num].HasStarted())
			{
				continue;
			}
			string contentId = eventListWithInterstitial[num].Def.ContentId;
			InterstitialTriggerController interstitialTriggerControllerFromId = GetInterstitialTriggerControllerFromId(contentId);
			if (interstitialTriggerControllerFromId != null)
			{
				if (interstitialTriggerControllerFromId.CanShow())
				{
					interstitialTriggerControllerFromId.SetPermissionToShow(true);
					interstitialTriggerControllerFromId.SetEventInstance(eventListWithInterstitial[num]);
					break;
				}
				interstitialTriggerControllerFromId.SetPermissionToShow(false);
			}
		}
	}

	private InterstitialTriggerController GetInterstitialTriggerControllerFromId(string contentId)
	{
		return m_interstitialTriggers.Find((InterstitialTriggerController tempController) => tempController.m_dialogId == contentId);
	}

	public void RegisterDialogTriggers(InterstitialTriggerController triggerController)
	{
		if (triggerController != null && m_interstitialTriggers != null && !m_interstitialTriggers.Contains(triggerController))
		{
			m_interstitialTriggers.Add(triggerController);
		}
	}

	private void Event_EventDataUpdated(EventDataResponse response)
	{
		CheckDialogTriggers();
	}

	private void Event_EventDefinitionsUpdated()
	{
		CheckDialogTriggers();
	}

	private void Event_EventDataUpToDate()
	{
		CheckDialogTriggers();
	}

	private void Event_MenuSystemPageOpened(MenuPage thePage)
	{
		CheckDialogTriggers();
	}
}
