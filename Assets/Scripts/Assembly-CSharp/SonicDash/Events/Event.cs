using System;
using CTNetTypes;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Gameplay;
using SonicDash.Player;
using SonicDash.Track;
using SonicDash.UI;
using SonicDash.UI.Content;
using UnityEngine;

namespace SonicDash.Events
{
	public class Event
	{
		private int m_rewardProgress;

		private static string SaveProperty_EventProgress = "Event_Progress";

		private static string SaveProperty_EventRankAtStart = "Event_RankAtStart";

		private EventDefinition m_definition;

		private long m_progress;

		private long m_storedProgress;

		private long m_storedScore;

		private float m_globalProgress;

		private float m_globalVelocity;

		private int m_currentLeaderboardPosition;

		private int m_rankAtStart = -1;

		private bool m_finished;

		private bool m_enrolled;

		private bool m_running;

		private bool m_promotionConfirmed;

		private string m_latestReward;

		private EventLeaderboard m_leaderboard;

		private EventSegments m_segments;

		private CharacterDefines.Type m_currentCharacterType;

		private Sprite m_bannerImage;

		private Sprite m_rankImage;

		private readonly string MenuPageIdentifier_event_Name = MenuPageIdentifier.events.ToString();

		public EventDefinition.Classification EventClassification
		{
			get
			{
				return m_definition.EventClassification;
			}
		}

		public EventDefinition Def
		{
			get
			{
				return m_definition;
			}
		}

		public string Title
		{
			get
			{
				return m_definition.Title;
			}
		}

		public string Info
		{
			get
			{
				if (HLLanguage.Strings != null)
				{
					string text = null;
					if (string.IsNullOrEmpty(m_definition.Info))
					{
						if (m_definition.Criteria != null)
						{
							text = HLLanguage.Strings.GetString(m_definition.Criteria.InfoStringId);
						}
					}
					else
					{
						try
						{
							LanguageStringIdentifier stringID = (LanguageStringIdentifier)Enum.Parse(typeof(LanguageStringIdentifier), m_definition.Info);
							text = HLLanguage.Strings.GetString(stringID);
						}
						catch
						{
							text = m_definition.Info;
						}
					}
					if (text != null)
					{
						return string.Format(text, m_definition.Target);
					}
				}
				return m_definition.Info;
			}
		}

		public string Goal
		{
			get
			{
				return m_definition.Goal;
			}
		}

		public Sprite Image
		{
			get
			{
				if (m_bannerImage != null)
				{
					return m_bannerImage;
				}
				if (m_definition.Criteria != null)
				{
					return m_definition.Criteria.Image;
				}
				return null;
			}
		}

		public Sprite RankIcon
		{
			get
			{
				return m_rankImage;
			}
		}

		public long Target
		{
			get
			{
				return m_definition.Target;
			}
		}

		public int Cost
		{
			get
			{
				return m_definition.Cost;
			}
		}

		public int EventId
		{
			get
			{
				return m_definition.EventId;
			}
		}

		public int RankAtStart
		{
			get
			{
				return m_rankAtStart;
			}
		}

		public string BannerImageName
		{
			get
			{
				return m_definition.BannerImage;
			}
		}

		public string LatestReward
		{
			get
			{
				return m_latestReward;
			}
		}

		public bool PromotionConfirmed
		{
			get
			{
				return m_promotionConfirmed;
			}
		}

		public TimeSpan Duration
		{
			get
			{
				return m_definition.Duration;
			}
		}

		public bool Enrolled
		{
			get
			{
				return m_enrolled;
			}
			private set
			{
				m_enrolled = value;
			}
		}

		public bool IsOpen
		{
			get
			{
				return m_definition.IsOpen;
			}
		}

		public bool ShowInterstitial
		{
			get
			{
				return m_definition.ShowInterstitial;
			}
		}

		public TimeSpan TimeRemaining
		{
			get
			{
				return m_definition.Expiry - HLTime.GetCurrentTime().CurrentTime;
			}
		}

		public TimeSpan TimeUntilStart
		{
			get
			{
				return m_definition.TimeUntilStart;
			}
		}

		public int Progress
		{
			get
			{
				return (int)ProgressEstimate;
			}
		}

		private long ProgressEstimate
		{
			get
			{
				long num = 0L;
				if (m_definition.Criteria != null && m_running)
				{
					num = m_definition.Criteria.GetProgress() - m_storedProgress + m_storedScore;
				}
				if (m_definition.EventClassification == EventDefinition.Classification.Global)
				{
					return (!Def.UpdateScoreNotAdd) ? ((long)m_globalProgress + num) : Math.Max(num, (long)m_globalProgress);
				}
				return (!Def.UpdateScoreNotAdd) ? (m_progress + num) : Math.Max(num, m_progress);
			}
		}

		public Event(EventDefinition definition)
		{
			m_definition = definition;
			HLEventDispatch.RegisterInterest("EndRunning", this);
			HLEventDispatch.RegisterInterest("StartRunning", this);
		}

		public void Update()
		{
			if (HasFinished())
			{
				return;
			}
			if (m_definition.EventClassification == EventDefinition.Classification.Global)
			{
				if (Def.UpdateScoreNotAdd)
				{
					m_globalProgress = Math.Max(m_globalProgress, m_globalVelocity / 3600f * Time.deltaTime);
				}
				else
				{
					m_globalProgress += m_globalVelocity / 3600f * Time.deltaTime;
				}
			}
			if (m_enrolled)
			{
				int numProgressRewardsCompleted = GetNumProgressRewardsCompleted();
				if (numProgressRewardsCompleted > m_rewardProgress)
				{
					int numGoalsReached = numProgressRewardsCompleted - m_rewardProgress;
					MonoSingleton<ServerDispatchEvents>.Instance.AddGoalsReached(numGoalsReached);
					m_rewardProgress = numProgressRewardsCompleted;
					string empty = string.Empty;
					string parameter = string.Empty;
					empty = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.EVENT_STAGE_COMPLETE_HUD), m_rewardProgress);
					string text = null;
					if (string.IsNullOrEmpty(m_definition.Info))
					{
						if (m_definition.Criteria != null)
						{
							text = HLLanguage.Strings.GetString(m_definition.Criteria.InfoStringId);
						}
					}
					else
					{
						try
						{
							LanguageStringIdentifier stringID = (LanguageStringIdentifier)Enum.Parse(typeof(LanguageStringIdentifier), m_definition.Info);
							text = HLLanguage.Strings.GetString(stringID);
						}
						catch
						{
							text = m_definition.Info;
						}
					}
					if (text != null)
					{
						parameter = string.Format(text, m_definition.ProgressRewards[m_rewardProgress - 1].Threshold);
					}
					bool flag = false;
					switch (m_definition.EventClassification)
					{
					default:
						flag = true;
						break;
					case EventDefinition.Classification.Progress:
					case EventDefinition.Classification.Daily:
					case EventDefinition.Classification.Global:
						break;
					}
					if (!flag)
					{
						HLEventDispatch.GenerateEvent("ShowEventCompleted", empty, parameter);
					}
				}
			}
			if (HasExpired())
			{
				ConcludeEvent(true);
			}
			else if (MenuSystem.Instance.CurrentPage != null && MenuSystem.Instance.CurrentPage.Identifier.Equals(MenuPageIdentifier_event_Name) && DialogSystem.Instance.Empty)
			{
				TimeSpan timeRemaining = TimeRemaining;
				if (timeRemaining.TotalSeconds < (double)MonoSingleton<EventsController>.Instance.EventHurryUpWarningTime && timeRemaining.TotalSeconds > (double)(MonoSingleton<EventsController>.Instance.EventHurryUpWarningTime - 0.25f))
				{
					EventPopUp.ShowNext(EventPopUp.PopUpType.HurryUp);
					OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.event_pop_up);
				}
			}
		}

		public void Enrol()
		{
			m_enrolled = true;
			if (m_definition.EventClassification == EventDefinition.Classification.Ranking)
			{
				m_progress = 0L;
			}
			StoreLeaderboardPosition();
			if (m_rankAtStart == -1)
			{
				m_rankAtStart = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank;
			}
			m_currentCharacterType = MonoSingleton<Team>.Instance.CurrentCharacterType;
			if (m_definition.RequiredCharacter != CharacterDefines.Type.None)
			{
				HLEventDispatch.RegisterInterest("TeamSwapCharacterSelected", this);
			}
			if (m_definition.Criteria != null)
			{
				m_storedProgress = m_definition.Criteria.GetStartingProgress();
			}
			m_storedScore = 0L;
		}

		public bool IsEligible()
		{
			if (m_definition.RequiredCharacter != CharacterDefines.Type.None && PlayerState.Instance.CharacterSlots[1] != (int)m_definition.RequiredCharacter)
			{
				return false;
			}
			if (PlayerState.Instance.GetXPLevel + 1 < m_definition.RequiredXP)
			{
				return false;
			}
			return true;
		}

		private void ConcludeEvent(bool expired)
		{
			if (!m_finished && !TracksManager.Instance.IsRunning)
			{
				m_finished = true;
				HLEventDispatch.UnregisterInterest("EndRunning", this);
				HLEventDispatch.UnregisterInterest("StartRunning", this);
				if (expired && DialogSystem.Instance.Empty && MenuSystem.Instance.CurrentPage != null && MenuSystem.Instance.CurrentPage.Identifier.Equals(MenuPageIdentifier.Events_Info.ToString()) && EventInfo.Event == this)
				{
					EventPopUp.ShowNext(EventPopUp.PopUpType.TimesUp);
					OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.event_pop_up);
				}
				float delay = 256f + UnityEngine.Random.Range(0f, 128f);
				MonoSingleton<EventsController>.Instance.DelayedRefreshEventData(EventId, delay, true);
			}
			if (MonoSingleton<EventsController>.Instance.HasEnteredEvent(EventId))
			{
				MonoSingleton<EventsController>.Instance.AskToEnableEventFinishNotification = true;
			}
		}

		public void StoreLeaderboardPosition()
		{
			if (m_leaderboard != null)
			{
				m_currentLeaderboardPosition = m_leaderboard.GetRanking(ServerDispatch.SafeLocalPlayerID);
			}
		}

		private void Event_StartRunning()
		{
			if (m_enrolled)
			{
				MonoSingleton<EventsController>.Instance.LastActiveEvent = this;
				m_running = true;
				m_rewardProgress = GetNumProgressRewardsCompleted();
			}
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			bool flag = !reason.Equals("Cancelled");
			if (!m_enrolled)
			{
				return;
			}
			m_running = false;
			MonoSingleton<EventsController>.Instance.EventRunEnded = this;
			if (flag)
			{
				switch (m_definition.EventClassification)
				{
				case EventDefinition.Classification.Daily:
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.DailyEventPlayed, 1L);
					break;
				case EventDefinition.Classification.Progress:
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.ProgressEventPlayed, 1L);
					break;
				case EventDefinition.Classification.Global:
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.GlobalEventPlayed, 1L);
					break;
				case EventDefinition.Classification.Ranking:
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RankingEventPlayed, 1L);
					break;
				}
				if (PlayerState.Instance.FirstEventPlayTime == DateTime.MinValue)
				{
					writer.PlayerState.SetFirstEventPlayTime(DateTime.Now);
				}
				long num = 0L;
				if (m_definition.Criteria != null)
				{
					num = m_definition.Criteria.GetProgress() - m_storedProgress + m_storedScore;
				}
				EventScoreReport eventScoreReport = new EventScoreReport();
				eventScoreReport.EventId = EventId;
				if (Def.UpdateScoreNotAdd)
				{
					eventScoreReport.Score = Math.Max(0L, num - m_progress);
				}
				else
				{
					eventScoreReport.Score = num;
				}
				eventScoreReport.Snapshot = MonoSingleton<Scoring>.Instance.GetStartingTeamSnapshot().toServerSnapshot();
				writer.AttachEventScoreData(eventScoreReport);
				writer.PlayerState.AddEnteredEvent(EventId);
				SetupNotifications();
				if (Def.UpdateScoreNotAdd)
				{
					m_progress = Math.Max(m_progress, num);
				}
				else
				{
					m_progress += num;
				}
				if (m_definition.EventClassification == EventDefinition.Classification.Global)
				{
					if (Def.UpdateScoreNotAdd)
					{
						m_globalProgress = Math.Max(m_globalProgress, num);
					}
					else
					{
						m_globalProgress += num;
					}
				}
				if (m_leaderboard == null && (EventClassification == EventDefinition.Classification.Ranking || EventClassification == EventDefinition.Classification.Progress))
				{
					m_leaderboard = new EventLeaderboard();
				}
				if (m_leaderboard != null)
				{
					m_leaderboard.UpdateScore(ServerDispatch.SafeLocalPlayerID, m_progress, "-");
				}
				else if (EventClassification != EventDefinition.Classification.Global && EventClassification != EventDefinition.Classification.Ranking && m_progress >= m_definition.Target)
				{
					ConcludeEvent(false);
				}
				HLEventDispatch.GenerateEvent("OnEventCompleted");
			}
			else
			{
				m_storedScore = 0L;
			}
			m_enrolled = false;
		}

		public void CloseEvent()
		{
			m_definition.CloseEvent();
			ConcludeEvent(true);
		}

		public bool HasExpired()
		{
			if (m_definition.IsClosed)
			{
				return true;
			}
			return HLTime.GetCurrentTime().CurrentTime.CompareTo(m_definition.Expiry) > 0;
		}

		public bool HasFinished()
		{
			return m_finished || m_definition.IsClosed;
		}

		public bool HasStarted()
		{
			return m_definition.IsOpen && m_definition.TimeUntilStart.TotalMilliseconds <= 0.0;
		}

		public string TimeRemainingSimple()
		{
			if (m_definition.IsClosed)
			{
				return HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TIME_EXPIRED);
			}
			TimeSpan timeRemaining = TimeRemaining;
			if (timeRemaining.Days > 1)
			{
				string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAYS_LEFT_SIMPLE);
				return string.Format(format, timeRemaining.Days, timeRemaining.Hours, timeRemaining.Minutes, timeRemaining.Seconds);
			}
			if (timeRemaining.Days == 1)
			{
				string format2 = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_1DAY_LEFT_SIMPLE);
				return string.Format(format2, timeRemaining.Hours, timeRemaining.Minutes, timeRemaining.Seconds);
			}
			if (timeRemaining.TotalSeconds > 0.0)
			{
				string format3 = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TIME_LEFT_SIMPLE);
				return string.Format(format3, timeRemaining.Hours, timeRemaining.Minutes, timeRemaining.Seconds);
			}
			return string.Empty;
		}

		public string TimeStatus()
		{
			if (m_definition.IsClosed)
			{
				return HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TIME_EXPIRED);
			}
			TimeSpan timeUntilStart = m_definition.TimeUntilStart;
			if (timeUntilStart.TotalMilliseconds > 0.0)
			{
				return TimeDisplayUtility.FormatTimeStartsIn(timeUntilStart);
			}
			TimeSpan timeRemaining = TimeRemaining;
			if (timeRemaining.TotalMilliseconds > 0.0)
			{
				return TimeDisplayUtility.FormatTimeRemaining(timeRemaining);
			}
			string empty = string.Empty;
			if (EventClassification != EventDefinition.Classification.Daily && MonoSingleton<EventsController>.Instance.HasEnteredEvent(EventId))
			{
				return HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TIME_WAITING);
			}
			return HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TIME_EXPIRED);
		}

		public float PercentageComplete()
		{
			return Math.Min(100f, (float)ProgressEstimate / (float)m_definition.Target * 100f);
		}

		public int GetLocalPlayerScore()
		{
			if (m_leaderboard != null)
			{
				int ranking = m_leaderboard.GetRanking(ServerDispatch.SafeLocalPlayerID);
				if (ranking > 0 && ranking <= m_leaderboard.GetNumEntries())
				{
					return (int)m_leaderboard.GetUserScore(ranking - 1);
				}
			}
			return 0;
		}

		public void LocalPlayerRanking(out int position, out int total)
		{
			position = 0;
			total = 0;
			if (EventClassification == EventDefinition.Classification.Global)
			{
				if (m_segments != null)
				{
					total = m_segments.GetNumEntries();
					position = 1 + m_segments.CalcSegment(ProgressEstimate);
				}
			}
			else if (m_leaderboard != null)
			{
				total = m_leaderboard.GetNumEntries();
				position = m_leaderboard.GetRanking(ServerDispatch.SafeLocalPlayerID);
			}
		}

		public int GetNumEntriesInLeaderboard()
		{
			int result = 0;
			if (EventClassification == EventDefinition.Classification.Global)
			{
				if (m_segments != null)
				{
					result = m_segments.GetNumEntries();
				}
			}
			else if (m_leaderboard != null)
			{
				result = m_leaderboard.GetNumEntries();
			}
			return result;
		}

		public int RankingChange()
		{
			if (m_leaderboard != null)
			{
				int ranking = m_leaderboard.GetRanking(ServerDispatch.SafeLocalPlayerID);
				if (m_currentLeaderboardPosition == 0 && ranking > 0)
				{
					return 1;
				}
				return m_currentLeaderboardPosition - ranking;
			}
			return 0;
		}

		public int GetPromotionRank()
		{
			if (m_leaderboard != null)
			{
				return m_leaderboard.GetPromotionRank();
			}
			return 0;
		}

		public string GetUserName(int leaderboardIndex)
		{
			if (m_leaderboard != null)
			{
				return m_leaderboard.GetUserName(leaderboardIndex);
			}
			return null;
		}

		public Texture2D GetUserImage(int leaderboardIndex)
		{
			if (m_leaderboard != null)
			{
				return m_leaderboard.GetUserImage(leaderboardIndex);
			}
			return null;
		}

		public long GetUserScore(int leaderboardIndex)
		{
			if (m_leaderboard != null)
			{
				return m_leaderboard.GetUserScore(leaderboardIndex);
			}
			return -1L;
		}

		public int EstimateRank(long score)
		{
			if (m_leaderboard != null)
			{
				int i;
				for (i = 0; i < m_leaderboard.GetNumEntries() && m_leaderboard.GetUserScore(i) > score; i++)
				{
				}
				return i + 1;
			}
			return 1;
		}

		public bool IsPlayerSegment(int segmentIndex)
		{
			if (m_segments != null)
			{
				int num = m_segments.CalcSegment(ProgressEstimate);
				return num == segmentIndex;
			}
			return false;
		}

		public float GetSegmentPercentage(int segmentIndex)
		{
			if (m_segments != null)
			{
				return m_segments.GetPercentage(segmentIndex);
			}
			return 0f;
		}

		public float CalcPlayerGlobalPercentage()
		{
			if (m_segments != null)
			{
				float num = 0f;
				float num2 = 0f;
				float num3 = 0f;
				float num4 = 0f;
				int num5 = m_segments.CalcSegment(ProgressEstimate);
				if (num5 == 0)
				{
					float num6 = m_segments.GetMinScore(1);
					float percentage = m_segments.GetPercentage(1);
					num2 = m_segments.GetMinScore(num5);
					num4 = m_segments.GetPercentage(num5);
					float num7 = (num2 - num6) / (percentage - num4);
					num = num2 + num7 * num4;
					num3 = 1f;
				}
				else if (num5 == m_segments.GetNumEntries())
				{
					num = m_segments.GetMinScore(num5 - 1);
					num2 = 0f;
					num3 = m_segments.GetPercentage(num5 - 1);
					num4 = 100f;
				}
				else
				{
					num = m_segments.GetMinScore(num5 - 1);
					num2 = m_segments.GetMinScore(num5);
					num3 = m_segments.GetPercentage(num5 - 1);
					num4 = m_segments.GetPercentage(num5);
				}
				if (num != num2)
				{
					float num8 = ((float)ProgressEstimate - num2) / (num - num2);
					float val = num8 * (num3 - num4) + num4;
					return Math.Max(1f, val);
				}
				return num4;
			}
			return 100f;
		}

		public long GetPlayerId(int leaderboardIndex)
		{
			if (m_leaderboard != null)
			{
				return m_leaderboard.GetPlayerId(leaderboardIndex);
			}
			return -1L;
		}

		public bool IsUserVip(int leaderboardIndex)
		{
			return false;
		}

		public int CalcRewardIndexFromRank(int rank)
		{
			if (m_definition.RankingRewards != null)
			{
				int i;
				for (i = 0; i < m_definition.RankingRewards.Length && rank >= m_definition.RankingRewards[i].Threshold; i++)
				{
				}
				return i;
			}
			return -1;
		}

		public int CalcNumRanksForRewardIndex(int rewardIndex)
		{
			if (m_definition.EventClassification == EventDefinition.Classification.Global)
			{
				return 1;
			}
			if (m_definition.RankingRewards != null && rewardIndex >= 0 && rewardIndex < m_definition.RankingRewards.Length)
			{
				EventReward eventReward = m_definition.RankingRewards[rewardIndex];
				if (rewardIndex == 0)
				{
					return eventReward.Threshold;
				}
				EventReward eventReward2 = m_definition.RankingRewards[rewardIndex - 1];
				return eventReward.Threshold - eventReward2.Threshold;
			}
			return 0;
		}

		public int GetNumProgressRewards()
		{
			if (m_definition.ProgressRewards != null)
			{
				return m_definition.ProgressRewards.Length;
			}
			return 0;
		}

		public int GetNumProgressRewardsCompleted()
		{
			if (m_definition.ProgressRewards != null)
			{
				long progressEstimate = ProgressEstimate;
				int num = m_definition.ProgressRewards.Length;
				if (progressEstimate == 0)
				{
					return 0;
				}
				if (progressEstimate >= m_definition.ProgressRewards[num - 1].Threshold)
				{
					return num;
				}
				for (int i = 0; i < m_definition.ProgressRewards.Length; i++)
				{
					if (progressEstimate < m_definition.ProgressRewards[i].Threshold)
					{
						return i;
					}
				}
			}
			return 0;
		}

		public bool AllProgressRewardsCompleted()
		{
			if (m_definition.ProgressRewards != null)
			{
				long progressEstimate = ProgressEstimate;
				int num = m_definition.ProgressRewards.Length;
				return progressEstimate >= m_definition.ProgressRewards[num - 1].Threshold;
			}
			return false;
		}

		public int GetNumRankingRewards()
		{
			if (m_definition.RankingRewards != null)
			{
				return m_definition.RankingRewards.Length;
			}
			return 0;
		}

		public void TopPrize(out string theType, out int quantity)
		{
			theType = "GoldRing";
			quantity = 0;
			EventReward eventReward = null;
			if (m_definition.ProgressRewards != null)
			{
				int index = m_definition.ProgressRewards.Length - 1;
				eventReward = GetProgressReward(index);
			}
			else if (m_definition.RankingRewards != null)
			{
				eventReward = GetRankingReward(0);
			}
			if (eventReward != null)
			{
				eventReward.GetTopPrize(out theType, out quantity);
			}
		}

		public EventReward GetProgressReward(int index)
		{
			if (m_definition.ProgressRewards != null && index >= 0 && index < m_definition.ProgressRewards.Length)
			{
				return m_definition.ProgressRewards[index];
			}
			return null;
		}

		public EventReward GetRankingReward(int index)
		{
			if (m_definition.RankingRewards != null && index >= 0 && index < m_definition.RankingRewards.Length)
			{
				return m_definition.RankingRewards[index];
			}
			return null;
		}

		public bool IsRankingPlaceRewarded(int rank)
		{
			if (m_definition.RankingRewards != null)
			{
				return m_definition.RankingRewards[m_definition.RankingRewards.Length - 1].Threshold >= rank;
			}
			return false;
		}

		public bool IsProgressRewardAwarded(int index)
		{
			if (m_definition.ProgressRewards != null && index >= 0 && index < m_definition.ProgressRewards.Length)
			{
				return ProgressEstimate >= m_definition.ProgressRewards[index].Threshold;
			}
			return false;
		}

		public bool IsRankingRewardAwarded(int index)
		{
			if (m_definition.RankingRewards != null && index >= 0 && index < m_definition.RankingRewards.Length)
			{
				return ProgressEstimate >= m_definition.RankingRewards[index].Threshold;
			}
			return false;
		}

		public void SetProgress(int newProgress)
		{
			m_progress = newProgress;
		}

		public void SetGlobalProgress(long newProgress, long globalVelocity)
		{
			m_globalProgress = newProgress;
			m_globalVelocity = globalVelocity;
		}

		public void SetSegments(EventSegmentEntry[] segments)
		{
			if (segments != null && segments.Length > 0)
			{
				m_segments = new EventSegments();
				m_segments.CreateFromServerData(segments);
			}
			else
			{
				m_segments = null;
			}
		}

		public void SetBannerImage(Sprite newSprite)
		{
			m_bannerImage = newSprite;
		}

		public void SetRankImage(Sprite newSprite)
		{
			m_rankImage = newSprite;
		}

		public void SetLatestReward(string productId)
		{
			m_latestReward = productId;
		}

		public void SetPromotionConfirmed()
		{
			m_promotionConfirmed = true;
		}

		public void UpdateDefinition(EventDefinition eventDef)
		{
			m_definition = eventDef;
		}

		public EventLeaderboard GetLeaderboard()
		{
			return m_leaderboard;
		}

		public void SetLeaderboard(EventLeaderboardEntry[] entries, int rankUpThreshold, bool eventClosed)
		{
			long num = 0L;
			if (m_leaderboard != null && !eventClosed)
			{
				int ranking = m_leaderboard.GetRanking(ServerDispatch.SafeLocalPlayerID);
				if (ranking > 0)
				{
					num = m_leaderboard.GetUserScore(ranking - 1);
				}
			}
			int num2 = ((entries != null) ? entries.Length : 0);
			if (num2 > 0)
			{
				m_leaderboard = new EventLeaderboard();
				m_leaderboard.CreateFromServerData(entries, rankUpThreshold);
				if (eventClosed)
				{
					return;
				}
				int ranking2 = m_leaderboard.GetRanking(ServerDispatch.SafeLocalPlayerID);
				if (ranking2 > 0)
				{
					long userScore = m_leaderboard.GetUserScore(ranking2 - 1);
					if (num > userScore)
					{
						m_leaderboard.UpdateScore(ServerDispatch.SafeLocalPlayerID, num);
					}
				}
				else
				{
					m_leaderboard.UpdateScore(ServerDispatch.SafeLocalPlayerID, num);
				}
			}
			else
			{
				m_leaderboard = null;
			}
		}

		public void SetupNotifications()
		{
			if (PlayerState.Instance != null)
			{
				bool enteredEvent = MonoSingleton<EventsController>.Instance.HasEnteredEvent(EventId);
				m_definition.SetupNotifications(HasStarted(), enteredEvent);
			}
		}

		public void OnPropertyStoreSave(HLPropertyList propertyList, string eventName)
		{
			m_definition.OnPropertyStoreSave(propertyList, eventName);
			propertyList.AddProperty(eventName + SaveProperty_EventProgress, m_progress);
			propertyList.AddProperty(eventName + SaveProperty_EventRankAtStart, m_rankAtStart);
			EventLeaderboard.OnPropertyStoreSave(m_leaderboard, propertyList, eventName);
			EventSegments.OnPropertyStoreSave(m_segments, propertyList, eventName);
		}

		public static Event OnPropertyStoreLoad(HLPropertyList propertyList, string eventName)
		{
			EventDefinition eventDefinition = new EventDefinition();
			eventDefinition.OnPropertyStoreLoad(propertyList, eventName);
			Event obj = new Event(eventDefinition);
			if (propertyList.PropertyValid(eventName + SaveProperty_EventProgress))
			{
				obj.m_progress = propertyList.AsInt(eventName + SaveProperty_EventProgress);
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventRankAtStart))
			{
				obj.m_rankAtStart = propertyList.AsInt(eventName + SaveProperty_EventRankAtStart);
			}
			obj.m_leaderboard = EventLeaderboard.OnPropertyStoreLoad(propertyList, eventName);
			obj.m_segments = EventSegments.OnPropertyStoreLoad(propertyList, eventName);
			return obj;
		}

		private void Event_TeamSwapCharacterSelected()
		{
			if (m_definition.RequiredCharacter != CharacterDefines.Type.None)
			{
				if (m_currentCharacterType == m_definition.RequiredCharacter && m_definition.Criteria != null)
				{
					m_storedScore += m_definition.Criteria.GetProgress() - m_storedProgress;
				}
				m_currentCharacterType = MonoSingleton<Team>.Instance.CurrentCharacterType;
				if (m_currentCharacterType == m_definition.RequiredCharacter && m_definition.Criteria != null)
				{
					m_storedProgress = m_definition.Criteria.GetProgress();
				}
			}
		}
	}
}
