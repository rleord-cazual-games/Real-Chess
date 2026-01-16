using System.Collections;
using System.Collections.Generic;
using CTNetTypes;
using SonicDash.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class LeaderboardUIController : MonoBehaviour
	{
		[SerializeField]
		private bool m_isAlwaysFriendsLeaderboard;

		[SerializeField]
		private GameObject m_playerLeaderboardEntry;

		[SerializeField]
		private GameObject m_friendLeaderboardEntry;

		[SerializeField]
		private GameObject m_fakeFriendLeaderboardEntry;

		[SerializeField]
		private GameObject m_friendRequestLeaderboardEntry;

		[SerializeField]
		private GameObject m_leaderboardObject;

		[SerializeField]
		private ScrollRectRendererOptimiser m_optimiser;

		[SerializeField]
		private UIScrollRectFocus m_rectFocus;

		[SerializeField]
		private PullDownRefresh m_pullDownRefresh;

		[SerializeField]
		private int m_upperMarginIncrease;

		[SerializeField]
		private float m_leaderboardFetchFrequencyInSeconds = 512f;

		[SerializeField]
		private float m_marginLerpTime = 0.3f;

		[SerializeField]
		private Image m_leagueRankIcon;

		[SerializeField]
		private UnityEvent m_onReloadingLeaderboard = new UnityEvent();

		[SerializeField]
		private UnityEvent m_onFinishedReloadingLeaderboard = new UnityEvent();

		private SonicDash.Events.Event m_eventToUse;

		private List<LeaderboardUIEntry> m_usedEntries = new List<LeaderboardUIEntry>();

		private List<LeaderboardUIEntry> m_unusedFriendEntries = new List<LeaderboardUIEntry>();

		private List<LeaderboardUIEntry> m_unusedRequestEntries = new List<LeaderboardUIEntry>();

		private List<LeaderboardUIEntry> m_unusedFakeFriendEntries = new List<LeaderboardUIEntry>();

		private List<long> m_existingFriendIds = new List<long>();

		private VerticalLayoutGroup m_layout;

		private int m_originalPadding;

		private string m_lastRequestedFriendCode;

		private float m_friendRequestTimer;

		private bool m_forceNoFocusNext;

		private bool m_refreshing;

		[DefaultPropertyValue("CODE01")]
		public string FriendCode
		{
			get
			{
				return ServerDispatch.FriendCode;
			}
			private set
			{
			}
		}

		[DefaultPropertyValue(false)]
		public bool StartedRefreshScroll
		{
			get
			{
				return !m_refreshing && m_pullDownRefresh.StartedScrolledForRefresh;
			}
			private set
			{
			}
		}

		[DefaultPropertyValue(0)]
		public float RefreshScrollProgress
		{
			get
			{
				return (!m_refreshing) ? m_pullDownRefresh.ProgressScrolledForRefresh : 0f;
			}
			private set
			{
			}
		}

		[DefaultPropertyValue(false)]
		public bool RefreshReady
		{
			get
			{
				return !m_refreshing && m_pullDownRefresh.EnoughScrolledForRefresh;
			}
			private set
			{
			}
		}

		public void RefreshLeaderbaord()
		{
			if (!m_refreshing)
			{
				m_refreshing = true;
				m_forceNoFocusNext = true;
				StartCoroutine(ChangeTopPadding(false));
				MonoSingleton<LeaderboardController>.Instance.RequestFetchFriendsLeaderboard(0f);
			}
		}

		public void RefreshAnimationGoingUp()
		{
			StartCoroutine(ChangeTopPadding(true));
		}

		public void RefreshAnimationFinihed()
		{
			SetupLeaderboard(false, m_eventToUse);
		}

		public void SetupLeaderboard(bool refresh, SonicDash.Events.Event useEvent = null, bool notFocus = false)
		{
			if (m_leaderboardObject != null && !refresh)
			{
				m_eventToUse = useEvent;
				m_playerLeaderboardEntry.gameObject.SetActive(false);
				m_playerLeaderboardEntry.transform.SetParent(m_leaderboardObject.transform.parent);
				m_existingFriendIds.Clear();
				for (int i = 0; i < m_usedEntries.Count; i++)
				{
					switch (m_usedEntries[i].EntryType)
					{
					case EventLeaderboardScore.LeaderboardEntryType.Friend:
						m_unusedFriendEntries.Add(m_usedEntries[i]);
						m_existingFriendIds.Add(m_usedEntries[i].PlayerID);
						break;
					case EventLeaderboardScore.LeaderboardEntryType.FakeFriend:
						m_unusedFakeFriendEntries.Add(m_usedEntries[i]);
						break;
					case EventLeaderboardScore.LeaderboardEntryType.Request:
						m_unusedRequestEntries.Add(m_usedEntries[i]);
						break;
					}
					m_usedEntries[i].gameObject.SetActive(false);
					m_usedEntries[i].gameObject.transform.SetParent(m_leaderboardObject.transform.parent);
				}
				m_usedEntries.Clear();
			}
			EventLeaderboard currentLeaderboard = MonoSingleton<LeaderboardController>.Instance.ScoreLeaderboard;
			if ((!m_isAlwaysFriendsLeaderboard && MonoSingleton<EventsController>.Instance.EventRunEnded != null) || m_eventToUse != null)
			{
				if (m_eventToUse == null)
				{
					if (MonoSingleton<EventsController>.Instance.EventRunEnded != null)
					{
						m_eventToUse = MonoSingleton<EventsController>.Instance.EventRunEnded;
					}
					else
					{
						m_eventToUse = MonoSingleton<EventsController>.Instance.LastActiveEvent;
					}
				}
				currentLeaderboard = m_eventToUse.GetLeaderboard();
				Sprite rankIcon = m_eventToUse.RankIcon;
				if (rankIcon != null && m_leagueRankIcon != null)
				{
					m_leagueRankIcon.sprite = rankIcon;
					m_leagueRankIcon.gameObject.SetActive(true);
				}
				else
				{
					m_leagueRankIcon.gameObject.SetActive(false);
				}
			}
			SetupSpecificLeaderboard(refresh, currentLeaderboard, notFocus, m_eventToUse);
		}

		private void Awake()
		{
			m_layout = m_leaderboardObject.GetComponent<VerticalLayoutGroup>();
			m_originalPadding = m_layout.padding.top;
		}

		private void OnEnable()
		{
			HLEventDispatch.RegisterInterest("FriendLeaderboardResponse", this, HLEventDispatch.Priority.Lowest);
			HLEventDispatch.RegisterInterest("LeaderboardRequest", this);
			HLEventDispatch.RegisterInterest("AddCustomFriendResponse", this, HLEventDispatch.Priority.Lowest);
			HLEventDispatch.RegisterInterest("LeaderboardFriendRequestChanged", this);
			HLEventDispatch.RegisterInterest("OnSocialLogoutSuccess", this, HLEventDispatch.Priority.Low);
			HLEventDispatch.RegisterInterest("OnSocialLoginSuccess", this, HLEventDispatch.Priority.Low);
		}

		private void OnDisable()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void Update()
		{
			MonoSingleton<LeaderboardController>.Instance.RequestFetchFriendsLeaderboard(m_leaderboardFetchFrequencyInSeconds);
			if (m_friendRequestTimer > 0f)
			{
				m_friendRequestTimer -= Time.deltaTime;
				if (m_friendRequestTimer <= 0f)
				{
					m_lastRequestedFriendCode = string.Empty;
					m_forceNoFocusNext = true;
				}
			}
		}

		private void Event_OnSocialLoginSuccess(SLSocialUser user)
		{
			MonoSingleton<LeaderboardController>.Instance.RequestFetchFriendsLeaderboard(0f);
		}

		private void Event_OnSocialLogoutSuccess(SLSocialUser user)
		{
			MonoSingleton<LeaderboardController>.Instance.RequestFetchFriendsLeaderboard(0f);
		}

		private void Event_FriendLeaderboardResponse(GetFriendLeaderboardResponse response)
		{
			m_onFinishedReloadingLeaderboard.Invoke();
		}

		private IEnumerator ChangeTopPadding(bool decrease)
		{
			float lerpValue = 0f;
			float marginTimeCount = 0f;
			int startValue;
			int endValue;
			if (decrease)
			{
				startValue = m_originalPadding + m_upperMarginIncrease;
				endValue = m_originalPadding;
			}
			else
			{
				startValue = m_originalPadding;
				endValue = m_originalPadding + m_upperMarginIncrease;
			}
			while (lerpValue <= 1f)
			{
				yield return null;
				marginTimeCount += Time.deltaTime;
				lerpValue = marginTimeCount / m_marginLerpTime;
				m_layout.padding.top = (int)Mathf.Lerp(startValue, endValue, lerpValue);
				m_layout.SetLayoutVertical();
			}
		}

		private void Event_LeaderboardRequest()
		{
			m_onReloadingLeaderboard.Invoke();
		}

		private void Event_AddCustomFriendResponse(CustomFriendResponse response, string friendCode)
		{
			if (response != null)
			{
				if (m_lastRequestedFriendCode != friendCode)
				{
					m_lastRequestedFriendCode = string.Empty;
				}
				if (response.Result == 1)
				{
					MonoSingleton<LeaderboardController>.Instance.RequestFetchFriendsLeaderboard(0f);
					return;
				}
				MonoSingleton<LeaderboardController>.Instance.LocalRefresh();
				SetupLeaderboard(false, m_eventToUse);
			}
		}

		private void Event_LeaderboardFriendRequestChanged(string friendCode, bool notFocus)
		{
			MonoSingleton<LeaderboardController>.Instance.LocalRefresh();
			m_lastRequestedFriendCode = friendCode;
			m_friendRequestTimer = 3f;
			SetupLeaderboard(false, m_eventToUse, notFocus);
		}

		private void SetupSpecificLeaderboard(bool refresh, EventLeaderboard currentLeaderboard, bool notFocus, SonicDash.Events.Event eventToUse)
		{
			if (m_leaderboardObject != null && !refresh && currentLeaderboard != null)
			{
				LeaderboardUIEntry leaderboardUIEntry = null;
				LeaderboardUIEntry leaderboardUIEntry2 = null;
				LeaderboardUIEntry leaderboardUIEntry3 = null;
				int numEntries = currentLeaderboard.GetNumEntries();
				for (int i = 0; i < numEntries; i++)
				{
					EventLeaderboardScore.LeaderboardEntryType entryType = currentLeaderboard.GetEntryType(i);
					LeaderboardUIEntry leaderboardUIEntry4 = null;
					switch (entryType)
					{
					case EventLeaderboardScore.LeaderboardEntryType.Player:
						leaderboardUIEntry4 = m_playerLeaderboardEntry.GetComponent<LeaderboardUIEntry>();
						leaderboardUIEntry = leaderboardUIEntry4;
						break;
					case EventLeaderboardScore.LeaderboardEntryType.Friend:
						if (m_unusedFriendEntries.Count > 0)
						{
							leaderboardUIEntry4 = m_unusedFriendEntries[m_unusedFriendEntries.Count - 1];
							m_unusedFriendEntries.RemoveAt(m_unusedFriendEntries.Count - 1);
						}
						else
						{
							leaderboardUIEntry4 = Object.Instantiate(m_friendLeaderboardEntry).GetComponent<LeaderboardUIEntry>();
						}
						if (!m_existingFriendIds.Contains(currentLeaderboard.GetPlayerId(i)))
						{
							leaderboardUIEntry3 = leaderboardUIEntry4;
						}
						break;
					case EventLeaderboardScore.LeaderboardEntryType.FakeFriend:
						if (m_unusedFakeFriendEntries.Count > 0)
						{
							leaderboardUIEntry4 = m_unusedFakeFriendEntries[m_unusedFakeFriendEntries.Count - 1];
							m_unusedFakeFriendEntries.RemoveAt(m_unusedFakeFriendEntries.Count - 1);
						}
						else
						{
							leaderboardUIEntry4 = Object.Instantiate(m_fakeFriendLeaderboardEntry).GetComponent<LeaderboardUIEntry>();
						}
						break;
					case EventLeaderboardScore.LeaderboardEntryType.Request:
						if (currentLeaderboard.GetEntryRequestStatus(i) != FriendRequestManager.RequestStatus.Deleted)
						{
							if (m_unusedRequestEntries.Count > 0)
							{
								leaderboardUIEntry4 = m_unusedRequestEntries[m_unusedRequestEntries.Count - 1];
								m_unusedRequestEntries.RemoveAt(m_unusedRequestEntries.Count - 1);
							}
							else
							{
								leaderboardUIEntry4 = Object.Instantiate(m_friendRequestLeaderboardEntry).GetComponent<LeaderboardUIEntry>();
							}
							if (currentLeaderboard.GetUserName(i) == m_lastRequestedFriendCode)
							{
								leaderboardUIEntry2 = leaderboardUIEntry4;
							}
						}
						break;
					}
					if (leaderboardUIEntry4 != null)
					{
						m_usedEntries.Add(leaderboardUIEntry4);
						leaderboardUIEntry4.SetupEntry(currentLeaderboard, i, eventToUse);
						leaderboardUIEntry4.gameObject.SetActive(true);
						leaderboardUIEntry4.gameObject.transform.SetParent(m_leaderboardObject.transform);
					}
				}
				if (m_optimiser != null)
				{
					m_optimiser.SetDirtySkipAFrame();
				}
				if (m_rectFocus != null && !notFocus && !m_forceNoFocusNext)
				{
					if (leaderboardUIEntry2 != null)
					{
						StartCoroutine(FocusOnRightEntryAfterFrame(leaderboardUIEntry2));
						leaderboardUIEntry2 = null;
					}
					else if (leaderboardUIEntry3 != null && !string.IsNullOrEmpty(m_lastRequestedFriendCode))
					{
						StartCoroutine(FocusOnRightEntryAfterFrame(leaderboardUIEntry3));
						leaderboardUIEntry3 = null;
						m_lastRequestedFriendCode = string.Empty;
					}
					else if (m_playerLeaderboardEntry != null && leaderboardUIEntry != null)
					{
						StartCoroutine(FocusOnRightEntryAfterFrame(leaderboardUIEntry));
					}
				}
			}
			m_forceNoFocusNext = false;
			m_refreshing = false;
		}

		private IEnumerator FocusOnRightEntryAfterFrame(LeaderboardUIEntry entry)
		{
			yield return new WaitForEndOfFrame();
			m_rectFocus.SetSelectedItem(entry.gameObject);
		}
	}
}
