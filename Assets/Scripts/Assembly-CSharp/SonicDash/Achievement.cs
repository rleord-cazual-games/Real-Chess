using System;
using Hardlight.Localisation;
using SonicDash.Missions;
using UnityEngine;

namespace SonicDash
{
	public class Achievement : MonoBehaviour
	{
		public enum AchievementType
		{
			UnlockCharacter = 0,
			UpgradeCharacter = 1,
			UnlockSprite = 2,
			EvolveSprite = 3,
			PlayEvent = 4,
			IncreaseRanking = 5,
			ReachRankingLevel = 6,
			ReachXPLevel = 7,
			CompleteMission = 8,
			SwapCharacter = 9
		}

		[SerializeField]
		private LanguageStringIdentifier m_titleStringId;

		[SerializeField]
		private LanguageStringIdentifier m_infoStringId;

		[SerializeField]
		private AchievementType m_Type;

		[SerializeField]
		private string m_AchievementID = string.Empty;

		[SerializeField]
		private string m_AchievementID_Google = string.Empty;

		[SerializeField]
		private int m_NumericalTarget = 1;

		[SerializeField]
		private bool m_Partial;

		[SerializeField]
		private bool m_Maximum;

		[SerializeField]
		private Sprite m_Image;

		[NonSerialized]
		public bool m_dirty;

		[NonSerialized]
		public float m_pendingCompletion;

		public string AchievementID
		{
			get
			{
				return m_AchievementID_Google;
			}
		}

		public AchievementType AType
		{
			get
			{
				return m_Type;
			}
		}

		public int Target
		{
			get
			{
				return m_NumericalTarget;
			}
		}

		public bool Partial
		{
			get
			{
				return m_Partial;
			}
		}

		public bool Maximum
		{
			get
			{
				return m_Maximum;
			}
		}

		public string Title
		{
			get
			{
				return HLLanguage.Strings.GetString(m_titleStringId);
			}
		}

		public string Info
		{
			get
			{
				return HLLanguage.Strings.GetString(m_infoStringId);
			}
		}

		public float Progress
		{
			get
			{
				float value = 0f;
				PlayerState.Instance.AchievementProgress.TryGetValue(base.name, out value);
				return value;
			}
		}

		public bool Unlocked
		{
			get
			{
				return Progress >= 100f;
			}
		}

		public Sprite Image
		{
			get
			{
				if (m_Image != null)
				{
					return m_Image;
				}
				return null;
			}
		}

		public void SetTitleStringId(LanguageStringIdentifier titleId)
		{
			m_titleStringId = titleId;
		}

		public void SetInfoStringId(LanguageStringIdentifier infoId)
		{
			m_infoStringId = infoId;
		}

		private void Start()
		{
			switch (m_Type)
			{
			case AchievementType.UnlockCharacter:
				HLEventDispatch.RegisterInterest("OnUnlockCharacter", this);
				break;
			case AchievementType.UpgradeCharacter:
				HLEventDispatch.RegisterInterest("OnUpgradeCharacter", this);
				break;
			case AchievementType.UnlockSprite:
				HLEventDispatch.RegisterInterest("OnUnlockSprite", this);
				break;
			case AchievementType.EvolveSprite:
				HLEventDispatch.RegisterInterest("OnEvolveSprite", this);
				break;
			case AchievementType.PlayEvent:
				HLEventDispatch.RegisterInterest("OnEventCompleted", this);
				break;
			case AchievementType.IncreaseRanking:
			case AchievementType.ReachRankingLevel:
				HLEventDispatch.RegisterInterest("EventPlayerRankChanged", this);
				break;
			case AchievementType.ReachXPLevel:
				HLEventDispatch.RegisterInterest("OnIncreaseXPLevel", this);
				break;
			case AchievementType.CompleteMission:
				HLEventDispatch.RegisterInterest("OnMissionCompleted", this);
				break;
			case AchievementType.SwapCharacter:
				HLEventDispatch.RegisterInterest("EndTeamSwap", this);
				break;
			}
		}

		private void AwardAchievement(float percentComplete = 100f)
		{
			percentComplete = Mathf.Clamp(percentComplete, 0f, 100f);
			m_dirty = true;
			m_pendingCompletion = percentComplete;
			MonoSingleton<AchievementsManager>.Instance.m_dirtyAchievement = true;
		}

		private void Helper_CountCompletedEventTypes(out int current, out int total)
		{
			PlayerStats.Stat[] array = new PlayerStats.Stat[4]
			{
				PlayerStats.Stat.DailyEventPlayed_TotalProfile,
				PlayerStats.Stat.ProgressEventPlayed_TotalProfile,
				PlayerStats.Stat.GlobalEventPlayed_TotalProfile,
				PlayerStats.Stat.RankingEventPlayed_TotalProfile
			};
			current = 0;
			total = array.Length;
			PlayerStats.Stat[] array2 = array;
			foreach (PlayerStats.Stat stat in array2)
			{
				long stat2 = MonoSingleton<PlayerStats>.Instance.GetStat(stat);
				if (stat2 > 0)
				{
					current++;
				}
			}
		}

		public void Event_OnUnlockCharacter(PlayerStateWriter writer)
		{
			if (base.gameObject.activeInHierarchy && m_Type == AchievementType.UnlockCharacter)
			{
				if (Target != 0)
				{
					long stat = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CharactersUnlocked_TotalProfile);
					AwardAchievement((float)stat * 100f / (float)Target);
				}
				else
				{
					AwardAchievement();
				}
			}
		}

		public void Event_OnUpgradeCharacter()
		{
			if (base.gameObject.activeInHierarchy && m_Type == AchievementType.UpgradeCharacter)
			{
				if (Target != 0)
				{
					long stat = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CharactersFullyUpgraded_TotalProfile);
					AwardAchievement((float)stat * 100f / (float)Target);
				}
				else
				{
					AwardAchievement();
				}
			}
		}

		public void Event_OnUnlockSprite()
		{
			if (base.gameObject.activeInHierarchy && m_Type == AchievementType.UnlockSprite)
			{
				if (Target != 0)
				{
					long stat = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.SpritesUnlocked_TotalProfile);
					AwardAchievement((float)stat * 100f / (float)Target);
				}
				else
				{
					AwardAchievement();
				}
			}
		}

		public void Event_OnEvolveSprite()
		{
			if (!base.gameObject.activeInHierarchy || m_Type != AchievementType.EvolveSprite)
			{
				return;
			}
			bool flag = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.SpritesEvolved_TotalProfile) > 0;
			long stat = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.SpritesFullyEvolved_TotalProfile);
			if (Partial)
			{
				if (flag)
				{
					AwardAchievement();
				}
			}
			else if (Target != 0)
			{
				AwardAchievement((float)stat * 100f / (float)Target);
			}
			else
			{
				AwardAchievement();
			}
		}

		public void Event_OnEventCompleted()
		{
			if (base.gameObject.activeInHierarchy && m_Type == AchievementType.PlayEvent)
			{
				if (Target != 0 || Maximum)
				{
					int current = 0;
					int total = 0;
					Helper_CountCompletedEventTypes(out current, out total);
					int num = ((!Maximum) ? Target : total);
					AwardAchievement((float)current * 100f / (float)num);
				}
				else
				{
					AwardAchievement();
				}
			}
		}

		public void Event_EventPlayerRankChanged()
		{
			if (base.gameObject.activeInHierarchy)
			{
				int playerRank = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank;
				if (m_Type == AchievementType.IncreaseRanking && playerRank != 0)
				{
					AwardAchievement();
				}
				if (m_Type == AchievementType.ReachRankingLevel && Target > 0 && playerRank == Target)
				{
					AwardAchievement();
				}
			}
		}

		public void Event_OnIncreaseXPLevel()
		{
			if (base.gameObject.activeInHierarchy && m_Type == AchievementType.ReachXPLevel && Target > 0)
			{
				long num = PlayerState.Instance.GetXPLevel;
				AwardAchievement((float)(num + 1) * 100f / (float)Target);
			}
		}

		public void Event_OnMissionCompleted(Mission mission)
		{
			if (base.gameObject.activeInHierarchy && m_Type == AchievementType.CompleteMission)
			{
				if (Target != 0)
				{
					long stat = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile);
					AwardAchievement((float)stat * 100f / (float)Target);
				}
				else
				{
					AwardAchievement();
				}
			}
		}

		public void Event_EndTeamSwap()
		{
			if (base.gameObject.activeInHierarchy && m_Type == AchievementType.SwapCharacter && Target != 0)
			{
				long stat = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.SwappedCharacters_TotalProfile);
				AwardAchievement((float)stat * 100f / (float)Target);
			}
		}
	}
}
