using Hardlight.Localisation;
using SonicDash.AgeRangeLimit;
using SonicDash.Events;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class LeaderboardUIEntry : MonoBehaviour
	{
		[SerializeField]
		private EventLeaderboardScore.LeaderboardEntryType m_type;

		[SerializeField]
		private Text m_position;

		[SerializeField]
		private Text m_name;

		[SerializeField]
		private Text m_score;

		[SerializeField]
		private Image m_image;

		[SerializeField]
		private GameObject m_PrizeObject;

		[SerializeField]
		private Image m_prizeImage;

		[SerializeField]
		private Text m_prizeText;

		[SerializeField]
		private Text m_pendingText;

		[SerializeField]
		private GameObject m_imageObject;

		[SerializeField]
		private GameObject m_facebookButton;

		[SerializeField]
		private GameObject m_errorContent;

		[SerializeField]
		private GameObject m_pendingContent;

		[SerializeField]
		private Text m_errorText;

		[SerializeField]
		private Sprite m_noPictureSprite;

		private SonicDash.Events.Event m_rankingEvent;

		private EventLeaderboard m_leaderboard;

		public EventLeaderboardScore.LeaderboardEntryType EntryType
		{
			get
			{
				return m_type;
			}
		}

		public int NumEntry { get; private set; }

		public long PlayerID { get; private set; }

		public void ShowPlayerInfo()
		{
			if (m_leaderboard.GetEntryType(NumEntry) != EventLeaderboardScore.LeaderboardEntryType.Request)
			{
				if (m_rankingEvent != null)
				{
					FriendInfoDialog.SetLeaderboardIndex(m_rankingEvent.GetLeaderboard(), NumEntry);
				}
				else
				{
					FriendInfoDialog.SetLeaderboardIndex(m_leaderboard, NumEntry);
				}
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.friend_info);
			}
		}

		public void RemoveRequest()
		{
			if (EntryType == EventLeaderboardScore.LeaderboardEntryType.Request)
			{
				m_leaderboard.RemoveRequest(NumEntry);
				HLEventDispatch.GenerateEvent("LeaderboardFriendRequestChanged", string.Empty, true);
			}
		}

		public void SetupEntry(EventLeaderboard leaderboard, int index, SonicDash.Events.Event rankingEvent)
		{
			NumEntry = index;
			m_leaderboard = leaderboard;
			m_rankingEvent = rankingEvent;
			PlayerID = m_leaderboard.GetPlayerId(NumEntry);
			if (m_rankingEvent == null)
			{
				if (m_position != null)
				{
					m_position.text = (NumEntry + 1).ToString();
				}
				if (m_name != null)
				{
					m_name.text = m_leaderboard.GetUserName(index);
				}
				if (m_score != null)
				{
					m_score.text = HLLanguage.Utilities.FormatNumber(m_leaderboard.GetUserScore(index));
				}
				Texture2D userImage = m_leaderboard.GetUserImage(index);
				if (userImage != null)
				{
					RectTransform rectTransform = (RectTransform)m_image.transform;
					Rect rect = new Rect(0f, 0f, userImage.width, userImage.height);
					Sprite sprite = Sprite.Create(userImage, rect, rectTransform.anchoredPosition);
					m_image.sprite = sprite;
					if (m_facebookButton != null)
					{
						m_facebookButton.SetActive(false);
					}
					m_imageObject.SetActive(true);
				}
				else if (m_facebookButton != null && !SLPluginSocial.IsSocialLoggedIn() && !MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Social))
				{
					m_facebookButton.SetActive(true);
					m_imageObject.SetActive(false);
				}
				else
				{
					m_image.sprite = m_noPictureSprite;
					if (m_facebookButton != null)
					{
						m_facebookButton.SetActive(false);
					}
					m_imageObject.SetActive(true);
				}
				FriendRequestManager.RequestStatus? entryRequestStatus = m_leaderboard.GetEntryRequestStatus(index);
				if (!entryRequestStatus.HasValue)
				{
					return;
				}
				bool flag = entryRequestStatus.GetValueOrDefault() == FriendRequestManager.RequestStatus.Pending;
				m_pendingContent.SetActive(flag);
				m_errorContent.SetActive(!flag);
				if (entryRequestStatus.HasValue)
				{
					switch (entryRequestStatus.Value)
					{
					case FriendRequestManager.RequestStatus.Error_NotFound:
						m_errorText.text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_FRIEND_NOT_FOUND);
						break;
					case FriendRequestManager.RequestStatus.Error_Limit:
						m_errorText.text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_FRIEND_LIMIT_REACHED);
						break;
					}
				}
				if (m_pendingText != null)
				{
					if (ServerDispatch.GetConnectionState() == ServerDispatch.ConnectionState.NoInternet)
					{
						m_pendingText.text = HLLanguage.Strings.GetString(LanguageStringIdentifier.NO_INTERNET_TITLE);
					}
					else if (!ServerDispatch.IsServerOnline())
					{
						m_pendingText.text = HLLanguage.Strings.GetString(LanguageStringIdentifier.SERVER_CONNECTING);
					}
					else
					{
						m_pendingText.text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_LEADERBOARD_PENDING);
					}
				}
				return;
			}
			m_name.text = m_rankingEvent.GetUserName(index);
			m_score.text = m_rankingEvent.GetUserScore(index).ToString();
			Texture2D userImage2 = m_rankingEvent.GetUserImage(index);
			if (userImage2 != null)
			{
				RectTransform rectTransform2 = (RectTransform)m_image.transform;
				Rect rect2 = new Rect(0f, 0f, userImage2.width, userImage2.height);
				Sprite sprite2 = Sprite.Create(userImage2, rect2, rectTransform2.anchoredPosition);
				m_image.sprite = sprite2;
				if (m_facebookButton != null)
				{
					m_facebookButton.SetActive(false);
				}
				m_imageObject.SetActive(true);
			}
			else if (m_facebookButton != null && !SLPluginSocial.IsSocialLoggedIn() && !MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Social))
			{
				m_facebookButton.SetActive(true);
				m_imageObject.SetActive(false);
			}
			else
			{
				m_image.sprite = m_noPictureSprite;
				if (m_facebookButton != null)
				{
					m_facebookButton.SetActive(false);
				}
				m_imageObject.SetActive(true);
			}
			if (m_rankingEvent != null && m_rankingEvent.EventClassification == EventDefinition.Classification.Global)
			{
				string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_GLOBAL_PERCENTAGE);
				string text = string.Format(format, m_rankingEvent.GetSegmentPercentage(index));
				if (m_position != null)
				{
					m_position.text = text;
				}
			}
			else
			{
				int rank = index + 1;
				if (m_position != null)
				{
					if (m_rankingEvent != null && !m_rankingEvent.IsRankingPlaceRewarded(rank))
					{
						m_position.text = "-";
					}
					else
					{
						m_position.text = rank.ToString();
					}
				}
			}
			int index2 = ((m_rankingEvent.EventClassification != EventDefinition.Classification.Global) ? m_rankingEvent.CalcRewardIndexFromRank(index) : index);
			EventReward rankingReward = m_rankingEvent.GetRankingReward(index2);
			if (rankingReward != null)
			{
				int quantity = 0;
				string theType;
				rankingReward.GetTopPrize(out theType, out quantity);
				if (m_PrizeObject != null && m_prizeImage != null && m_prizeText != null)
				{
					m_PrizeObject.SetActive(true);
					m_prizeImage.sprite = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeImage(theType);
					m_prizeText.text = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeText(theType);
				}
			}
		}
	}
}
