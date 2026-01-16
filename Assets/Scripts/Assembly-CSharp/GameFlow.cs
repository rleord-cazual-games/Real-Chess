using System.Collections;
using System.Collections.Generic;
using HLPlugin;
using Hardlight;
using Hardlight.Localisation;
using SonicDash;
using SonicDash.Analytics;
using SonicDash.Boss;
using SonicDash.Constants;
using SonicDash.Events;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.Missions;
using SonicDash.Player;
using SonicDash.Sprites;
using SonicDash.Templates;
using SonicDash.Track;
using SonicDash.UI;
using SonicDash.Utils;
using UnityEngine;

public class GameFlow : MonoSingleton<GameFlow>
{
	private bool m_waitingForSwipeIn;

	private bool m_noInternetDetected;

	private bool m_forceQuit;

	public bool RunIniting { get; private set; }

	public bool RunInProgress { get; private set; }

	public bool HasQuitFromRun { get; private set; }

	public void GameStartSelected(RunType type, SonicDash.Events.Event currentEvent = null)
	{
		StartCoroutine(RequestRun(type, currentEvent));
	}

	private void Start()
	{
		HLEventDispatch.RegisterInterest("EndRunning", this);
		HasQuitFromRun = false;
	}

	public void OnGameSwipeComplete()
	{
		m_waitingForSwipeIn = false;
	}

	public void OnGameSwipeRemoved()
	{
	}

	private IEnumerator RequestRun(RunType type, SonicDash.Events.Event currentEvent = null)
	{
		RunIniting = true;
		MenuSystem.Instance.CurrentPage.SetInteractable(false);
		m_waitingForSwipeIn = true;
		OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.game_swipe);
		while (m_waitingForSwipeIn)
		{
			yield return null;
		}
		MenuSystem.Instance.CloseAllPages();
		OverlaySystem.Instance.LoadInGameOverlays(currentEvent);
		bool useStandardTemplates = true;
		int zonesListIndex = 0;
		string[] zonesListToUse = TrackResourcesManager.s_normalZones;
		if (currentEvent != null)
		{
			TrackResourcesManager.Instance.ClearOverrideSpeedDescriptor();
			if (currentEvent.Def.SpecialZones != null && currentEvent.Def.SpecialZones != string.Empty)
			{
				TrackResourcesManager.s_specialZones = currentEvent.Def.SpecialZones.Replace(" ", string.Empty).Split(',');
				zonesListToUse = TrackResourcesManager.s_specialZones;
				zonesListIndex = 0;
			}
			if (currentEvent.Def.HasSpecialLineUp)
			{
				MonoSingleton<CharacterLoader>.Instance.SetSpecialCharacterLineUp(currentEvent.Def.SpecialLineUp);
			}
			else
			{
				MonoSingleton<CharacterLoader>.Instance.SetRegularCharacterLineUp();
			}
			useStandardTemplates = !TrackGeneratorTemplates.TryLoadTrackTemplatesIntoGenerator(currentEvent.Def.Track, TracksManager.Instance.GetTrackGenerator(Track.Type.Main));
			if (currentEvent.Def.SpecialBoss != null && currentEvent.Def.SpecialBoss != string.Empty)
			{
				yield return StartCoroutine(MonoSingleton<BossLoader>.WaitOnInstance());
				yield return StartCoroutine(MonoSingleton<BossLoader>.Instance.LoadBoss(false));
				useStandardTemplates = !TrackGeneratorTemplates.TryLoadTrackTemplatesIntoGenerator(TemplateGroups.Group.Boss, TracksManager.Instance.GetTrackGenerator(Track.Type.Main));
				SpeedDescriptor speedDescriptor = MonoSingleton<BossLoader>.Instance.CurrentBoss.GetSpeedDescriptor();
				if (speedDescriptor != null)
				{
					TrackResourcesManager.Instance.OverrideSpeedDescriptor(speedDescriptor);
				}
			}
		}
		TracksManager.Instance.ResetTrack(zonesListIndex, zonesListToUse, useStandardTemplates);
		EditorLoader eLoader = Object.FindObjectOfType<EditorLoader>();
		if (eLoader != null && eLoader.m_forceBoss)
		{
			yield return StartCoroutine(MonoSingleton<BossLoader>.WaitOnInstance());
			yield return StartCoroutine(MonoSingleton<BossLoader>.Instance.LoadBoss(false));
			SpeedDescriptor speedDescriptor2 = MonoSingleton<BossLoader>.Instance.CurrentBoss.GetSpeedDescriptor();
			if (speedDescriptor2 != null)
			{
				TrackResourcesManager.Instance.OverrideSpeedDescriptor(speedDescriptor2);
			}
		}
		yield return new WaitForSeconds(1f);
		yield return StartCoroutine(RequestRunLoading(type));
		HLEventDispatch.GenerateEvent("StartRunning");
		RunInProgress = true;
		RunIniting = false;
		Ads.LoadInterstitial();
		OverlaySystem.Instance.HidePage(OverlayPageIdentifier.game_swipe);
	}

	private IEnumerator RequestRunLoading(RunType type)
	{
		while (!TrackResourcesManager.IsLoaded)
		{
			yield return null;
		}
		while (!TracksManager.Instance.IsReadyForRun)
		{
			yield return null;
		}
		MonoSingleton<CharacterLoader>.Instance.SetupDefault();
		MonoSingleton<CharacterLoader>.Instance.PerformCharacterLoading();
		yield return StartCoroutine(MonoSingleton<SpriteLoader>.Instance.PerformSpriteLoading());
		Resources.UnloadUnusedAssets();
		HasQuitFromRun = false;
		if (type == RunType.FreeRun || type == RunType.Mission)
		{
			MonoSingleton<MissionManager>.Instance.StartMissions();
		}
		Telemetry.SetRunType(type);
	}

	private IEnumerator OpenResults(float delay)
	{
		if (delay >= 0f)
		{
			yield return StartCoroutine(Utilities.WaitForRealSeconds(delay));
		}
		if (DialogSystem.Instance.CurrentPage != null && DialogSystem.Instance.CurrentPage.Identifier == DialogPageIdentifier.revive.ToString())
		{
			DialogSystem.Instance.CloseCurrentPage();
		}
		while (!DialogSystem.Instance.Empty)
		{
			yield return null;
		}
		m_noInternetDetected = false;
		if (MonoSingleton<EventsController>.Instance.EventRunEnded != null)
		{
			CheckForNoInternet();
		}
		while (m_noInternetDetected || !DialogSystem.Instance.Empty)
		{
			yield return null;
		}
		MenuSystem.Instance.MoveToPage(MenuPageIdentifier.results, true);
		yield return StartCoroutine(MonoSingleton<SpriteLoader>.Instance.PerformSpriteUnloading());
	}

	private void CheckForNoInternet()
	{
		if (!ServerDispatch.IsServerContactable())
		{
			m_noInternetDetected = true;
			StartCoroutine(ShowNoInternetDialog());
		}
	}

	private IEnumerator ShowNoInternetDialog()
	{
		yield return StartCoroutine(Utilities.WaitForRealSeconds(0.5f));
		while (!DialogSystem.Instance.Empty)
		{
			yield return null;
		}
		DialogGeneralInformationHelper.OpenDialogGeneralInformation(new DialogGeneralInformation.DisplayProperties
		{
			m_confirmationCallback = CheckForNoInternet,
			m_titleID = LanguageStringIdentifier.NO_INTERNET_TITLE,
			m_informationLabelID = LanguageStringIdentifier.NO_INTERNET_END_RUN,
			m_negativeButtonLabelID = LanguageStringIdentifier.ACTION_SKIP,
			m_positiveButtonLabelID = LanguageStringIdentifier.LABEL_FTUE_TRY_AGAIN,
			m_negativeButtonEnabled = true,
			m_closeButtonEnabled = true
		});
		m_noInternetDetected = false;
	}

	private void Event_EndRunning(PlayerStateWriter writer, string reason)
	{
		if (MonoSingleton<PauseSystem>.Instance.IsPaused)
		{
			HasQuitFromRun = true;
		}
		MonoSingleton<MissionManager>.Instance.EndMissions(writer);
		if (MonoSingleton<BossLoader>.Instance.IsBossLoaded())
		{
			MonoSingleton<BossLoader>.Instance.UnLoadBoss();
		}
		Telemetry.A4_EndRun(reason);
		Telemetry.A7_RunStageEnd(true);
		SendAppsflyerEvent(reason);
		if (!m_forceQuit)
		{
			StartCoroutine(OpenResults(0.25f));
		}
		else
		{
			MenuSystem.Instance.MoveToPage(MenuPageIdentifier.splash);
			DialogSystem.Instance.CloseAllPages();
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingameHUD);
		}
		RunInProgress = false;
		m_forceQuit = false;
	}

	private void SendAppsflyerEvent(string endState)
	{
		long stat = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeCharacterAbilityRevive_Run);
		stat += MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeSpriteRevive_Run);
		stat += MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeVIPRevive_Run);
		stat += MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeVideoRevive_Run);
		string value = string.Empty;
		string text = string.Empty;
		if (Telemetry.GetRunType() == RunType.Event)
		{
			SonicDash.Events.Event runEvent = Telemetry.GetRunEvent();
			value = runEvent.EventId.ToString();
			text = ((runEvent.LatestReward == null) ? string.Empty : runEvent.LatestReward);
		}
		SpriteInstance spriteInSlot = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(0);
		SpriteInstance spriteInSlot2 = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(1);
		SpriteInstance spriteInSlot3 = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(2);
		string text2 = ((spriteInSlot == null) ? string.Empty : spriteInSlot.Parent.Name);
		string value2 = ((spriteInSlot == null) ? string.Empty : (spriteInSlot.GetAbstractLevel() + 1).ToString());
		string text3 = ((spriteInSlot2 == null) ? string.Empty : spriteInSlot2.Parent.Name);
		string value3 = ((spriteInSlot2 == null) ? string.Empty : (spriteInSlot2.GetAbstractLevel() + 1).ToString());
		string text4 = ((spriteInSlot3 == null) ? string.Empty : spriteInSlot3.Parent.Name);
		string value4 = ((spriteInSlot3 == null) ? string.Empty : (spriteInSlot3.GetAbstractLevel() + 1).ToString());
		CharacterDefines.Type characterType = MonoSingleton<Team>.Instance.GetCharacterType(0);
		CharacterDefines.Type characterType2 = MonoSingleton<Team>.Instance.GetCharacterType(1);
		CharacterDefines.Type characterType3 = MonoSingleton<Team>.Instance.GetCharacterType(2);
		string text5 = ((characterType != CharacterDefines.Type.None) ? characterType.ToString() : string.Empty);
		string text6 = ((characterType2 != CharacterDefines.Type.None) ? characterType2.ToString() : string.Empty);
		string text7 = ((characterType3 != CharacterDefines.Type.None) ? characterType3.ToString() : string.Empty);
		string value5 = (PlayerState.Instance.GetCharacterState(characterType).UpgradableLevel + 1).ToString();
		string value6 = ((characterType2 != CharacterDefines.Type.None) ? (PlayerState.Instance.GetCharacterState(characterType2).UpgradableLevel + 1).ToString() : string.Empty);
		string value7 = ((characterType3 != CharacterDefines.Type.None) ? (PlayerState.Instance.GetCharacterState(characterType3).UpgradableLevel + 1).ToString() : string.Empty);
		TrackingEvent.Send("sd_pve_runend", new Dictionary<string, string>
		{
			{
				"characterID",
				text5.ToLowerInvariant()
			},
			{ "characterLevel", value5 },
			{
				"character2ID",
				text6.ToLowerInvariant()
			},
			{ "character2Level", value6 },
			{
				"character3ID",
				text7.ToLowerInvariant()
			},
			{ "character3Level", value7 },
			{
				"endState",
				endState.ToLowerInvariant()
			},
			{
				"bestScore",
				PlayerState.Instance.BestScore.ToString()
			},
			{
				"enemyKillCount",
				MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.EnemiesDestroyed_Run).ToString()
			},
			{
				"runStatsDistance",
				MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.DistanceRun_Run).ToString()
			},
			{
				"runStatsDuration",
				((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_Run) / 1000f).ToString()
			},
			{
				"goldRingsCollected",
				MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsCollected_Run).ToString()
			},
			{
				"goldRingsBanked",
				MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBanked_Run).ToString()
			},
			{
				"redRingsCollected",
				MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_Run).ToString()
			},
			{
				"pickupsCollected",
				MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CollectedPowerup_Run).ToString()
			},
			{
				"highestMultiplier",
				MonoSingleton<Combo>.Instance.MaxComboAmountThisRun.ToString()
			},
			{
				"revivesFree",
				stat.ToString()
			},
			{
				"revivesPaidCount",
				MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.PaidRevive_Run).ToString()
			},
			{
				"revivesRedRingsSpent",
				MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRSpentReviving_Run).ToString()
			},
			{ "eventID", value },
			{
				"eventRewardsRewardID",
				text.ToLowerInvariant()
			},
			{
				"spritesUsedSpriteID",
				text2.ToLowerInvariant()
			},
			{ "spritesUsedSpriteLevel", value2 },
			{
				"spritesUsedSprite2ID",
				text3.ToLowerInvariant()
			},
			{ "spritesUsedSprite2Level", value3 },
			{
				"spritesUsedSprite3ID",
				text4.ToLowerInvariant()
			},
			{ "spritesUsedSprite3Level", value4 }
		});
	}
}
