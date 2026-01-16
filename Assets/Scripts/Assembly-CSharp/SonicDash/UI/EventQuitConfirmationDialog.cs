using System;

namespace SonicDash.UI
{
	public class EventQuitConfirmationDialog : DialogPage
	{
		private Action m_positiveCallback;

		public override void Show(object parameters)
		{
			m_positiveCallback = (Action)parameters;
			base.Show(parameters);
		}

		public void Action_Yes()
		{
			m_positiveCallback();
		}
	}
}
