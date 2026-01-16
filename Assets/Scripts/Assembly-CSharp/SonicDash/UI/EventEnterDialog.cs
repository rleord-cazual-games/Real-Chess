using Hardlight.Localisation;
using SonicDash.Analytics;
using SonicDash.Constants;
using SonicDash.Events;

namespace SonicDash.UI
{
	public class EventEnterDialog : DialogPage
	{
		private static Event m_myEvent;

		public static void SetEvent(Event evt)
		{
			m_myEvent = evt;
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			HLEventDispatch.RegisterInterest("EnterEventResponse", this);
		}

		public override void Hide()
		{
			base.Hide();
			HLEventDispatch.UnregisterInterest("EnterEventResponse", this);
		}

		public static void EventCommence(Event currentEvent)
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("StartEvent"))
			{
				MonoSingleton<EventsController>.Instance.StartEventRun(m_myEvent);
				MonoSingleton<TicketManager>.Instance.SpendTickets(writer, m_myEvent.Cost);
				Telemetry.SetRunEvent(m_myEvent);
				OverlaySystem.Instance.HidePage(OverlayPageIdentifier.info);
				MonoSingleton<GameFlow>.Instance.GameStartSelected(RunType.Event, currentEvent);
			}
			m_myEvent = null;
		}

		public void Event_EnterEventResponse(int enterStatus)
		{
			if (m_myEvent != null)
			{
				Close();
				if (enterStatus == 0)
				{
					EventCommence(m_myEvent);
					return;
				}
				DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
				displayProperties.m_confirmationCallback = ErrorDialogDismised;
				displayProperties.m_titleID = LanguageStringIdentifier.EVENT_ENTER_NOT_OPEN_TITLE;
				displayProperties.m_informationLabelID = LanguageStringIdentifier.EVENT_ENTER_NOT_OPEN_BODY;
				displayProperties.m_confirmationLabelID = LanguageStringIdentifier.None;
				displayProperties.m_negativeButtonLabelID = LanguageStringIdentifier.ACTION_OK;
				displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
				displayProperties.m_negativeButtonEnabled = false;
				displayProperties.m_closeButtonEnabled = false;
				DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties, true);
			}
		}

		public void ErrorDialogDismised()
		{
		}

		public void UserCancelled()
		{
			m_myEvent = null;
			Close();
		}
	}
}
