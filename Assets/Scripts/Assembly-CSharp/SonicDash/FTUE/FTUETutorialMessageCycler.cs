using UnityEngine;

namespace SonicDash.FTUE
{
	public class FTUETutorialMessageCycler : MonoBehaviour
	{
		public static FTUETutorialMessageCycler LastActive;

		public const string rewind_tutorial_message = "RewindTutorialMessage";

		[SerializeField]
		private GameObject[] m_mesageElements;

		private int m_index;

		protected void Awake()
		{
			HLEventDispatch.RegisterInterest("RewindTutorialMessage", this);
		}

		protected void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		protected void OnDisable()
		{
			if (m_mesageElements != null && m_mesageElements.Length > 0)
			{
				m_mesageElements[m_index].SetActive(false);
				m_index++;
				if (m_index >= m_mesageElements.Length)
				{
					m_index = 0;
				}
				m_mesageElements[m_index].SetActive(true);
				LastActive = this;
			}
		}

		private void Event_RewindTutorialMessage()
		{
			if (LastActive != null && LastActive.Equals(this) && m_mesageElements != null && m_mesageElements.Length > 0)
			{
				m_mesageElements[m_index].SetActive(false);
				m_index--;
				if (m_index < 0)
				{
					m_index = m_mesageElements.Length - 1;
				}
				m_mesageElements[m_index].SetActive(true);
				LastActive = null;
			}
		}
	}
}
