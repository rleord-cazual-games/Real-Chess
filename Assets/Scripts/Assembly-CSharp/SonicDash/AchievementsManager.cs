using System;

namespace SonicDash
{
	public class AchievementsManager : MonoSingleton<AchievementsManager>
	{
		private Achievement[] m_achievements;

		[NonSerialized]
		public bool m_dirtyAchievement;

		protected override void Awake()
		{
			base.Awake();
			m_achievements = base.gameObject.GetComponentsInChildren<Achievement>(false);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			ReportAllProgress();
		}

		public int GetNumAchievements()
		{
			return m_achievements.Length;
		}

		public Achievement GetAchievement(int index)
		{
			if (index >= 0 && index < GetNumAchievements())
			{
				return m_achievements[index];
			}
			return null;
		}

		public int CalcNumAchievementsUnlocked()
		{
			int num = 0;
			int num2 = m_achievements.Length;
			for (int i = 0; i < num2; i++)
			{
				Achievement achievement = m_achievements[i];
				if (achievement.Unlocked)
				{
					num++;
				}
			}
			return num;
		}

		protected void LateUpdate()
		{
			if (!m_dirtyAchievement || MonoSingleton<GameFlow>.Instance.RunInProgress)
			{
				return;
			}
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Achievement progress"))
			{
				int num = m_achievements.Length;
				for (int i = 0; i < num; i++)
				{
					Achievement achievement = m_achievements[i];
					if (achievement.m_dirty)
					{
						playerStateWriter.PlayerState.SetAchievementProgress(achievement.name, achievement.m_pendingCompletion);
						SLPluginSocial.ReportAchievement(achievement.AchievementID, achievement.m_pendingCompletion);
						achievement.m_dirty = false;
						achievement.m_pendingCompletion = 0f;
					}
				}
			}
			m_dirtyAchievement = false;
		}

		public void ReportAllProgress()
		{
			int num = m_achievements.Length;
			for (int i = 0; i < num; i++)
			{
				Achievement achievement = m_achievements[i];
				SLPluginSocial.ReportAchievement(achievement.AchievementID, achievement.Progress);
			}
		}
	}
}
