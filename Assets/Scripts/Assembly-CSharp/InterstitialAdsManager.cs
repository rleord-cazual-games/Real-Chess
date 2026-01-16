using System;
using System.Collections.Generic;
using Hardlight;
using Hardlight.Localisation;
using SonicDash;
using SonicDash.AgeRangeLimit;
using SonicDash.FTUE;
using SonicDash.Gameplay;
using SonicDash.Player;
using SonicDash.UI;
using SonicDash.UI.Content;
using SonicDash.Vip;
using UnityEngine;

[RequireComponent(typeof(ABTesting))]
public class InterstitialAdsManager : MonoSingleton<InterstitialAdsManager>
{
	[Serializable]
	public class DialogsWithAds
	{
		[SerializeField]
		public string m_dialogID = string.Empty;

		[SerializeField]
		public string m_menuPage = string.Empty;

		public DialogsWithAds(string id, string page)
		{
			m_dialogID = id;
			m_menuPage = page;
		}
	}

	[SerializeField]
	public List<DialogsWithAds> m_dialogsWithAds;

	[SerializeField]
	[Tooltip("DEPRECATED")]
	private int m_runNumberBeforeFirstAd = 2;

	[SerializeField]
	[Tooltip("DEPRECATED")]
	private int m_runsSessionBeforeFirstAd = 1;

	[SerializeField]
	[Tooltip("DEPRECATED")]
	private int m_visitsBetweenAds;

	[SerializeField]
	[Tooltip("DEPRECATED")]
	private int m_runsBetweenAds;

	[SerializeField]
	private FTUEManager.Phase m_earliestNotificationPromptStage = FTUEManager.Phase.FTUE_Run_With_Second_Character;

	[SerializeField]
	private FTUEManager.Phase m_earliestRateMePromptStage = FTUEManager.Phase.FTUE_Events;

	protected override void Awake()
	{
		base.Awake();
		m_dialogsWithAds = new List<DialogsWithAds>();
	}

	public void RegisterForAds(string dialogId, string pageId)
	{
		bool flag = true;
		for (int i = 0; i < m_dialogsWithAds.Count; i++)
		{
			if (m_dialogsWithAds[i].m_menuPage == pageId && m_dialogsWithAds[i].m_dialogID != dialogId && pageId != "None")
			{
				flag = false;
			}
		}
		if (flag)
		{
			m_dialogsWithAds.Add(new DialogsWithAds(dialogId, pageId));
		}
	}

	public void RequestAd()
	{
		if (!Ads.InterstitialsShowing)
		{
			TryToTriggerInterstitialAd();
		}
	}

	public void TryShowDialogs()
	{
		if (!TryToTriggerTurboChargePopup() && !TryToTriggerStorePricesMigrationDialog() && !MonoSingleton<DailyLoginBonusManager>.Instance.TryShowDailyLoginBonusScreen() && !TryToTriggerNotificationPrompt() && !TryToTriggerRateMeApp() && !InterstitialTriggerController.TryToShowDialog(string.Empty) && !MonoSingleton<DailyVipUpsellManager>.Instance.TryShowVipUpsell())
		{
		}
	}

	public void RequestAdFromEventsPage()
	{
		if (!Ads.InterstitialsShowing && !TryToTriggerNotificationPrompt() && !TryToTriggerRateMeApp() && !TryToTriggerInterstitialAd())
		{
		}
	}

	public bool TryToTriggerRateMeApp()
	{
		if (!MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(m_earliestRateMePromptStage))
		{
			return false;
		}
		if (XPProgressManager.LevelUpShownSinceLastRun)
		{
			return false;
		}
		return MonoSingleton<RateUs>.Instance.TryShowRateUsDialog();
	}

	public bool TryToTriggerNotificationPrompt()
	{
		if (!MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(m_earliestNotificationPromptStage))
		{
			return false;
		}
		if (XPProgressManager.LevelUpShownSinceLastRun)
		{
			return false;
		}
		if (MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Notifications))
		{
			return false;
		}
		if (MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_Session) == 0)
		{
			return false;
		}
		return MonoSingleton<NotificationManager>.Instance.TryEnableNotificationScheduling();
	}

	public bool TryToTriggerInterstitialAd()
	{
		if (Vendor.HasRealMoneyPurchaseBeenMadeThisSession)
		{
			return false;
		}
		if (!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.Ads))
		{
			return false;
		}
		Ads.ShowInterstitial();
		return true;
	}

	private bool TryToTriggerTurboChargePopup()
	{
		if (!MonoSingleton<TurboCharger>.Instance.IsTurboChargerPermittedForThisUser())
		{
			return false;
		}
		if (!MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(FTUEManager.Phase.FTUE_Events))
		{
			return false;
		}
		if (MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(FTUEManager.Phase.FTUE_TurboCharger))
		{
			return false;
		}
		if (!MonoSingleton<TurboCharger>.Instance.IsTurboChargeAdReadyForThisUser())
		{
			return false;
		}
		MonoSingleton<FTUEManager>.Instance.StartTurboChargerFTUE();
		return true;
	}

	private bool TryToTriggerStorePricesMigrationDialog()
	{
		if (PlayerState.Instance.ShowStorePricesMigrationDialog)
		{
			DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
			displayProperties.m_confirmationCallback = OnStorePricesMigrationDialogClosed;
			displayProperties.m_titleID = LanguageStringIdentifier.DIALOG_STORE_UPDATE_TITLE;
			displayProperties.m_informationLabelID = LanguageStringIdentifier.DIALOG_STORE_UPDATE_BODY;
			displayProperties.m_confirmationLabelID = LanguageStringIdentifier.None;
			displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
			displayProperties.m_negativeButtonEnabled = false;
			displayProperties.m_closeButtonEnabled = false;
			DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties);
			return true;
		}
		return false;
	}

	private void OnStorePricesMigrationDialogClosed()
	{
		using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("ShowStorePricesMigrationDialog"))
		{
			playerStateWriter.PlayerState.SetShowStorePricesMigrationDialog(false);
		}
	}
}
