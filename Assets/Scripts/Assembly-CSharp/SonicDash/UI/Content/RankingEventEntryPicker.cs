using SonicDash.Events;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class RankingEventEntryPicker : MonoBehaviour
	{
		private int m_leaderboardIndex = -1;

		private int m_fakeRank = -1;

		private SonicDash.Events.Event m_rankingEvent;

		private EventLeaderboard m_leaderboard;

		private GameObject m_activeLayout;

		[SerializeField]
		private GameObject m_normalLayout;

		[SerializeField]
		private GameObject m_promotionLayout;

		[SerializeField]
		private GameObject m_normalPlayerLayout;

		[SerializeField]
		private GameObject m_promotionPlayerLayout;

		public int LeaderboardIndex
		{
			get
			{
				return m_leaderboardIndex;
			}
		}

		public void setup(SonicDash.Events.Event rankingEvent, int index)
		{
			m_leaderboardIndex = index;
			m_fakeRank = 0;
			m_rankingEvent = rankingEvent;
			RefreshLayout();
		}

		public void setup(EventLeaderboard leaderboard, int index)
		{
			m_leaderboardIndex = index;
			m_fakeRank = 0;
			m_leaderboard = leaderboard;
			RefreshLayout();
		}

		private void Update()
		{
			if (m_leaderboard != null || m_rankingEvent != null)
			{
				RefreshLayout();
			}
		}

		public void FakeEntry(SonicDash.Events.Event rankingEvent, int rank, int realRank)
		{
			m_rankingEvent = rankingEvent;
			m_leaderboardIndex = realRank;
			m_fakeRank = rank;
			RefreshLayout();
		}

		public void NewEntry(SonicDash.Events.Event rankingEvent, int index)
		{
			setup(rankingEvent, index);
			base.transform.localScale = new Vector3(1f, 0f, 1f);
			m_activeLayout.SetActive(false);
		}

		public void ShowPlayerInfo()
		{
			if (m_rankingEvent != null)
			{
				FriendInfoDialog.SetLeaderboardIndex(m_rankingEvent.GetLeaderboard(), m_leaderboardIndex);
			}
			else
			{
				FriendInfoDialog.SetLeaderboardIndex(m_leaderboard, m_leaderboardIndex);
			}
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.friend_info);
		}

		private void RefreshLayout()
		{
			bool flag = false;
			int leaderboardIndex = m_leaderboardIndex;
			flag = ((m_leaderboard != null) ? (m_leaderboard.GetPlayerId(leaderboardIndex) == ServerDispatch.SafeLocalPlayerID) : ((m_rankingEvent != null && m_rankingEvent.EventClassification == EventDefinition.Classification.Global) ? m_rankingEvent.IsPlayerSegment(leaderboardIndex) : (m_leaderboardIndex < 0 || m_rankingEvent == null || m_rankingEvent.GetPlayerId(leaderboardIndex) == ServerDispatch.SafeLocalPlayerID)));
			PickLayout(leaderboardIndex, flag);
			if (m_activeLayout != null)
			{
				RankingEventEntry component = m_activeLayout.GetComponent<RankingEventEntry>();
				if (component != null)
				{
					component.RefreshLayout(m_rankingEvent, m_leaderboard, leaderboardIndex, m_fakeRank);
				}
			}
		}

		private void PickLayout(int rank, bool isPlayer)
		{
			bool flag = false;
			if (m_leaderboard != null)
			{
				flag = m_leaderboard.IsUserVip(rank);
			}
			else
			{
				if (m_rankingEvent == null)
				{
					return;
				}
				int promotionRank = m_rankingEvent.GetPromotionRank();
				flag = rank < promotionRank;
			}
			if (flag)
			{
				if (m_normalLayout != null)
				{
					m_normalLayout.SetActive(false);
				}
				if (m_normalPlayerLayout != null)
				{
					m_normalPlayerLayout.SetActive(false);
				}
				if (m_promotionLayout != null)
				{
					m_promotionLayout.SetActive(!isPlayer);
					if (!isPlayer)
					{
						m_activeLayout = m_promotionLayout;
					}
				}
				if (m_promotionPlayerLayout != null)
				{
					m_promotionPlayerLayout.SetActive(isPlayer);
					if (isPlayer)
					{
						m_activeLayout = m_promotionPlayerLayout;
					}
				}
				return;
			}
			if (m_promotionLayout != null)
			{
				m_promotionLayout.SetActive(false);
			}
			if (m_promotionPlayerLayout != null)
			{
				m_promotionPlayerLayout.SetActive(false);
			}
			if (m_normalLayout != null)
			{
				m_normalLayout.SetActive(!isPlayer);
				if (!isPlayer)
				{
					m_activeLayout = m_normalLayout;
				}
			}
			if (m_normalPlayerLayout != null)
			{
				m_normalPlayerLayout.SetActive(isPlayer);
				if (isPlayer)
				{
					m_activeLayout = m_normalPlayerLayout;
				}
			}
		}
	}
}
