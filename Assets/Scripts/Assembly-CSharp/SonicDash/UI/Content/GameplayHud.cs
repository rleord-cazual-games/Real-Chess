using System;
using System.Text;
using SonicDash.Events;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.Missions;
using SonicDash.Player;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Utils;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class GameplayHud : OverlayPage
	{
		[SerializeField]
		protected UnityEvent m_onDashFilled = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onDashRestoreFilledState = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onDashActivated = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onDashEnded = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onMissionCompleted = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onEventCompleted = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onHighscoreReached = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onHideHighScoreBadge = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onDoubleScoreModeStart = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onDoubleScoreModeEnd = new UnityEvent();

		private float m_runningTime;

		private bool m_running;

		private StringBuilder m_stringBuilder = new StringBuilder();

		private bool m_highScoreReached;

		private SpriteInstance m_spriteInstance;

		private GlobalMultiplierBehaviour m_globalMultiplierBehaviour;

		[SerializeField]
		private DistanceRunLabel m_distanceLabel;

		private float m_baseMultiplier;

		private string m_baseMultiplierString = "x1";

		private float m_updatedMultiplier;

		private string m_updatedMultiplierString = "x1";

		private bool m_friendScorePendingToOpen;

		private CachedStringFormatInt m_distanceMetersFormatted = new CachedStringFormatInt("{0}m");

		private CachedStringFormatInt m_distanceKilometersFormatted = new CachedStringFormatInt("{0}km");

		[DefaultPropertyValue("SectionName\nSegmentName")]
		public string Section { get; set; }

		[DefaultPropertyValue("Speed: 12.345")]
		public string Speed { get; set; }

		[DefaultPropertyValue("Time: 678.9")]
		public string RunningTime { get; set; }

		[DefaultPropertyValue("DifficultyTime: 456.7")]
		public string DifficultyTime { get; set; }

		[DefaultPropertyValue("DifficultyTime AtGenerationPoint: 488.8")]
		public string DifficultyTimeAtGenerationPoint { get; set; }

		[DefaultPropertyValue("Difficulty: -1")]
		public string Difficulty { get; set; }

		[DefaultPropertyValue("Difficulty AtGenerationPoint: -1")]
		public string DifficultyAtGenerationPoint { get; set; }

		[DefaultPropertyValue("Hopping")]
		public string PlayerState { get; set; }

		[DefaultPropertyValue("MissionCompleted")]
		public string MissionText { get; set; }

		[DefaultPropertyValue("Stage X Completed")]
		public string EventHeaderText { get; set; }

		[DefaultPropertyValue("Done X Things")]
		public string EventText { get; set; }

		[DefaultPropertyValue(0.8f)]
		public float DashFill { get; set; }

		[DefaultPropertyValue(9001)]
		public long CurrentScore
		{
			get
			{
				long totalScore = MonoSingleton<Scoring>.Instance.GetTotalScore();
				if (!m_highScoreReached && totalScore > MonoSingleton<Scoring>.Instance.PreviousBestScore)
				{
					if (MonoSingleton<Scoring>.Instance.PreviousBestScore > 0)
					{
						m_onHighscoreReached.Invoke();
					}
					m_highScoreReached = true;
				}
				return totalScore;
			}
			set
			{
			}
		}

		[DefaultPropertyValue(false)]
		public bool ProgressEventIsActive
		{
			get
			{
				if (MonoSingleton<EventsController>.Instance != null && MonoSingleton<EventsController>.Instance.HasEnrolledEvent())
				{
					SonicDash.Events.Event lastActiveEvent = MonoSingleton<EventsController>.Instance.LastActiveEvent;
					if (lastActiveEvent != null)
					{
						return lastActiveEvent.GetNumProgressRewards() > 0;
					}
				}
				return false;
			}
			set
			{
			}
		}

		[DefaultPropertyValue("No Active Event")]
		public string CurrentEvent
		{
			get
			{
				return MonoSingleton<EventsController>.Instance.GetEnrolledEventTitle();
			}
			set
			{
			}
		}

		[DefaultPropertyValue(999)]
		public int CurrentEventScore
		{
			get
			{
				SonicDash.Events.Event lastActiveEvent = MonoSingleton<EventsController>.Instance.LastActiveEvent;
				if (lastActiveEvent != null)
				{
					return lastActiveEvent.Progress;
				}
				return 0;
			}
			set
			{
			}
		}

		[DefaultPropertyValue(false)]
		public bool EventUsingSprite
		{
			get
			{
				SonicDash.Events.Event lastActiveEvent = MonoSingleton<EventsController>.Instance.LastActiveEvent;
				if (lastActiveEvent != null && lastActiveEvent.Def.SpecialBoss != null)
				{
					SpriteInstance instance;
					BossDamageMultiplier equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<BossDamageMultiplier>(out instance);
					return equippedBehaviour != null;
				}
				return false;
			}
			set
			{
			}
		}

		[DefaultPropertyValue(false)]
		public bool EventScoreOverThousand
		{
			get
			{
				SonicDash.Events.Event lastActiveEvent = MonoSingleton<EventsController>.Instance.LastActiveEvent;
				if (lastActiveEvent != null)
				{
					return lastActiveEvent.GetLocalPlayerScore() >= 1000;
				}
				return false;
			}
			set
			{
			}
		}

		[DefaultPropertyValue(61765)]
		public int CurrentRings
		{
			get
			{
				return MonoSingleton<Scoring>.Instance.CurrentHeldRings;
			}
			set
			{
			}
		}

		[DefaultPropertyValue(123)]
		public int CurrentRedStarRings
		{
			get
			{
				int num = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_Run);
				int num2 = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_BetweenRevives);
				int redStarRings = SonicDash.PlayerState.Instance.RedStarRings;
				return Math.Min(num - num2, redStarRings) + num2;
			}
			set
			{
			}
		}

		[DefaultPropertyValue("x11")]
		public string BaseGlobalMultiplier
		{
			get
			{
				float globalMultiplier = SonicDash.PlayerState.Instance.GlobalMultiplier;
				if (globalMultiplier != m_baseMultiplier)
				{
					m_baseMultiplier = globalMultiplier;
					m_baseMultiplierString = string.Format("x{0}", globalMultiplier.ToString());
				}
				return m_baseMultiplierString;
			}
			set
			{
			}
		}

		[DefaultPropertyValue("x99")]
		public string UpdatedGlobalMultiplier
		{
			get
			{
				float num = SonicDash.PlayerState.Instance.GlobalMultiplier;
				if (m_spriteInstance == null && m_globalMultiplierBehaviour == null)
				{
					m_globalMultiplierBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<GlobalMultiplierBehaviour>(out m_spriteInstance);
				}
				float num2 = 0f;
				if (m_globalMultiplierBehaviour != null)
				{
					num2 = m_globalMultiplierBehaviour.GetExtraMultiplier(m_spriteInstance);
					num += num2;
				}
				num += MonoSingleton<Scoring>.Instance.TurboBoostScoreForThisRunOnly;
				if (MonoSingleton<Team>.Instance.CurrentCharacter.IsInScoreDoublerMode())
				{
					num *= 2f;
				}
				if (num != m_updatedMultiplier)
				{
					m_updatedMultiplier = num;
					m_updatedMultiplierString = string.Format("x{0}", num.ToString());
				}
				return m_updatedMultiplierString;
			}
			set
			{
			}
		}

		[DefaultPropertyValue("0.5")]
		public float ScoreDoublerModeRemaining
		{
			get
			{
				return MonoSingleton<Team>.Instance.CurrentCharacter.ScoreDoublerModeRemaining;
			}
			set
			{
			}
		}

		public bool IsMultiplierSpriteUsed
		{
			get
			{
				return m_spriteInstance != null;
			}
			set
			{
			}
		}

		public UnityEngine.Sprite SpriteMultiplierImage
		{
			get
			{
				return (m_spriteInstance == null) ? null : m_spriteInstance.DisplayImage;
			}
			set
			{
			}
		}

		public Color SpriteMultiplierColor
		{
			get
			{
				return (m_spriteInstance == null) ? Color.black : m_spriteInstance.Parent.PrimaryColour;
			}
			set
			{
			}
		}

		public float SpriteMultiplierValue
		{
			get
			{
				return (m_spriteInstance == null) ? 0f : ((GlobalMultiplierBehaviour)m_spriteInstance.Behaviour).GetExtraMultiplier(m_spriteInstance);
			}
			set
			{
			}
		}

		public string SpriteMultiplierValueAsPercentageString
		{
			get
			{
				return string.Format("+{0}%", SpriteMultiplierValue * 100f);
			}
			set
			{
			}
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("EndRunning", this);
			HLEventDispatch.RegisterInterest("OnDashFilled", this);
			HLEventDispatch.RegisterInterest("OnDashActivated", this);
			HLEventDispatch.RegisterInterest("OnDashEnded", this);
			HLEventDispatch.RegisterInterest("ShowMissionCompleted", this);
			HLEventDispatch.RegisterInterest("ShowEventCompleted", this);
			HLEventDispatch.RegisterInterest("DoubleScoreModeStarted", this);
			HLEventDispatch.RegisterInterest("DoubleScoreModeEnded", this);
			if (DashFill == 1f)
			{
				m_onDashRestoreFilledState.Invoke();
			}
			if (m_friendScorePendingToOpen)
			{
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_friend_score);
			}
		}

		protected override void Start()
		{
			base.Start();
			DebugStatusBar.s_gameplayHUD = this;
			HLEventDispatch.RegisterInterest("StartRunning", this);
		}

		protected void Update()
		{
			if (!(MonoSingleton<Team>.Instance == null) && !(MonoSingleton<Team>.Instance.CurrentCharacter == null))
			{
				int num = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_Run);
				if (num >= 10000)
				{
					m_distanceLabel.Distance = m_distanceKilometersFormatted.GetString(num / 1000);
				}
				else
				{
					m_distanceLabel.Distance = m_distanceMetersFormatted.GetString(num);
				}
				DashFill = MonoSingleton<Dashing>.Instance.GetChargeProgress();
			}
		}

		protected override void HideComplete()
		{
			base.HideComplete();
			HLEventDispatch.UnregisterInterest("EndRunning", this);
			HLEventDispatch.UnregisterInterest("OnDashFilled", this);
			HLEventDispatch.UnregisterInterest("OnDashActivated", this);
			HLEventDispatch.UnregisterInterest("OnDashEnded", this);
			HLEventDispatch.UnregisterInterest("OnRevive", this);
			HLEventDispatch.UnregisterInterest("ShowMissionCompleted", this);
			HLEventDispatch.UnregisterInterest("ShowEventCompleted", this);
			HLEventDispatch.UnregisterInterest("DoubleScoreModeStarted", this);
			HLEventDispatch.UnregisterInterest("DoubleScoreModeEnded", this);
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.ingame_friend_score))
			{
				OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_friend_score);
				m_friendScorePendingToOpen = true;
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			HLEventDispatch.UnregisterInterest("StartRunning", this);
		}

		private void Event_StartRunning()
		{
			m_highScoreReached = false;
			m_running = true;
			m_runningTime = 0f;
			m_spriteInstance = null;
			m_globalMultiplierBehaviour = null;
			m_onDashEnded.Invoke();
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			m_onDashEnded.Invoke();
			if (m_highScoreReached)
			{
				m_onHideHighScoreBadge.Invoke();
			}
			m_running = false;
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_dashchargedprompt);
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_freerevive);
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_combo_protected);
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_mission);
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_event);
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_countdown);
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.sprite_ingame_feedback);
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.combo);
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_ringsbanked);
			m_friendScorePendingToOpen = false;
		}

		private void Event_OnDashFilled()
		{
			m_onDashFilled.Invoke();
		}

		private void Event_OnDashActivated()
		{
			m_onDashActivated.Invoke();
		}

		private void Event_OnDashEnded()
		{
			m_onDashEnded.Invoke();
		}

		private void Event_ShowMissionCompleted(Mission mission)
		{
			MissionText = mission.Description;
			m_onMissionCompleted.Invoke();
		}

		private void Event_ShowEventCompleted(string headerText, string displayText)
		{
			EventHeaderText = headerText;
			EventText = displayText;
			m_onEventCompleted.Invoke();
		}

		private void Event_DoubleScoreModeStarted()
		{
			m_onDoubleScoreModeStart.Invoke();
		}

		private void Event_DoubleScoreModeEnded()
		{
			m_onDoubleScoreModeEnd.Invoke();
		}
	}
}
