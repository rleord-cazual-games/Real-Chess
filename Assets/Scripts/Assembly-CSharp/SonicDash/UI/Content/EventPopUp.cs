using UnityEngine;

namespace SonicDash.UI.Content
{
	public class EventPopUp : MonoBehaviour
	{
		public enum PopUpType
		{
			HurryUp = 0,
			TimesUp = 1
		}

		private static PopUpType s_showNext;

		[SerializeField]
		private PropertyReference m_hurryUp;

		[SerializeField]
		private PropertyReference m_timesUp;

		public void Setup()
		{
			PropertyReference propertyReference = null;
			switch (s_showNext)
			{
			case PopUpType.HurryUp:
				propertyReference = m_hurryUp;
				break;
			case PopUpType.TimesUp:
				propertyReference = m_timesUp;
				break;
			}
			if (m_hurryUp != null)
			{
				m_hurryUp.Set(propertyReference == m_hurryUp);
			}
			if (m_timesUp != null)
			{
				m_timesUp.Set(propertyReference == m_timesUp);
			}
		}

		public static void ShowNext(PopUpType showNext)
		{
			s_showNext = showNext;
		}
	}
}
