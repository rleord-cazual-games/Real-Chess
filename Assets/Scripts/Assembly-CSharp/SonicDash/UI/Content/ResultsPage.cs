using System;
using System.Collections.Generic;
using Hardlight;
using Hardlight.Localisation;
using SonicDash.Events;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.Missions;
using SonicDash.Player;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.UI.Converters;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class ResultsPage : MenuPage
	{
		private bool m_watchedAdvertToDoubleRings;

		private int m_ringDisplayTotalMultiplier = 1;

		[SerializeField]
		private UnityEvent m_onFreeRunScores = new UnityEvent();

		[SerializeField]
		private UnityEvent m_onEventScores = new UnityEvent();

		[SerializeField]
		private UnityEvent m_onResetCounters = new UnityEvent();

		[SerializeField]
		private UnityEvent m_onStartCounters = new UnityEvent();

		[SerializeField]
		private UnityEvent m_onNextClicked = new UnityEvent();

		[SerializeField]
		private UnityEvent m_onDoubleRings = new UnityEvent();

		[SerializeField]
		public LeaderboardUIController m_leaderboardUIController;

		[SerializeField]
		public List<GameObject> m_eventMovingObjects;

		[SerializeField]
		public float m_eventVerticalMovingAmount;

		private bool m_refreshScores = true;

		private bool m_wasEvent;

		private SonicDash.Events.Event m_theEvent;

		private SpriteInstance m_multiplierSprite;

		private SpriteInstance m_ringsSprite;

		public long ScoreValue
		{
			get
			{
				if (m_wasEvent)
				{
					return m_theEvent.GetLocalPlayerScore();
				}
				return (!(MonoSingleton<Scoring>.Instance != null)) ? 0 : MonoSingleton<Scoring>.Instance.GetTotalScore();
			}
			private set
			{
			}
		}

		public long ScoreValueFromDistance
		{
			get
			{
				return (!(MonoSingleton<Scoring>.Instance != null)) ? 0 : MonoSingleton<Scoring>.Instance.GetTotalScoreFromCriteria(Scoring.ScoreCriteria.DistanceCovered);
			}
			set
			{
			}
		}

		public long ScoreValueFromEnemies
		{
			get
			{
				return (!(MonoSingleton<Scoring>.Instance != null)) ? 0 : MonoSingleton<Scoring>.Instance.GetTotalScoreFromCriteria(Scoring.ScoreCriteria.EnemiesDestroyed);
			}
			set
			{
			}
		}

		public long ScoreValueFromCombo
		{
			get
			{
				return (!(MonoSingleton<Scoring>.Instance != null)) ? 0 : MonoSingleton<Scoring>.Instance.GetTotalScoreFromCriteria(Scoring.ScoreCriteria.Combo);
			}
			set
			{
			}
		}

		public float GlobalMultiplier
		{
			get
			{
				if (PlayerState.Instance != null)
				{
					return PlayerState.Instance.GlobalMultiplier + MonoSingleton<Scoring>.Instance.TurboBoostScoreForThisRunOnly;
				}
				return 0f;
			}
			set
			{
			}
		}

		public string GlobalMultiplierAsPercentageString
		{
			get
			{
				return (PlayerState.Instance == null) ? "0" : MonoSingleton<XPProgressManager>.Instance.GlobalMultiplierAsPercentageString();
			}
			set
			{
			}
		}

		public string GlobalMultiplierAsMultiplier
		{
			get
			{
				return string.Format("x{0}", GlobalMultiplier.ToString());
			}
			set
			{
			}
		}

		public int PlayerLevel
		{
			get
			{
				return (PlayerState.Instance != null) ? (PlayerState.Instance.GetXPLevel + 1) : 0;
			}
			set
			{
			}
		}

		public string PlayerLevelAsString
		{
			get
			{
				return (PlayerState.Instance == null) ? "Level 99 Multiplier" : string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_LEVEL_MULTIPLIER), PlayerLevel);
			}
			set
			{
			}
		}

		public long PreviousBestScore
		{
			get
			{
				return (!(MonoSingleton<Scoring>.Instance != null)) ? 0 : MonoSingleton<Scoring>.Instance.PreviousBestScore;
			}
			set
			{
			}
		}

		public int RingsValue
		{
			get
			{
				return (PlayerState.Instance != null) ? PlayerState.Instance.Rings : 0;
			}
			set
			{
			}
		}

		public int RingsBankedValue
		{
			get
			{
				int num = (int)((MonoSingleton<PlayerStats>.Instance != null) ? MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBanked_Run) : 0);
				return num * m_ringDisplayTotalMultiplier;
			}
			set
			{
			}
		}

		public int PreviousRingsValue
		{
			get
			{
				if (MonoSingleton<PlayerStats>.Instance != null && PlayerState.Instance != null)
				{
					return PlayerState.Instance.Rings - (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBanked_Run);
				}
				return 0;
			}
			private set
			{
			}
		}

		public int RSRThisRun
		{
			get
			{
				return (int)((MonoSingleton<PlayerStats>.Instance != null) ? MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_Run) : 0);
			}
			private set
			{
			}
		}

		public bool IsMultiplierSpriteUsed
		{
			get
			{
				return m_multiplierSprite != null;
			}
			private set
			{
			}
		}

		public UnityEngine.Sprite SpriteMultiplierImage
		{
			get
			{
				return (m_multiplierSprite == null) ? null : m_multiplierSprite.DisplayImage;
			}
			private set
			{
			}
		}

		public Color SpriteMultiplierColor
		{
			get
			{
				return (m_multiplierSprite == null) ? Color.black : m_multiplierSprite.Parent.PrimaryColour;
			}
			private set
			{
			}
		}

		public float SpriteMultiplierValue
		{
			get
			{
				return (m_multiplierSprite == null) ? 0f : ((GlobalMultiplierBehaviour)m_multiplierSprite.Behaviour).GetExtraMultiplier(m_multiplierSprite);
			}
			private set
			{
			}
		}

		public string SpriteMultiplierValueAsPercentageString
		{
			get
			{
				return string.Format("+{0}%", SpriteMultiplierValue * 100f);
			}
			private set
			{
			}
		}

		public bool IsRingsSpriteUsed
		{
			get
			{
				return m_ringsSprite != null;
			}
			private set
			{
			}
		}

		public UnityEngine.Sprite SpriteRingsImage
		{
			get
			{
				return (m_ringsSprite == null) ? null : m_ringsSprite.DisplayImage;
			}
			private set
			{
			}
		}

		public Color SpriteRingsColor
		{
			get
			{
				return (m_ringsSprite == null) ? Color.black : m_ringsSprite.Parent.PrimaryColour;
			}
			private set
			{
			}
		}

		public float SpriteRingsValue
		{
			get
			{
				return (m_ringsSprite == null) ? 0f : ((RingMultiplierBehaviour)m_ringsSprite.Behaviour).GetMultiplier(m_ringsSprite);
			}
			private set
			{
			}
		}

		public string SpriteRingsValueAsPercentageString
		{
			get
			{
				return string.Format("+{0}%", SpriteRingsValue * 100f);
			}
			private set
			{
			}
		}

		[DefaultPropertyValue("Event Name")]
		public string EventTitle
		{
			get
			{
				return (!m_wasEvent) ? string.Empty : m_theEvent.Title;
			}
			private set
			{
			}
		}

		[DefaultPropertyValue("Event Score Info")]
		public string EventInfo
		{
			get
			{
				return (!m_wasEvent) ? string.Empty : m_theEvent.Info;
			}
			private set
			{
			}
		}

		[DefaultPropertyValue("Event Score Goal")]
		public string EventGoal
		{
			get
			{
				return (!m_wasEvent) ? string.Empty : m_theEvent.Goal;
			}
			private set
			{
			}
		}

		public bool MultiplierNeeded
		{
			get
			{
				if (!m_wasEvent)
				{
					return true;
				}
				return m_theEvent.Def.Criteria.Type == MissionCriteria.CriteriaType.CriteriaScore;
			}
			private set
			{
			}
		}

		[DefaultPropertyValue(true)]
		public bool IsFreeRun
		{
			get
			{
				return !m_wasEvent;
			}
			private set
			{
			}
		}

		public long BestScoreDisplay
		{
			get
			{
				return Math.Max(PreviousBestScore, ScoreCounterValue);
			}
			private set
			{
			}
		}

		public long ScoreCounterValue { get; set; }

		[DefaultPropertyValue(true)]
		public bool CanWatchAdvertToDoubleRings
		{
			get
			{
				return !m_watchedAdvertToDoubleRings && MonoSingleton<Vendor>.Instance.CanPurchaseWithIncentivisedAd();
			}
			private set
			{
			}
		}

		[DefaultPropertyValue(true)]
		public bool DidCollectRings
		{
			get
			{
				return MonoSingleton<PlayerStats>.Instance != null && (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBanked_Run) > 0;
			}
			private set
			{
			}
		}

		public override void Show(object parameters)
		{
			GetSpritesInfo();
			base.Show(parameters);
			m_theEvent = MonoSingleton<EventsController>.Instance.EventRunEnded;
			m_wasEvent = m_theEvent != null;
			if (m_wasEvent)
			{
				for (int i = 0; i < m_eventMovingObjects.Count; i++)
				{
					Vector3 localPosition = m_eventMovingObjects[i].transform.localPosition + new Vector3(0f, m_eventVerticalMovingAmount, 0f);
					m_eventMovingObjects[i].transform.localPosition = localPosition;
				}
				m_onEventScores.Invoke();
			}
			else
			{
				m_onFreeRunScores.Invoke();
			}
			MonoSingleton<LeaderboardController>.Instance.RequestFetchFriendsLeaderboard(0f);
		}

		public override void Hide()
		{
			base.Hide();
			if (MenuSystem.Instance.NextPageID != -2085005320)
			{
				m_refreshScores = true;
			}
		}

		public void ResetCounters()
		{
			if (m_refreshScores)
			{
				m_onResetCounters.Invoke();
			}
		}

		public void StartCounters()
		{
			if (!m_refreshScores)
			{
				SkipCounters();
			}
			m_onStartCounters.Invoke();
			m_refreshScores = false;
		}

		public void SkipCounters()
		{
			IntCounter[] componentsInChildren = GetComponentsInChildren<IntCounter>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SkipCounter();
			}
		}

		public void GotoNextScreen()
		{
			Ads.ShowCrossPromotion();
			if (m_wasEvent)
			{
				MonoSingleton<CharacterLoader>.Instance.SetRegularCharacterLineUp();
			}
			if (m_wasEvent && !MonoSingleton<GameFlow>.Instance.HasQuitFromRun && ServerDispatch.IsServerOnline())
			{
				MenuSystem.Instance.MoveToPage(MenuPageIdentifier.Events_Info, true);
			}
			else
			{
				bool flag = false;
				if (MonoSingleton<MissionManager>.Instance.IsActive())
				{
					flag = MonoSingleton<MissionManager>.Instance.PrepareForResults();
				}
				if (flag)
				{
					MenuSystem.Instance.MoveToPage(MenuPageIdentifier.mission_prize, true);
				}
				else
				{
					MenuSystem.Instance.MoveToPage(MenuPageIdentifier.landing, true);
				}
			}
			m_onNextClicked.Invoke();
		}

		public void ShowFriendsLeaderboard()
		{
			MenuSystem.Instance.MoveToPage(MenuPageIdentifier.leaderboards);
		}

		private void GetSpritesInfo()
		{
			m_multiplierSprite = null;
			m_ringsSprite = null;
			SpriteInstance instance;
			GlobalMultiplierBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<GlobalMultiplierBehaviour>(out instance);
			if (equippedBehaviour != null)
			{
				m_multiplierSprite = instance;
			}
			RingMultiplierBehaviour equippedBehaviour2 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<RingMultiplierBehaviour>(out instance);
			if (equippedBehaviour2 != null)
			{
				m_ringsSprite = instance;
			}
		}

		public void WatchAdvertToDoubleRings()
		{
			if (m_watchedAdvertToDoubleRings)
			{
				return;
			}
			m_watchedAdvertToDoubleRings = true;
			if (MonoSingleton<Vendor>.Instance.CanPurchaseWithIncentivisedAd())
			{
				DialogSystem.Instance.CloseAllPages();
				Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext("DoubleRings");
				purchaseContext.Quantity = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBanked_Run);
				purchaseContext.PayWithIncentivisedAd = true;
				MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, delegate
				{
					m_ringDisplayTotalMultiplier *= 2;
					m_onDoubleRings.Invoke();
					return true;
				});
			}
		}
	}
}
