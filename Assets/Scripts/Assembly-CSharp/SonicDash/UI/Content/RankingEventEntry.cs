using Hardlight.Localisation;
using SonicDash.Events;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class RankingEventEntry : MonoBehaviour
	{
		[SerializeField]
		private PropertyReference m_userNameLabel;

		[SerializeField]
		private PropertyReference m_userScoreLabel;

		[SerializeField]
		private PropertyReference m_entryRankLabel;

		[SerializeField]
		private PropertyReference m_playerRankUpLabel;

		[SerializeField]
		private PropertyReference m_playerRankDownLabel;

		[SerializeField]
		private Image m_prizeImage;

		[SerializeField]
		private PropertyReference m_prizeText;

		[SerializeField]
		private GameObject m_boxTag;

		[SerializeField]
		private PropertyReference m_profilePic;

		[SerializeField]
		private Image m_rankPic;

		private int m_currentRank = -1;

		public Sprite PrizeImageSprite
		{
			get
			{
				if (m_prizeImage != null)
				{
					return m_prizeImage.sprite;
				}
				return null;
			}
		}

		public void RefreshLayout(SonicDash.Events.Event theEvent, EventLeaderboard theLeaderboard, int leaderboardIndex, int fakeRank)
		{
			bool flag = false;
			int num = ((fakeRank <= 0) ? leaderboardIndex : (fakeRank - 1));
			flag = ((theLeaderboard != null) ? (theLeaderboard.GetPlayerId(leaderboardIndex) == ServerDispatch.SafeLocalPlayerID) : ((theEvent.EventClassification == EventDefinition.Classification.Global) ? theEvent.IsPlayerSegment(leaderboardIndex) : (leaderboardIndex <= 0 || theEvent.GetPlayerId(leaderboardIndex) == ServerDispatch.SafeLocalPlayerID)));
			if (theEvent != null && theEvent.EventClassification == EventDefinition.Classification.Global)
			{
				string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_GLOBAL_PERCENTAGE);
				string value = string.Format(format, theEvent.GetSegmentPercentage(leaderboardIndex));
				if (m_entryRankLabel != null)
				{
					m_entryRankLabel.Set(value);
				}
			}
			else
			{
				int rank = ((fakeRank <= 0) ? (leaderboardIndex + 1) : fakeRank);
				if (m_entryRankLabel != null)
				{
					if (theEvent != null && !theEvent.IsRankingPlaceRewarded(rank))
					{
						m_entryRankLabel.Set("-");
					}
					else
					{
						m_entryRankLabel.Set(rank.ToString());
					}
				}
			}
			if (theEvent != null)
			{
				if (flag)
				{
					int num2 = theEvent.RankingChange();
					if (m_playerRankUpLabel != null)
					{
						m_playerRankUpLabel.Set(num2 > 0);
					}
					if (m_playerRankDownLabel != null)
					{
						m_playerRankDownLabel.Set(num2 < 0);
					}
					theEvent.StoreLeaderboardPosition();
				}
				int index = ((theEvent.EventClassification != EventDefinition.Classification.Global) ? theEvent.CalcRewardIndexFromRank(num) : num);
				EventReward rankingReward = theEvent.GetRankingReward(index);
				if (rankingReward != null)
				{
					int quantity = 0;
					string theType;
					rankingReward.GetTopPrize(out theType, out quantity);
					if (m_prizeImage != null)
					{
						m_prizeImage.gameObject.SetActive(true);
						m_prizeImage.sprite = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeImage(theType);
					}
					if (m_prizeText != null)
					{
						m_prizeText.Set(MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeText(theType));
					}
					if (m_boxTag != null)
					{
						m_boxTag.SetActive(quantity > 1);
						Text componentInChildren = m_boxTag.GetComponentInChildren<Text>();
						if (componentInChildren != null)
						{
							componentInChildren.text = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_PRIZE_MULTIPLIER), quantity);
						}
					}
				}
				else
				{
					if (m_prizeImage != null)
					{
						m_prizeImage.gameObject.SetActive(false);
					}
					if (m_prizeText != null)
					{
						m_prizeText.Set(string.Empty);
					}
					if (m_boxTag != null)
					{
						m_boxTag.SetActive(false);
					}
				}
			}
			RefreshName(leaderboardIndex, theEvent, theLeaderboard);
			RefreshScore(leaderboardIndex, theEvent, theLeaderboard);
			RefreshProfilePic(leaderboardIndex, theEvent, theLeaderboard);
			RefreshRankingPic(leaderboardIndex, theEvent, theLeaderboard);
		}

		private void RefreshName(int leaderboardIndex, SonicDash.Events.Event theEvent, EventLeaderboard theLeaderboard)
		{
			string value = string.Empty;
			if (theLeaderboard != null)
			{
				value = theLeaderboard.GetUserName(leaderboardIndex);
			}
			else if (theEvent.EventClassification != EventDefinition.Classification.Global)
			{
				value = ((leaderboardIndex >= 0) ? theEvent.GetUserName(leaderboardIndex) : HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_YOUR_SCORE));
			}
			else if (theEvent.IsPlayerSegment(leaderboardIndex))
			{
				value = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_GLOBAL_PROGRESS);
			}
			if (m_userNameLabel != null)
			{
				m_userNameLabel.Set(value);
			}
		}

		private void RefreshScore(int leaderboardIndex, SonicDash.Events.Event theEvent, EventLeaderboard theLeaderboard)
		{
			string value = string.Empty;
			if (theLeaderboard != null)
			{
				value = theLeaderboard.GetUserScore(leaderboardIndex).ToString();
			}
			else if (theEvent.EventClassification != EventDefinition.Classification.Global)
			{
				value = ((leaderboardIndex >= 0) ? theEvent.GetUserScore(leaderboardIndex).ToString() : theEvent.Progress.ToString());
			}
			else if (theEvent.IsPlayerSegment(leaderboardIndex))
			{
				string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_GLOBAL_PROGRESS);
				value = string.Format(format, (int)theEvent.CalcPlayerGlobalPercentage());
			}
			if (m_userScoreLabel != null)
			{
				m_userScoreLabel.Set(value);
			}
		}

		private void RefreshProfilePic(int leaderboardIndex, SonicDash.Events.Event theEvent, EventLeaderboard theLeaderboard)
		{
			if (m_profilePic == null || !(m_profilePic.target != null))
			{
				return;
			}
			if (theEvent != null && theEvent.EventClassification == EventDefinition.Classification.Global)
			{
				m_profilePic.target.gameObject.SetActive(false);
				return;
			}
			Texture2D texture2D = null;
			texture2D = ((theLeaderboard == null) ? theEvent.GetUserImage(leaderboardIndex) : theLeaderboard.GetUserImage(leaderboardIndex));
			if (texture2D != null)
			{
				RectTransform rectTransform = (RectTransform)m_profilePic.target.gameObject.transform;
				Rect rect = new Rect(0f, 0f, texture2D.width, texture2D.height);
				Sprite value = Sprite.Create(texture2D, rect, rectTransform.anchoredPosition);
				m_profilePic.Set(value);
				m_profilePic.target.gameObject.SetActive(true);
			}
			else
			{
				m_profilePic.target.gameObject.SetActive(false);
			}
		}

		private void RefreshRankingPic(int leaderboardIndex, SonicDash.Events.Event theEvent, EventLeaderboard theLeaderboard)
		{
			if (m_rankPic != null)
			{
				int num = -1;
				if (theLeaderboard != null)
				{
					num = theLeaderboard.GetUserRank(leaderboardIndex);
				}
				if (num != m_currentRank)
				{
					LeaderboardController.LoadRankIcon(m_rankPic, num);
					m_currentRank = num;
				}
			}
		}
	}
}
