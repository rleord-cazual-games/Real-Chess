using SonicDash.Events;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class PauseScreenEventInfo : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_label;

		[SerializeField]
		private GameObject m_timeLeft;

		[SerializeField]
		private GameObject m_scrollPanel;

		[SerializeField]
		private GameObject m_progress;

		[SerializeField]
		private GameObject m_ranking;

		[SerializeField]
		private GameObject m_currentProgressPrizeBox;

		[SerializeField]
		private GameObject m_nextProgressPrizeBox;

		[SerializeField]
		private float m_awardGap = 32f;

		[SerializeField]
		private GameObject m_nextRewardPlayerRankingEntry;

		[SerializeField]
		private GameObject m_playerAboveRankingEntry;

		[SerializeField]
		private GameObject m_playerRankingEntry;

		[SerializeField]
		private GameObject m_playerBelowRankingEntry;

		[SerializeField]
		private GameObject m_promotionDivider;

		[SerializeField]
		private Text m_rankingInfoText;

		public GameObject Progress
		{
			get
			{
				return m_progress;
			}
			set
			{
				m_progress = value;
			}
		}

		public GameObject Ranking
		{
			get
			{
				return m_ranking;
			}
			set
			{
				m_ranking = value;
			}
		}

		public GameObject ScrollPanel
		{
			get
			{
				return m_scrollPanel;
			}
			set
			{
				m_scrollPanel = value;
			}
		}

		public float AwardGap
		{
			get
			{
				return m_awardGap;
			}
			set
			{
				m_awardGap = value;
			}
		}

		public GameObject Label
		{
			get
			{
				return m_label;
			}
			set
			{
				m_label = value;
			}
		}

		public GameObject TimeLeft
		{
			get
			{
				return m_timeLeft;
			}
			set
			{
				m_timeLeft = value;
			}
		}

		public void OnEnable()
		{
			SonicDash.Events.Event lastActiveEvent = MonoSingleton<EventsController>.Instance.LastActiveEvent;
			if (lastActiveEvent == null)
			{
				return;
			}
			if (m_label != null)
			{
				EventInfo.SetText(m_label, lastActiveEvent.Title);
			}
			if (m_timeLeft != null)
			{
				EventInfo.SetText(m_timeLeft, lastActiveEvent.TimeStatus());
			}
			if (lastActiveEvent.EventClassification == EventDefinition.Classification.Ranking)
			{
				if (m_ranking != null)
				{
					m_ranking.SetActive(true);
					DoRankingEventContainer(lastActiveEvent, false);
					if (m_rankingInfoText != null)
					{
						m_rankingInfoText.text = lastActiveEvent.Info;
					}
				}
				if (m_progress != null)
				{
					m_progress.SetActive(false);
				}
				return;
			}
			if (m_progress != null)
			{
				m_progress.SetActive(true);
				SetupProgressPrizeBoxes(lastActiveEvent);
				EventProgress component = m_progress.GetComponent<EventProgress>();
				if (component != null)
				{
					component.Refresh();
				}
			}
			if (m_ranking != null)
			{
				m_ranking.SetActive(false);
			}
		}

		private void SetupProgressPrizeBoxes(SonicDash.Events.Event theEvent)
		{
			int i = -1;
			if (m_nextProgressPrizeBox != null)
			{
				EventPrizebox component = m_nextProgressPrizeBox.GetComponent<EventPrizebox>();
				if (component != null)
				{
					for (i = 0; i < theEvent.GetNumProgressRewards(); i++)
					{
						if (!theEvent.IsProgressRewardAwarded(i))
						{
							component.SetPrize(i);
							m_nextProgressPrizeBox.SetActive(true);
							break;
						}
					}
					if (i >= theEvent.GetNumProgressRewards())
					{
						m_nextProgressPrizeBox.SetActive(false);
					}
				}
			}
			i--;
			if (!(m_currentProgressPrizeBox != null))
			{
				return;
			}
			if (i >= 0)
			{
				m_currentProgressPrizeBox.SetActive(true);
				EventPrizebox component2 = m_currentProgressPrizeBox.GetComponent<EventPrizebox>();
				if (component2 != null)
				{
					component2.SetPrize(i);
				}
			}
			else
			{
				m_currentProgressPrizeBox.SetActive(false);
			}
		}

		private void DoRankingEventContainer(SonicDash.Events.Event theEvent, bool refresh)
		{
			int position = 0;
			int total = 0;
			theEvent.LocalPlayerRanking(out position, out total);
			int num = 0;
			if (position > 0)
			{
				long num2 = theEvent.Progress;
				long userScore = theEvent.GetUserScore(position - 1);
				if (num2 > userScore)
				{
					num = theEvent.EstimateRank(theEvent.Progress);
				}
			}
			else
			{
				num = theEvent.EstimateRank(theEvent.Progress);
			}
			int num3 = 2;
			int num4 = position - 2;
			if (position == 1)
			{
				num4 = position - 1;
				num3 = 1;
			}
			else if (position >= total - 1)
			{
				num4 = position - 3;
				num3 = 3;
			}
			else if (position == 0)
			{
				num4 = 0;
				num3 = -1;
			}
			int num5 = num4 + 1;
			int num6 = num5 + 1;
			if (num > 0)
			{
				if (num == 1)
				{
					num3 = 1;
					num4 = -1;
					num5 = 0;
					if (position == num5 + 1)
					{
						num5++;
					}
					num6 = num5 + 1;
					if (position == num6 + 1)
					{
						num5++;
					}
				}
				else if (num >= total)
				{
					num3 = 3;
					num4 = total - 2;
					num5 = total - 1;
					num6 = -1;
				}
				else
				{
					num3 = 2;
					num4 = num - 2;
					num5 = -1;
					num6 = num - 1;
					if (position == num6 + 1)
					{
						num5++;
					}
				}
			}
			if (m_playerAboveRankingEntry != null)
			{
				if (num4 < total && (num4 >= 0 || num3 == 1))
				{
					m_playerAboveRankingEntry.SetActive(true);
					RankingEventEntryPicker component = m_playerAboveRankingEntry.GetComponent<RankingEventEntryPicker>();
					if (component != null)
					{
						if (num > 0)
						{
							switch (num3)
							{
							case 1:
								component.FakeEntry(theEvent, 1, num4);
								break;
							case 3:
								component.FakeEntry(theEvent, num - 2, num4);
								break;
							default:
								component.FakeEntry(theEvent, num - 1, num4);
								break;
							}
						}
						else
						{
							component.setup(theEvent, num4);
						}
					}
				}
				else
				{
					m_playerAboveRankingEntry.SetActive(false);
				}
			}
			if (m_playerRankingEntry != null)
			{
				if (num5 < total && (num5 >= 0 || num3 == 2))
				{
					m_playerRankingEntry.SetActive(true);
					RankingEventEntryPicker component2 = m_playerRankingEntry.GetComponent<RankingEventEntryPicker>();
					if (component2 != null)
					{
						if (num > 0)
						{
							switch (num3)
							{
							case 2:
								component2.FakeEntry(theEvent, num, num5);
								break;
							case 1:
								component2.FakeEntry(theEvent, num + 1, num5);
								break;
							default:
								component2.FakeEntry(theEvent, num - 1, num5);
								break;
							}
						}
						else
						{
							component2.setup(theEvent, num5);
						}
					}
				}
				else
				{
					m_playerRankingEntry.SetActive(false);
				}
			}
			if (m_playerBelowRankingEntry != null)
			{
				if (num6 < total && (num6 >= 0 || num3 == 3))
				{
					m_playerBelowRankingEntry.SetActive(true);
					RankingEventEntryPicker component3 = m_playerBelowRankingEntry.GetComponent<RankingEventEntryPicker>();
					if (component3 != null)
					{
						if (num > 0)
						{
							if (num3 == 3)
							{
								component3.FakeEntry(theEvent, num, num6);
							}
							else
							{
								component3.FakeEntry(theEvent, num + 1, num6);
							}
						}
						else
						{
							component3.setup(theEvent, num6);
						}
					}
				}
				else
				{
					m_playerBelowRankingEntry.SetActive(false);
				}
			}
			int num7 = ((num <= 0) ? position : num);
			if (num7 > 2)
			{
				if (m_nextRewardPlayerRankingEntry != null)
				{
					m_nextRewardPlayerRankingEntry.SetActive(true);
					RankingEventEntryPicker component4 = m_nextRewardPlayerRankingEntry.GetComponent<RankingEventEntryPicker>();
					if (component4 != null)
					{
						int num8 = theEvent.CalcRewardIndexFromRank(num7 - 1);
						if (num8 > 0)
						{
							EventReward rankingReward = theEvent.GetRankingReward(num8 - 1);
							int index = rankingReward.Threshold - 1;
							component4.setup(theEvent, index);
						}
						else
						{
							component4.setup(theEvent, 0);
						}
					}
				}
				if (m_promotionDivider != null)
				{
					m_promotionDivider.SetActive(true);
				}
			}
			else
			{
				if (m_nextRewardPlayerRankingEntry != null)
				{
					m_nextRewardPlayerRankingEntry.SetActive(false);
				}
				if (m_promotionDivider != null)
				{
					m_promotionDivider.SetActive(false);
				}
			}
		}
	}
}
