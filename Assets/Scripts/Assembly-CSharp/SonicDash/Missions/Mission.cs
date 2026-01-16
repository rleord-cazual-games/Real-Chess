using System;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.FTUE;
using SonicDash.Inventory;
using SonicDash.Objects;
using SonicDash.Player;
using UnityEngine;

namespace SonicDash.Missions
{
	public class Mission : MonoBehaviour
	{
		public enum SecondaryCriteriaFunction
		{
			NoSecondaryCriteria = 0,
			MustBeEqualToSecondaryCriteria = 1,
			MustBeAtLeastSecondaryCriteria = 2
		}

		public CharacterDefines.Type m_RequiredCharacter;

		public int m_NumericalTarget;

		public int m_ID;

		public bool m_IsChainA = true;

		public bool m_IsFTUEMission;

		public PowerUp.Type m_PowerUpType;

		public string m_skipProductID = string.Empty;

		public bool m_IsDLC;

		public bool m_AnyType;

		private bool m_Complete;

		private bool m_Skipped;

		public bool m_InOneRun = true;

		public bool m_endRunOnCompletion;

		[BitMask(typeof(FTUEManager.Phase))]
		public FTUEManager.Phase m_completeFTUEPhaseOnCompletion = FTUEManager.Phase.FTUE_Start;

		private bool m_everActivated;

		private Reward[] m_rewards;

		private int m_runStageIdx;

		[SerializeField]
		private FTUEActionTelemetryEvent m_OnComplete;

		[SerializeField]
		private FTUEActionTelemetryEvent m_OnAward;

		private long m_progress;

		private long m_primaryProgressAtStart;

		private long m_secondaryProgress;

		private long m_secondaryProgressAtStart;

		private string m_description;

		private CharacterDefines.Type m_currentCharacterType;

		private MissionCriteria m_trackingPrimaryCriteria;

		private MissionCriteria m_trackingSecondaryCriteria;

		[SerializeField]
		private MissionCriteria.CriteriaType m_primaryCriteria;

		[SerializeField]
		private MissionCriteria.CriteriaType m_secondaryCriteria;

		[SerializeField]
		private SecondaryCriteriaFunction m_secondaryFunction;

		[SerializeField]
		private int m_secondaryTarget;

		[SerializeField]
		private LanguageStringIdentifier m_descriptionId;

		public int m_skipCostIndex;

		[SerializeField]
		private Sprite m_image;

		public InboxManager.InboxItem InboxItemRewarded { get; private set; }

		public bool Complete
		{
			get
			{
				return m_Complete;
			}
		}

		public MissionCriteria.CriteriaType PrimaryCriteria
		{
			get
			{
				return m_primaryCriteria;
			}
		}

		public MissionCriteria.CriteriaType SecondaryCriteria
		{
			get
			{
				return m_secondaryCriteria;
			}
		}

		public SecondaryCriteriaFunction SecondaryFunction
		{
			get
			{
				return m_secondaryFunction;
			}
		}

		public int SecondaryTarget
		{
			get
			{
				return m_secondaryTarget;
			}
		}

		public LanguageStringIdentifier DescriptionId
		{
			get
			{
				return m_descriptionId;
			}
		}

		public string Description
		{
			get
			{
				return m_description;
			}
		}

		public Sprite Image
		{
			get
			{
				if (m_image != null)
				{
					return m_image;
				}
				if (m_trackingPrimaryCriteria != null)
				{
					return m_trackingPrimaryCriteria.Image;
				}
				return null;
			}
		}

		public string SkipProductID
		{
			get
			{
				return m_skipProductID;
			}
			set
			{
				m_skipProductID = value;
			}
		}

		public long Progress
		{
			get
			{
				return m_progress;
			}
		}

		public int SkipCostIndex
		{
			get
			{
				return m_skipCostIndex;
			}
			set
			{
				m_skipCostIndex = value;
			}
		}

		public int GetRunStageIdx()
		{
			return m_runStageIdx;
		}

		public void GetProgressFromPlayerState()
		{
			if (!m_InOneRun)
			{
				if (m_IsChainA)
				{
					m_progress = PlayerState.Instance.ChainAMissionProgress;
				}
				else
				{
					m_progress = PlayerState.Instance.ChainBMissionProgress;
				}
			}
			else
			{
				m_progress = 0L;
			}
		}

		private void Awake()
		{
			m_description = GetDescriptionInternal();
		}

		private void Start()
		{
			MonoSingleton<MissionManager>.Instance.Add(this);
		}

		private void Update()
		{
			if (m_Complete)
			{
				return;
			}
			bool flag = false;
			long num = CalculateProgress();
			int numericalTarget = m_NumericalTarget;
			if (num >= numericalTarget)
			{
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			m_Complete = true;
			m_runStageIdx = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.Stages_Run);
			MonoSingleton<MissionManager>.Instance.Completed(this);
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.MissionsCompleted, 1L);
			HLEventDispatch.GenerateEvent("OnMissionCompleted", this);
			if (m_OnComplete != null)
			{
				m_OnComplete.TriggerFTUEActionTelemetryEvent();
			}
			if (m_endRunOnCompletion)
			{
				using (PlayerStateWriter parameter = new PlayerStateWriter("Mission Run End"))
				{
					HLEventDispatch.GenerateEvent("EndRunning", parameter, "EndedByMission");
				}
			}
		}

		private string GetDescriptionInternal()
		{
			if (HLLanguage.Strings != null)
			{
				string text = null;
				if (m_descriptionId != LanguageStringIdentifier.None)
				{
					text = HLLanguage.Strings.GetString(m_descriptionId);
				}
				else if (m_trackingPrimaryCriteria != null)
				{
					text = m_trackingPrimaryCriteria.InfoText;
				}
				if (text != null)
				{
					return string.Format(text, m_NumericalTarget, m_secondaryTarget);
				}
			}
			return null;
		}

		public void StartMission()
		{
			base.gameObject.SetActive(true);
			m_rewards = base.gameObject.GetComponents<Reward>();
			GetProgressFromPlayerState();
			m_trackingPrimaryCriteria = MonoSingleton<MissionManager>.Instance.FindMissionCriteriaByType(m_primaryCriteria);
			if (!m_everActivated && m_trackingPrimaryCriteria != null && !m_trackingPrimaryCriteria.IsPeakCriteria())
			{
				m_primaryProgressAtStart = m_trackingPrimaryCriteria.GetStartingProgress();
			}
			else
			{
				m_primaryProgressAtStart = 0L;
			}
			if (m_secondaryFunction != SecondaryCriteriaFunction.NoSecondaryCriteria)
			{
				m_trackingSecondaryCriteria = MonoSingleton<MissionManager>.Instance.FindMissionCriteriaByType(m_secondaryCriteria);
				if (!m_everActivated && m_trackingSecondaryCriteria != null && !m_trackingSecondaryCriteria.IsPeakCriteria())
				{
					m_secondaryProgressAtStart = m_trackingSecondaryCriteria.GetStartingProgress();
				}
				else
				{
					m_secondaryProgressAtStart = 0L;
				}
			}
			else
			{
				m_trackingSecondaryCriteria = null;
				m_secondaryProgressAtStart = 0L;
			}
			m_everActivated = true;
			m_Complete = false;
			if (m_RequiredCharacter != CharacterDefines.Type.None)
			{
				HLEventDispatch.RegisterInterest("TeamSwapCharacterSelected", this);
			}
			m_currentCharacterType = MonoSingleton<Team>.Instance.CurrentCharacterType;
		}

		public void Reset()
		{
			m_Complete = false;
			m_Skipped = false;
			m_progress = 0L;
			m_secondaryProgress = 0L;
			m_primaryProgressAtStart = 0L;
			m_secondaryProgressAtStart = 0L;
		}

		public void EndRun()
		{
			if (m_InOneRun)
			{
				m_progress = 0L;
				m_secondaryProgress = 0L;
			}
			else if (m_trackingPrimaryCriteria != null)
			{
				m_progress = CalculateProgress();
			}
			m_currentCharacterType = CharacterDefines.Type.None;
			base.gameObject.SetActive(false);
		}

		public void SetComplete(bool skipped)
		{
			m_Complete = true;
			m_Skipped = skipped;
			if (m_OnComplete != null)
			{
				m_OnComplete.TriggerFTUEActionTelemetryEvent();
			}
			if (skipped)
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.MissionSkipped, 1L);
			}
		}

		public bool IsComplete()
		{
			return m_Complete;
		}

		public bool IsSkipped()
		{
			return m_Skipped;
		}

		public void AwardReward(PlayerStateWriter writer)
		{
			if (m_rewards == null)
			{
				m_rewards = base.gameObject.GetComponents<Reward>();
			}
			for (int i = 0; i < m_rewards.Length; i++)
			{
				InboxItemRewarded = MonoSingleton<InboxManager>.Instance.AddItem(LanguageStringIdentifier.INBOX_DEFAULT_TITLE, Description, m_rewards[i].ProductID, m_rewards[i].RewardInteger, writer);
			}
		}

		public void Award(PlayerStateWriter writer)
		{
			AwardReward(writer);
			if (m_OnAward != null)
			{
				m_OnAward.TriggerFTUEActionTelemetryEvent();
			}
			if (!m_Skipped && m_Complete && m_IsFTUEMission)
			{
				MonoSingleton<FTUEManager>.Instance.CompletePhaseImmediately(m_completeFTUEPhaseOnCompletion, writer);
			}
		}

		public float CalculateProgressFactor()
		{
			float num = CalculateProgress();
			float num2 = m_NumericalTarget;
			if (num2 > 0f)
			{
				return num / num2;
			}
			return 0f;
		}

		public void StoreProgress(PlayerStateWriter writer)
		{
			long num = CalculateProgress();
			if (m_IsChainA)
			{
				writer.PlayerState.SetChainAMissionProgress((int)num);
				writer.PlayerState.IncChainAMissionRuns();
			}
			else
			{
				writer.PlayerState.SetChainBMissionProgress((int)num);
				writer.PlayerState.IncChainBMissionRuns();
			}
		}

		private long CalculateProgress()
		{
			long num = m_progress;
			if (m_Complete || m_Skipped)
			{
				num = m_NumericalTarget;
			}
			else if (!base.gameObject.activeSelf)
			{
				num = m_progress;
			}
			else if (HasValidCharacter() && m_trackingPrimaryCriteria != null)
			{
				num = ((!m_trackingPrimaryCriteria.IsPeakCriteria()) ? (m_trackingPrimaryCriteria.GetProgress() - m_primaryProgressAtStart + m_progress) : (m_progress = Math.Max(m_progress, m_trackingPrimaryCriteria.GetProgress())));
				long num2 = 0L;
				if (m_trackingSecondaryCriteria != null)
				{
					num2 = ((!m_trackingSecondaryCriteria.IsPeakCriteria()) ? (m_trackingSecondaryCriteria.GetProgress() - m_secondaryProgressAtStart + m_secondaryProgress) : (m_secondaryProgress = Math.Max(m_secondaryProgress, m_trackingSecondaryCriteria.GetProgress())));
					bool flag = true;
					switch (m_secondaryFunction)
					{
					case SecondaryCriteriaFunction.MustBeEqualToSecondaryCriteria:
						flag = num2 == m_secondaryTarget;
						break;
					case SecondaryCriteriaFunction.MustBeAtLeastSecondaryCriteria:
						flag = num2 >= m_secondaryTarget;
						break;
					}
					if (!flag)
					{
						if (m_trackingPrimaryCriteria.IsPeakCriteria())
						{
							m_primaryProgressAtStart = 0L;
						}
						else
						{
							m_primaryProgressAtStart = m_trackingPrimaryCriteria.GetProgress();
						}
						if (m_trackingSecondaryCriteria.IsPeakCriteria())
						{
							m_secondaryProgressAtStart = 0L;
						}
						else
						{
							m_secondaryProgressAtStart = m_trackingSecondaryCriteria.GetProgress();
						}
						num = 0L;
						m_secondaryProgress = 0L;
						m_progress = 0L;
					}
				}
			}
			return (num <= 0) ? 0 : num;
		}

		public void PowerUpConsumed(PowerUp.Type t)
		{
			if (base.gameObject.activeInHierarchy && HasValidCharacter() && (m_AnyType || t == m_PowerUpType))
			{
				m_progress++;
			}
		}

		private void Event_TeamSwapCharacterSelected()
		{
			if (m_RequiredCharacter == CharacterDefines.Type.None)
			{
				return;
			}
			if (m_currentCharacterType == m_RequiredCharacter)
			{
				if (m_trackingPrimaryCriteria != null)
				{
					if (m_trackingPrimaryCriteria.IsPeakCriteria())
					{
						m_progress = Math.Max(m_trackingPrimaryCriteria.GetProgress(), m_progress);
					}
					else
					{
						m_progress += m_trackingPrimaryCriteria.GetProgress() - m_primaryProgressAtStart;
					}
				}
				if (m_trackingSecondaryCriteria != null)
				{
					if (m_trackingPrimaryCriteria.IsPeakCriteria())
					{
						m_secondaryProgress = Math.Max(m_trackingSecondaryCriteria.GetProgress(), m_secondaryProgress);
					}
					else
					{
						m_secondaryProgress += m_trackingSecondaryCriteria.GetProgress() - m_secondaryProgressAtStart;
					}
				}
			}
			m_currentCharacterType = MonoSingleton<Team>.Instance.CurrentCharacterType;
			if (m_currentCharacterType != m_RequiredCharacter)
			{
				return;
			}
			if (m_trackingPrimaryCriteria != null)
			{
				if (m_trackingPrimaryCriteria.IsPeakCriteria())
				{
					m_primaryProgressAtStart = 0L;
				}
				else
				{
					m_primaryProgressAtStart = m_trackingPrimaryCriteria.GetProgress();
				}
			}
			if (m_trackingSecondaryCriteria != null)
			{
				if (m_trackingPrimaryCriteria.IsPeakCriteria())
				{
					m_secondaryProgressAtStart = 0L;
				}
				else
				{
					m_secondaryProgressAtStart = m_trackingSecondaryCriteria.GetProgress();
				}
			}
		}

		private bool HasValidCharacter()
		{
			return m_RequiredCharacter == CharacterDefines.Type.None || m_RequiredCharacter == m_currentCharacterType;
		}
	}
}
