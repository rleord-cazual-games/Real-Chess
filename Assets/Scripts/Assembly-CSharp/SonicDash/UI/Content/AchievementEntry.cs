using UnityEngine;

namespace SonicDash.UI.Content
{
	public class AchievementEntry : MonoBehaviour
	{
		private Achievement m_theAchievement;

		public string Title
		{
			get
			{
				if (m_theAchievement != null)
				{
					return m_theAchievement.Title;
				}
				return "Title Text";
			}
			private set
			{
			}
		}

		public string Info
		{
			get
			{
				if (m_theAchievement != null)
				{
					return m_theAchievement.Info;
				}
				return "Info Text";
			}
			private set
			{
			}
		}

		public Sprite Image
		{
			get
			{
				if (m_theAchievement != null)
				{
					return m_theAchievement.Image;
				}
				return null;
			}
			private set
			{
			}
		}

		public bool Unlocked
		{
			get
			{
				if (m_theAchievement != null)
				{
					return m_theAchievement.Unlocked;
				}
				return false;
			}
			private set
			{
			}
		}

		public void Setup(Achievement theAchievement)
		{
			m_theAchievement = theAchievement;
		}
	}
}
