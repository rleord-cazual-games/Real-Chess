using System;
using System.Collections.Generic;
using SonicDash.Events;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	[RequireComponent(typeof(ABTesting))]
	public class DialogContentController : MonoBehaviour
	{
		[Serializable]
		public class DialogContent
		{
			[SerializeField]
			public string m_contentName = string.Empty;

			[SerializeField]
			public UnityEvent m_showContent;

			[SerializeField]
			public UnityEvent m_hideContent;
		}

		[SerializeField]
		private string m_contentToShow = "shadow";

		[SerializeField]
		private bool m_updateContentOnEnable;

		[SerializeField]
		private List<DialogContent> m_contentList;

		[SerializeField]
		private UnityEvent m_failSafeClosePage;

		private SonicDash.Events.Event m_currentEvent;

		public SonicDash.Events.Event CurrentEvent
		{
			get
			{
				return m_currentEvent;
			}
		}

		private void OnEnable()
		{
			if (m_updateContentOnEnable)
			{
				SetContent(m_contentToShow);
			}
		}

		public void SetContent(string contentId, SonicDash.Events.Event newEvent = null)
		{
			if (string.IsNullOrEmpty(contentId))
			{
				return;
			}
			int num = -1;
			for (int i = 0; i < m_contentList.Count; i++)
			{
				if (m_contentList[i].m_contentName.Equals(contentId))
				{
					num = i;
				}
				else
				{
					m_contentList[i].m_hideContent.Invoke();
				}
			}
			if (num > -1)
			{
				m_contentList[num].m_showContent.Invoke();
			}
			else
			{
				m_failSafeClosePage.Invoke();
			}
			m_currentEvent = newEvent;
		}
	}
}
