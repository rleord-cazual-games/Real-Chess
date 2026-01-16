using CTNetTypes;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Events;
using SonicDash.Sprites;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class FriendInfoDialog : DialogPage
	{
		[SerializeField]
		private Text m_userName;

		[SerializeField]
		private Text m_userScore;

		[SerializeField]
		private Image m_userImage;

		[SerializeField]
		private Image m_userRank;

		[SerializeField]
		private GameObject m_vipImage;

		[SerializeField]
		private CharacterSpecificContent m_character0;

		[SerializeField]
		private CharacterSpecificContent m_character1;

		[SerializeField]
		private CharacterSpecificContent m_character2;

		[SerializeField]
		private Image m_sprite0;

		[SerializeField]
		private Image m_sprite1;

		[SerializeField]
		private Image m_sprite2;

		[SerializeField]
		private Button m_removeFriendButton;

		[SerializeField]
		private GameObject m_facebookFriendButton;

		[SerializeField]
		private GameObject m_gamecenterFriendButton;

		private static EventLeaderboard m_leaderboard;

		private static int m_leaderboardIndex = -1;

		private int m_status;

		private int m_result;

		private float m_waitingTime;

		private UnityEngine.Sprite m_defaultProfilePic;

		protected override void Awake()
		{
			base.Awake();
			if (m_userImage != null)
			{
				m_defaultProfilePic = m_userImage.sprite;
			}
			HLEventDispatch.RegisterInterest("RemoveCustomFriendResponse", this);
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (m_leaderboard == null)
			{
				return;
			}
			if (m_userName != null)
			{
				m_userName.text = m_leaderboard.GetUserName(m_leaderboardIndex);
			}
			if (m_userScore != null)
			{
				m_userScore.text = HLLanguage.Utilities.FormatNumber(m_leaderboard.GetUserScore(m_leaderboardIndex), 0);
			}
			if (m_userImage != null)
			{
				Texture2D userImage = m_leaderboard.GetUserImage(m_leaderboardIndex);
				if (userImage != null)
				{
					RectTransform rectTransform = (RectTransform)m_userImage.transform;
					Rect rect = new Rect(0f, 0f, userImage.width, userImage.height);
					UnityEngine.Sprite sprite = UnityEngine.Sprite.Create(userImage, rect, rectTransform.anchoredPosition);
					m_userImage.sprite = sprite;
				}
				else
				{
					m_userImage.sprite = m_defaultProfilePic;
				}
			}
			if (m_vipImage != null)
			{
				m_vipImage.SetActive(m_leaderboard.IsUserVip(m_leaderboardIndex));
			}
			if (m_userRank != null)
			{
				int userRank = m_leaderboard.GetUserRank(m_leaderboardIndex);
				LeaderboardController.LoadRankIcon(m_userRank, userRank);
			}
			if (m_character0 != null)
			{
				m_character0.SetCharacter(m_leaderboard.GetCharacter(m_leaderboardIndex, 0));
				m_character0.RefreshContent();
			}
			if (m_character1 != null)
			{
				m_character1.SetCharacter(m_leaderboard.GetCharacter(m_leaderboardIndex, 1));
				m_character1.RefreshContent();
			}
			if (m_character2 != null)
			{
				m_character2.SetCharacter(m_leaderboard.GetCharacter(m_leaderboardIndex, 2));
				m_character2.RefreshContent();
			}
			if (m_sprite0 != null)
			{
				int sprite2 = m_leaderboard.GetSprite(m_leaderboardIndex, 0);
				SonicDash.Sprites.Sprite spriteByUniqueId = MonoSingleton<SpriteDatabase>.Instance.GetSpriteByUniqueId(sprite2);
				if (spriteByUniqueId != null)
				{
					m_sprite0.gameObject.SetActive(true);
					m_sprite0.sprite = GetSpriteImage(spriteByUniqueId, m_leaderboard.GetSpriteLevel(m_leaderboardIndex, 0));
				}
				else
				{
					m_sprite0.gameObject.SetActive(false);
				}
			}
			if (m_sprite1 != null)
			{
				int sprite3 = m_leaderboard.GetSprite(m_leaderboardIndex, 1);
				SonicDash.Sprites.Sprite spriteByUniqueId2 = MonoSingleton<SpriteDatabase>.Instance.GetSpriteByUniqueId(sprite3);
				if (spriteByUniqueId2 != null)
				{
					m_sprite1.gameObject.SetActive(true);
					m_sprite1.sprite = GetSpriteImage(spriteByUniqueId2, m_leaderboard.GetSpriteLevel(m_leaderboardIndex, 1));
				}
				else
				{
					m_sprite1.gameObject.SetActive(false);
				}
			}
			if (m_sprite2 != null)
			{
				int sprite4 = m_leaderboard.GetSprite(m_leaderboardIndex, 2);
				SonicDash.Sprites.Sprite spriteByUniqueId3 = MonoSingleton<SpriteDatabase>.Instance.GetSpriteByUniqueId(sprite4);
				if (spriteByUniqueId3 != null)
				{
					m_sprite2.gameObject.SetActive(true);
					m_sprite2.sprite = GetSpriteImage(spriteByUniqueId3, m_leaderboard.GetSpriteLevel(m_leaderboardIndex, 2));
				}
				else
				{
					m_sprite2.gameObject.SetActive(false);
				}
			}
			long playerId = m_leaderboard.GetPlayerId(m_leaderboardIndex);
			ActiveFriend activeFriend = ServerDispatch.FriendsDispatch.FindUser(playerId);
			if (m_leaderboard.GetPlayerId(m_leaderboardIndex) == ServerDispatch.SafeLocalPlayerID || activeFriend == null)
			{
				if (m_removeFriendButton != null)
				{
					m_removeFriendButton.gameObject.SetActive(false);
				}
				if (m_facebookFriendButton != null)
				{
					m_facebookFriendButton.SetActive(false);
				}
				if (m_gamecenterFriendButton != null)
				{
					m_gamecenterFriendButton.SetActive(false);
				}
				return;
			}
			if (activeFriend == null || activeFriend.Type == 1)
			{
				if (m_removeFriendButton != null)
				{
					m_removeFriendButton.gameObject.SetActive(true);
				}
				if (m_facebookFriendButton != null)
				{
					m_facebookFriendButton.SetActive(false);
				}
				if (m_gamecenterFriendButton != null)
				{
					m_gamecenterFriendButton.SetActive(false);
				}
				return;
			}
			SLSocialNetworkType network;
			ServerDispatch.FriendsDispatch.GetPrimarySocialIDWithNetwork(playerId, out network);
			switch (network)
			{
			case SLSocialNetworkType.Facebook:
				if (m_removeFriendButton != null)
				{
					m_removeFriendButton.gameObject.SetActive(false);
				}
				if (m_facebookFriendButton != null)
				{
					m_facebookFriendButton.SetActive(true);
				}
				if (m_gamecenterFriendButton != null)
				{
					m_gamecenterFriendButton.SetActive(false);
				}
				break;
			case SLSocialNetworkType.GameCenter:
				if (m_removeFriendButton != null)
				{
					m_removeFriendButton.gameObject.SetActive(false);
				}
				if (m_facebookFriendButton != null)
				{
					m_facebookFriendButton.SetActive(false);
				}
				if (m_gamecenterFriendButton != null)
				{
					m_gamecenterFriendButton.SetActive(true);
				}
				break;
			default:
				if (m_removeFriendButton != null)
				{
					m_removeFriendButton.gameObject.SetActive(true);
				}
				if (m_facebookFriendButton != null)
				{
					m_facebookFriendButton.SetActive(false);
				}
				if (m_gamecenterFriendButton != null)
				{
					m_gamecenterFriendButton.SetActive(false);
				}
				break;
			}
		}

		public void Update()
		{
			if (m_status <= 0)
			{
				return;
			}
			m_waitingTime += Time.deltaTime;
			if (m_result < 0 && !(m_waitingTime > 8f))
			{
				return;
			}
			DialogSystem.Instance.CloseCurrentPage();
			DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
			if (m_result > 0)
			{
				displayProperties.m_titleID = LanguageStringIdentifier.ACTION_REMOVE_FRIEND;
				switch (m_result)
				{
				case 1:
					displayProperties.m_informationLabelID = LanguageStringIdentifier.LABEL_FRIEND_REMOVED;
					m_leaderboard.RemoveEntry(m_leaderboardIndex);
					break;
				case 2:
					displayProperties.m_informationLabelID = LanguageStringIdentifier.LABEL_FRIEND_NOT_FOUND;
					break;
				default:
					displayProperties.m_informationLabelID = LanguageStringIdentifier.LABEL_FRIEND_ERROR;
					break;
				}
				displayProperties.m_confirmationLabelID = LanguageStringIdentifier.None;
				displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
				displayProperties.m_negativeButtonEnabled = false;
				displayProperties.m_closeButtonEnabled = false;
				DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties, true);
			}
			else if (m_waitingTime > 8f)
			{
				displayProperties.m_titleID = LanguageStringIdentifier.ACTION_REMOVE_FRIEND;
				displayProperties.m_informationLabelID = LanguageStringIdentifier.IAP_ERROR_NO_INTERNET_INFO;
				displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
				displayProperties.m_negativeButtonEnabled = false;
				displayProperties.m_closeButtonEnabled = false;
				DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties);
			}
			else
			{
				displayProperties.m_titleID = LanguageStringIdentifier.ACTION_REMOVE_FRIEND;
				displayProperties.m_informationLabelID = LanguageStringIdentifier.ACTION_DONE;
				displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
				displayProperties.m_negativeButtonEnabled = false;
				displayProperties.m_closeButtonEnabled = false;
				DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties);
			}
			MonoSingleton<LeaderboardController>.Instance.RequestFetchFriendsLeaderboard(0f);
			m_status = 0;
		}

		public static void SetLeaderboardIndex(EventLeaderboard leaderboard, int index)
		{
			m_leaderboard = leaderboard;
			m_leaderboardIndex = index;
		}

		public void RemoveFriend()
		{
			MonoSingleton<ServerDispatch>.Instance.RequestRemoveCustomFriend(m_leaderboard.GetPlayerId(m_leaderboardIndex));
			m_status = 1;
			m_result = -1;
		}

		private void Event_RemoveCustomFriendResponse(CustomFriendResponse response)
		{
			if (response != null)
			{
				m_result = response.Result;
			}
			else
			{
				m_result = 0;
			}
		}

		private UnityEngine.Sprite GetSpriteImage(SonicDash.Sprites.Sprite theSprite, int spriteLevel)
		{
			if (theSprite.Definition.Type == SpriteDefines.SpriteType.Consumable)
			{
				ConsumableSprite consumableSprite = (ConsumableSprite)theSprite;
				return consumableSprite.DisplayImage;
			}
			if (theSprite.Definition.Type == SpriteDefines.SpriteType.Durable)
			{
				DurableSprite durableSprite = (DurableSprite)theSprite;
				return durableSprite.DisplayImage(spriteLevel);
			}
			return null;
		}
	}
}
