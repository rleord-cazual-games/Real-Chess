using System.Collections;
using System.Collections.Generic;
using SonicDash.Events;
using SonicDash.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class NextScoreHud : MonoBehaviour
	{
		public bool m_showFriendName;

		[SerializeField]
		private Animator m_hudAnimator;

		[SerializeField]
		private Image m_friendImage;

		[SerializeField]
		private Text m_friendScore;

		[SerializeField]
		private Text m_friendScoreBoundary;

		[SerializeField]
		private Text m_friendName;

		[SerializeField]
		private int m_friendNameMaxLength = 10;

		[SerializeField]
		private float m_waitingTimeBetweenScores = 0.5f;

		[SerializeField]
		private List<long> m_aproachingScores = new List<long>();

		private int m_aproachingScoreIndex = -1;

		private int m_currentShownScoreIndex = -1;

		private bool m_noNextScore;

		private bool m_changingScore;

		public void FinishedClosing()
		{
			if (m_changingScore)
			{
				StartCoroutine(ChangeToNextScore());
			}
		}

		private void OnEnable()
		{
			m_aproachingScoreIndex = -1;
			m_currentShownScoreIndex = -1;
			m_noNextScore = false;
			m_changingScore = false;
		}

		private void Update()
		{
			long totalScore = MonoSingleton<Scoring>.Instance.GetTotalScore();
			long num = 0L;
			if (m_currentShownScoreIndex >= 0)
			{
				num = MonoSingleton<LeaderboardController>.Instance.ScoreLeaderboard.GetUserScore(m_currentShownScoreIndex);
				long num2 = num - totalScore;
				if (!m_noNextScore && totalScore > num && !m_changingScore)
				{
					m_changingScore = true;
					m_friendScore.text = "0";
					m_hudAnimator.SetTrigger("close");
				}
				else if (!m_noNextScore && !m_changingScore)
				{
					m_friendScore.text = num2.ToString();
					if (m_aproachingScoreIndex >= 0 && m_aproachingScoreIndex < m_aproachingScores.Count && num2 < m_aproachingScores[m_aproachingScoreIndex])
					{
						m_friendScoreBoundary.text = m_aproachingScores[m_aproachingScoreIndex].ToString();
						m_hudAnimator.SetTrigger("boundary");
						m_aproachingScoreIndex++;
					}
				}
			}
			else
			{
				StartCoroutine(ChangeToNextScore());
			}
		}

		private int GetNextScoreToBeatIndex(out bool noAvailable)
		{
			long totalScore = MonoSingleton<Scoring>.Instance.GetTotalScore();
			int nextLeaderboardScoreAboveScoreIndex = MonoSingleton<LeaderboardController>.Instance.ScoreLeaderboard.GetNextLeaderboardScoreAboveScoreIndex(totalScore);
			if (nextLeaderboardScoreAboveScoreIndex < 0)
			{
				noAvailable = true;
			}
			else
			{
				noAvailable = false;
			}
			return nextLeaderboardScoreAboveScoreIndex;
		}

		private IEnumerator ChangeToNextScore()
		{
			long nextScore = 0L;
			m_currentShownScoreIndex = GetNextScoreToBeatIndex(out m_noNextScore);
			if (!m_noNextScore)
			{
				nextScore = MonoSingleton<LeaderboardController>.Instance.ScoreLeaderboard.GetUserScore(m_currentShownScoreIndex);
				Texture2D profilePic = MonoSingleton<LeaderboardController>.Instance.ScoreLeaderboard.GetUserImage(m_currentShownScoreIndex);
				if (profilePic != null)
				{
					RectTransform rectTransform = (RectTransform)m_friendImage.transform;
					Rect rect = new Rect(0f, 0f, profilePic.width, profilePic.height);
					Sprite sprite = Sprite.Create(profilePic, rect, rectTransform.anchoredPosition);
					m_friendImage.sprite = sprite;
					m_friendImage.enabled = true;
				}
				else
				{
					m_friendImage.sprite = null;
					m_friendImage.enabled = false;
				}
				yield return new WaitForSeconds(m_waitingTimeBetweenScores);
				if (m_friendName != null)
				{
					m_showFriendName = MonoSingleton<LeaderboardController>.Instance.ScoreLeaderboard.GetEntryType(m_currentShownScoreIndex) != EventLeaderboardScore.LeaderboardEntryType.FakeFriend;
					if (m_showFriendName)
					{
						m_friendName.text = MonoSingleton<LeaderboardController>.Instance.ScoreLeaderboard.GetUserName(m_currentShownScoreIndex);
						if (m_friendName.text.Length > m_friendNameMaxLength)
						{
							m_friendName.text = string.Format("{0}…", m_friendName.text.Substring(0, m_friendNameMaxLength));
						}
					}
				}
				long diff = nextScore - MonoSingleton<Scoring>.Instance.GetTotalScore();
				m_friendScore.text = diff.ToString();
				m_aproachingScoreIndex = GetStartingIndexForNextScore(diff);
				m_hudAnimator.SetTrigger("open");
			}
			m_changingScore = false;
		}

		private int GetStartingIndexForNextScore(long scoreDifference)
		{
			int num = 0;
			for (int i = 0; i < m_aproachingScores.Count; i++)
			{
				if (scoreDifference < m_aproachingScores[i])
				{
					num = i;
				}
			}
			return ++num;
		}
	}
}
