using System;
using Hardlight.Localisation;
using SonicDash.FTUE;
using SonicDash.Vip;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI
{
	public class SpriteDropScreenController : MenuPage
	{
		private bool m_WantDurableFTUESprite;

		private bool m_WantConsumeableFTUESprite;

		private int m_CurrentPurchaseIndex;

		[SerializeField]
		private UnityEvent m_onOpenBox = new UnityEvent();

		[SerializeField]
		private GameObject m_contentToggle;

		[SerializeField]
		private PropertyReference m_vipModeButton;

		private string m_nextSpriteTimeString = "99h 99m 99s";

		private string m_nextSpriteTimeStringVip = "99h 99m 99s";

		public string NextSpriteTimeString
		{
			get
			{
				return m_nextSpriteTimeString;
			}
			private set
			{
			}
		}

		public string NextSpriteTimeStringVip
		{
			get
			{
				return m_nextSpriteTimeStringVip;
			}
			private set
			{
			}
		}

		public bool WantDurableFTUESprite
		{
			get
			{
				return m_WantDurableFTUESprite;
			}
			private set
			{
				m_WantDurableFTUESprite = value;
			}
		}

		public bool WantConsumeableFTUESprite
		{
			get
			{
				return m_WantConsumeableFTUESprite;
			}
			private set
			{
				m_WantConsumeableFTUESprite = value;
			}
		}

		public int CurrentPurchaseIndex
		{
			get
			{
				return m_CurrentPurchaseIndex;
			}
			private set
			{
			}
		}

		public bool ShowVipTimer
		{
			get
			{
				if (MonoSingleton<VipManager>.Instance != null)
				{
					return !MonoSingleton<VipManager>.Instance.IsVip;
				}
				return true;
			}
			set
			{
			}
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (!MonoSingleton<SpriteDropManager>.Instance.IsTimeTrusted() && !MonoSingleton<FTUEManager>.Instance.IsFTUEActive())
			{
				ServerDispatch.EnsureConnectionNotifyUser(null);
			}
			UpdateCurrentPurchaseIndex(MonoSingleton<SpriteDropManager>.Instance.GetCurrentPurchaseIndex());
		}

		public void DialogGeneralInformationConfirm()
		{
			OpenPreviousMenuPage openPreviousMenuPage = UnityEngine.Object.FindObjectOfType<OpenPreviousMenuPage>();
			if (openPreviousMenuPage != null)
			{
				openPreviousMenuPage.OpenPage();
			}
		}

		public void WarnAboutUntrustedTime()
		{
			DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
			displayProperties.m_confirmationCallback = DialogGeneralInformationConfirm;
			displayProperties.m_titleID = LanguageStringIdentifier.TRUSTED_TIME_TITLE;
			displayProperties.m_informationLabelID = LanguageStringIdentifier.TRUSTED_TIME_INFO;
			displayProperties.m_confirmationLabelID = LanguageStringIdentifier.LABEL_TIME_EXPIRED;
			displayProperties.m_negativeButtonLabelID = LanguageStringIdentifier.ACTION_OK;
			displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
			displayProperties.m_negativeButtonEnabled = false;
			displayProperties.m_closeButtonEnabled = false;
			DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties);
		}

		private void Update()
		{
			if (!(MenuSystem.Instance.CurrentPage == this) || !(MonoSingleton<SpriteDropManager>.Instance != null))
			{
				return;
			}
			TimeSpan timeUntilNextSpriteDrop = MonoSingleton<SpriteDropManager>.Instance.GetTimeUntilNextSpriteDrop();
			if (timeUntilNextSpriteDrop.Hours > 0)
			{
				m_nextSpriteTimeString = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_COUNTDOWN), timeUntilNextSpriteDrop.Hours.ToString(), timeUntilNextSpriteDrop.Minutes.ToString("00"), timeUntilNextSpriteDrop.Seconds.ToString("00"));
			}
			else if (timeUntilNextSpriteDrop.Minutes > 0)
			{
				m_nextSpriteTimeString = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_COUNTDOWN_MS), timeUntilNextSpriteDrop.Minutes.ToString("00"), timeUntilNextSpriteDrop.Seconds.ToString("00"));
			}
			else
			{
				m_nextSpriteTimeString = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_COUNTDOWN_S), timeUntilNextSpriteDrop.Seconds.ToString("00"));
			}
			timeUntilNextSpriteDrop -= MonoSingleton<SpriteDropManager>.Instance.VipTimeReduction;
			if (timeUntilNextSpriteDrop <= TimeSpan.Zero)
			{
				m_nextSpriteTimeStringVip = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_READY);
			}
			else if (timeUntilNextSpriteDrop.Hours > 0)
			{
				m_nextSpriteTimeStringVip = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_COUNTDOWN), timeUntilNextSpriteDrop.Hours.ToString(), timeUntilNextSpriteDrop.Minutes.ToString("00"), timeUntilNextSpriteDrop.Seconds.ToString("00"));
			}
			else if (timeUntilNextSpriteDrop.Minutes > 0)
			{
				m_nextSpriteTimeStringVip = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_COUNTDOWN_MS), timeUntilNextSpriteDrop.Minutes.ToString("00"), timeUntilNextSpriteDrop.Seconds.ToString("00"));
			}
			else
			{
				m_nextSpriteTimeStringVip = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_COUNTDOWN_S), timeUntilNextSpriteDrop.Seconds.ToString("00"));
			}
			if (m_contentToggle != null)
			{
				m_contentToggle.SetActive(!MonoSingleton<SpriteDropManager>.Instance.IsSpriteDropReady());
			}
			if (m_vipModeButton != null)
			{
				if (MonoSingleton<VipManager>.Instance.IsVip)
				{
					m_vipModeButton.Set(false);
				}
				else
				{
					m_vipModeButton.Set(true);
				}
			}
			int currentPurchaseIndex = MonoSingleton<SpriteDropManager>.Instance.GetCurrentPurchaseIndex();
			if (currentPurchaseIndex != m_CurrentPurchaseIndex)
			{
				UpdateCurrentPurchaseIndex(currentPurchaseIndex);
			}
		}

		private void UpdateCurrentPurchaseIndex(int purchaseIndex)
		{
			m_CurrentPurchaseIndex = purchaseIndex;
			ProductPriceHelper componentInChildren = GetComponentInChildren<ProductPriceHelper>();
			if ((bool)componentInChildren)
			{
				componentInChildren.RefreshFields();
			}
		}

		private void SetupSpriteDialog(bool ftueSprite = false)
		{
			SpriteDropDialog.SpriteWon = MonoSingleton<SpriteDropManager>.Instance.AwardedSprite;
			SpriteDropDialog.AwardingFTUESprite = ftueSprite;
		}

		private bool PurchaseCallback(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success)
			{
				SetupSpriteDialog(m_WantDurableFTUESprite || m_WantConsumeableFTUESprite);
				m_onOpenBox.Invoke();
				DialogSystem.Instance.EnqueuePageAfterCurrent(DialogPageIdentifier.sprite_drop_dialog);
				MonoSingleton<SpriteDropManager>.Instance.SetupNewSpriteDrop(writer);
			}
			return true;
		}

		public void OnPressBuyButton()
		{
			if (!MonoSingleton<SpriteDropManager>.Instance.IsTimeTrusted())
			{
				ServerDispatch.EnsureConnectionNotifyUser(null);
				return;
			}
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext("SpriteDrop");
			purchaseContext.PromptWhenShortOfFunds = true;
			purchaseContext.PurchaseIndex = MonoSingleton<SpriteDropManager>.Instance.GetCurrentPurchaseIndex();
			if (m_WantDurableFTUESprite || m_WantConsumeableFTUESprite)
			{
				MonoSingleton<SpriteDropManager>.Instance.SetupFTUESpriteDrop(m_WantDurableFTUESprite);
			}
			purchaseContext.Metadata = MonoSingleton<SpriteDropManager>.Instance.AwardedSprite;
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, PurchaseCallback);
		}

		public void OnPressOpenButton()
		{
			if (m_WantDurableFTUESprite || m_WantConsumeableFTUESprite)
			{
				MonoSingleton<SpriteDropManager>.Instance.SetupFTUESpriteDrop(m_WantDurableFTUESprite);
			}
			else if (!HLTime.IsTrustedTime)
			{
				ServerDispatch.EnsureConnectionNotifyUser(null);
				return;
			}
			using (PlayerStateWriter writer = new PlayerStateWriter("SpriteDropOnPressOpenButton"))
			{
				Vendor.RewardContext rewardContext = new Vendor.RewardContext("SpriteDrop");
				rewardContext.Metadata = MonoSingleton<SpriteDropManager>.Instance.AwardedSprite;
				MonoSingleton<Vendor>.Instance.RewardContent(rewardContext, writer, PurchaseCallback, "SpriteDrop");
			}
		}
	}
}
