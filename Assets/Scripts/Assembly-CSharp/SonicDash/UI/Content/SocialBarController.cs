using System;
using System.Collections.Generic;
using SonicDash.AgeRangeLimit;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class SocialBarController : MonoBehaviour
	{
		[Serializable]
		public class SocialBarContent
		{
			[SerializeField]
			public string m_contentName = string.Empty;

			[SerializeField]
			public bool m_includeInCycle;

			[SerializeField]
			public bool m_ageGated;

			[SerializeField]
			public GameObject m_gameObject;

			[SerializeField]
			public UnityEvent m_showContent;

			[SerializeField]
			public UnityEvent m_hideContent;
		}

		public enum SocialBarLocation
		{
			None = 0,
			ProgressLadder = 1,
			LeaderBoard = 2
		}

		[SerializeField]
		private float m_cycleFrequencyInSeconds = 15f;

		[SerializeField]
		private List<SocialBarContent> m_contentList;

		private List<int> m_enabledContent;

		private int m_currentContent;

		private float m_timer = -1f;

		private void OnEnable()
		{
			if (m_enabledContent == null)
			{
				m_enabledContent = new List<int>();
			}
			m_enabledContent.Clear();
			for (int i = 0; i < m_contentList.Count; i++)
			{
				if (m_contentList[i].m_includeInCycle && (!MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Social) || !m_contentList[i].m_ageGated || (m_contentList[i].m_ageGated && !SLPluginSocial.IsSocialLoggedIn())))
				{
					m_enabledContent.Add(i);
				}
			}
			UpdateContent();
		}

		private void Update()
		{
			if (m_enabledContent != null && m_enabledContent.Count > 1)
			{
				if (m_timer < 0f)
				{
					m_timer = m_cycleFrequencyInSeconds;
					UpdateContent();
				}
				else
				{
					m_timer -= Time.deltaTime;
				}
			}
		}

		private void UpdateContent()
		{
			RefreshFacebookContentState();
			m_currentContent++;
			if (m_currentContent >= m_enabledContent.Count)
			{
				m_currentContent = 0;
			}
			if (m_enabledContent[m_currentContent] < m_contentList.Count)
			{
				SwapContent(m_enabledContent[m_currentContent]);
			}
			else if (m_contentList != null && m_contentList[0] != null)
			{
				SwapContent(m_enabledContent[0]);
			}
		}

		private void SwapContent(int contentToActivate)
		{
			if (m_contentList == null)
			{
				return;
			}
			for (int i = 0; i < m_contentList.Count; i++)
			{
				if (i == contentToActivate)
				{
					m_contentList[i].m_showContent.Invoke();
				}
				else if (m_contentList[i].m_gameObject.activeInHierarchy)
				{
					m_contentList[i].m_hideContent.Invoke();
				}
			}
		}

		private void RefreshFacebookContentState()
		{
			if (m_contentList == null)
			{
				return;
			}
			for (int i = 0; i < m_contentList.Count; i++)
			{
				if (m_contentList[i].m_ageGated && (MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Social) || SLPluginSocial.IsSocialLoggedIn()))
				{
					RemoveElementFromEnabledContent(i);
				}
			}
		}

		private void RemoveElementFromEnabledContent(int value)
		{
			int num = -1;
			if (m_enabledContent == null)
			{
				return;
			}
			for (int i = 0; i < m_enabledContent.Count; i++)
			{
				if (m_enabledContent[i] == value)
				{
					num = i;
				}
			}
			if (num != -1)
			{
				m_enabledContent.RemoveAt(num);
			}
		}
	}
}
