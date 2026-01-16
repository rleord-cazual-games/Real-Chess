using System.Collections.Generic;
using Hardlight.Localisation;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class AchievementsMenu : MenuPage
	{
		[SerializeField]
		private GameObject m_achievementEntry;

		[SerializeField]
		private GameObject m_achievementsPanel;

		[SerializeField]
		private PropertyReference m_countText;

		[SerializeField]
		private PropertyReference m_countLocalisedText;

		private bool m_refreshText;

		public override void Show(object parameters)
		{
			base.Show(parameters);
			RefreshAchievementList();
			m_refreshText = true;
		}

		public void Update()
		{
			if (m_refreshText)
			{
				RefreshText();
				m_refreshText = false;
			}
		}

		private void RefreshText()
		{
			if (m_countText != null && m_countLocalisedText != null)
			{
				int num = MonoSingleton<AchievementsManager>.Instance.CalcNumAchievementsUnlocked();
				int numAchievements = MonoSingleton<AchievementsManager>.Instance.GetNumAchievements();
				HLLocalisedString component = m_countText.target.gameObject.GetComponent<HLLocalisedString>();
				component.FormatString(num.ToString(), numAchievements.ToString());
			}
		}

		private void RefreshAchievementList()
		{
			if (m_achievementsPanel == null || m_achievementEntry == null)
			{
				return;
			}
			RectTransform rectTransform = (RectTransform)m_achievementsPanel.transform;
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < rectTransform.childCount; i++)
			{
				Transform child = rectTransform.GetChild(i);
				if (child.gameObject.tag == "Achievement Menu Entry")
				{
					RectTransform item = (RectTransform)child;
					list.Add(item);
				}
			}
			if (list.Count <= 0)
			{
				return;
			}
			int numAchievements = MonoSingleton<AchievementsManager>.Instance.GetNumAchievements();
			for (int j = 0; j < list.Count; j++)
			{
				if (j < numAchievements)
				{
					AchievementEntry componentInChildren = list[j].gameObject.GetComponentInChildren<AchievementEntry>();
					componentInChildren.Setup(MonoSingleton<AchievementsManager>.Instance.GetAchievement(j));
				}
				else
				{
					list[j].parent = null;
					Object.Destroy(list[j]);
				}
			}
			for (int k = list.Count; k < numAchievements; k++)
			{
				GameObject gameObject = Object.Instantiate(m_achievementEntry);
				RectTransform rectTransform2 = (RectTransform)gameObject.transform;
				rectTransform2.SetParent(rectTransform, false);
				AchievementEntry componentInChildren2 = rectTransform2.gameObject.GetComponentInChildren<AchievementEntry>();
				componentInChildren2.Setup(MonoSingleton<AchievementsManager>.Instance.GetAchievement(k));
			}
		}

		public void DisplayAchievements()
		{
			MonoSingleton<AchievementsManager>.Instance.ReportAllProgress();
			SLPluginSocial.DisplayAchievements();
		}
	}
}
