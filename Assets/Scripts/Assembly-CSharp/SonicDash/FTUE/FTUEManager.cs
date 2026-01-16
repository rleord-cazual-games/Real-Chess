using System;
using System.Collections.Generic;
using System.Diagnostics;
using HLPlugin;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Missions;
using SonicDash.Player;
using SonicDash.Progress;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.FTUE
{
	public class FTUEManager : MonoSingleton<FTUEManager>
	{
		[Flags]
		public enum Phase
		{
			FTUE_Start = 1,
			FTUE_Inbox_First_Prize = 2,
			FTUE_Character_Purchase = 4,
			FTUE_Run_With_Second_Character = 8,
			FTUE_Sprite_Get_First_Drop = 0x10,
			FTUE_Sprite_Equip_First_sprite = 0x20,
			FTUE_Run_With_Sprite = 0x40,
			FTUE_Sprite_Get_Second_Drop = 0x80,
			FTUE_Events = 0x100,
			FTUE_TurboCharger = 0x200,
			Tutorial_Gameplay = 0x100000,
			Tutorial_Knuckles = 0x200000,
			Tutorial_Junction = 0x400000,
			Tutorial_Enerbeam = 0x800000,
			Tutorial_Shadow = 0x1000000,
			Tutorial_Boss = 0x2000000
		}

		[Serializable]
		private class PhaseSequenceStep
		{
			[SerializeField]
			private Phase m_completedPhase = Phase.FTUE_Start;

			[SerializeField]
			[BitMask(typeof(Phase))]
			private int m_phasesToActivate;

			public Phase GetCompletedPhase()
			{
				return m_completedPhase;
			}

			public int GetPhasesToActivate()
			{
				return m_phasesToActivate;
			}
		}

		public const string OnPhaseStart = "OnPhaseStart";

		public const string OnPhaseComplete = "OnPhaseComplete";

		private const string FTUEEventListCount = "FTUEEventListCount";

		private const string FTUEEventListName = "FTUEEvent{0}";

		private const int LowestCharacterCost = 30;

		[SerializeField]
		private PhaseSequenceStep[] m_phaseSequences;

		[SerializeField]
		[BitMask(typeof(Phase))]
		private int m_intialActiveFTUEPhases;

		[SerializeField]
		[BitMask(typeof(Phase))]
		private int m_phasesThatRequireServer;

		[SerializeField]
		private float m_dashMultiplier = 10f;

		[SerializeField]
		private FTUEActionTelemetryEvent m_firstRunDeathTelemetry;

		[SerializeField]
		private FTUEActionTelemetryEvent m_purchase3rdCharacterTelemetry;

		[SerializeField]
		private int m_intialRedRingBalance = 5;

		[SerializeField]
		private int m_initialGoldRingBalance;

		private BitFlags32 m_pendingCompletedPhases = 0;

		private bool m_replayingTutorial;

		public List<string> m_pendingTelemetryEvents = new List<string>();

		public int ActivePhases
		{
			get
			{
				int activeFTUEPhases = PlayerState.Instance.ActiveFTUEPhases;
				if (!ServerDispatch.IsOnline)
				{
					return activeFTUEPhases & ~m_phasesThatRequireServer;
				}
				return activeFTUEPhases & ~m_pendingCompletedPhases.ToInt();
			}
		}

		public bool GameplayTutorialInProgress
		{
			get
			{
				return (IsPhaseActive(Phase.Tutorial_Gameplay) && !IsPhaseComplete(Phase.Tutorial_Gameplay)) || m_replayingTutorial;
			}
		}

		public bool ShowEnerbeamTutorial
		{
			get
			{
				return IsPhaseActive(Phase.Tutorial_Enerbeam) && !IsPhaseComplete(Phase.Tutorial_Enerbeam);
			}
		}

		public bool ShowJunctionTutorial
		{
			get
			{
				return IsPhaseActive(Phase.Tutorial_Junction) && !IsPhaseComplete(Phase.Tutorial_Junction);
			}
		}

		public bool ShowKnucklesTutorial
		{
			get
			{
				return IsPhaseActive(Phase.Tutorial_Knuckles) && !IsPhaseComplete(Phase.Tutorial_Knuckles);
			}
		}

		public bool ShowShadowTutorial
		{
			get
			{
				return IsPhaseActive(Phase.Tutorial_Shadow) && !IsPhaseComplete(Phase.Tutorial_Shadow);
			}
		}

		public bool ShowBossTutorial
		{
			get
			{
				return IsPhaseActive(Phase.Tutorial_Boss) && !IsPhaseComplete(Phase.Tutorial_Boss);
			}
		}

		public bool LeftDisabled { get; set; }

		public bool RightDisabled { get; set; }

		public bool JumpDisabled { get; set; }

		public bool RollDisabled { get; set; }

		protected void Start()
		{
			HLEventDispatch.RegisterInterest("EndRunning", this);
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
			HLEventDispatch.RegisterInterest("OnUnlockCharacter", this);
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("PlayerStateMigrated", this);
			HLEventDispatch.RegisterInterest("TeamSwapCharacterSelected", this);
			HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
			HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
		}

		private void Update()
		{
			if (!(MonoSingleton<GameFlow>.Instance != null) || MonoSingleton<GameFlow>.Instance.RunInProgress || PlayerState.Instance == null || !IsPhaseActive(Phase.FTUE_Inbox_First_Prize) || PlayerState.Instance.LocalInboxItems.Count != 0)
			{
				return;
			}
			using (PlayerStateWriter writer = new PlayerStateWriter("FTUE Inbox Safety Check "))
			{
				Mission fTUEMission = MonoSingleton<MissionManager>.Instance.GetFTUEMission(0);
				if (fTUEMission != null)
				{
					fTUEMission.AwardReward(writer);
				}
			}
		}

		public void CompletePhase(Phase phase, bool force = false)
		{
			if (!IsPhaseActive(phase) && !force)
			{
				return;
			}
			if (MonoSingleton<GameFlow>.Instance.RunInProgress)
			{
				m_pendingCompletedPhases.set((int)phase, true);
			}
			else
			{
				using (PlayerStateWriter writer = new PlayerStateWriter("Completing FTUE stage"))
				{
					CompletePhaseImmediately(phase, writer);
				}
			}
			TrackingEvent.Send("af_tutorial_completion", new Dictionary<string, string> { 
			{
				"af_content_id",
				phase.ToString().ToLowerInvariant()
			} });
		}

		public void CompletePhaseImmediately(Phase phase, PlayerStateWriter writer)
		{
			BitFlags32 activePhases = PlayerState.Instance.ActiveFTUEPhases;
			BitFlags32 bitFlags = PlayerState.Instance.CompletedFTUEPhases;
			activePhases.set((int)phase, false);
			bitFlags.set((int)phase, true);
			bool flag = false;
			for (int i = 0; i < m_phaseSequences.Length; i++)
			{
				if ((m_phaseSequences[i].GetCompletedPhase() & phase) != 0)
				{
					activePhases.set(m_phaseSequences[i].GetPhasesToActivate(), true);
					flag = true;
					activePhases = activePhases.ToInt() & ~PlayerState.Instance.CompletedFTUEPhases;
				}
			}
			writer.PlayerState.SetCompletedFTUEPhases(bitFlags.ToInt());
			writer.PlayerState.SetActiveFTUEPhases(activePhases.ToInt());
			FTUEHackSafetyNet(writer, activePhases);
			HLEventDispatch.GenerateEvent("OnPhaseComplete");
			if (flag)
			{
				HLEventDispatch.GenerateEvent("OnPhaseStart");
			}
		}

		public void ActivatePhases(int mask, PlayerStateWriter writer)
		{
			BitFlags32 activePhases = PlayerState.Instance.ActiveFTUEPhases;
			activePhases.set(mask, true);
			writer.PlayerState.SetActiveFTUEPhases(activePhases.ToInt());
			FTUEHackSafetyNet(writer, activePhases);
			HLEventDispatch.GenerateEvent("OnPhaseStart");
		}

		public void FTUEHackSafetyNet(PlayerStateWriter writer, BitFlags32 activePhases)
		{
			if (activePhases.isSet(4) && PlayerState.Instance.RedStarRings < 30)
			{
				writer.PlayerState.AddFreeRedStarRings(30 - PlayerState.Instance.RedStarRings);
			}
		}

		public bool IsAnyPhaseActive(Phase phases)
		{
			return ((BitFlags32)ActivePhases).isAnySet((int)phases);
		}

		public bool IsPhaseActive(Phase phase)
		{
			return ((BitFlags32)ActivePhases).isSet((int)phase);
		}

		public bool ActivatePhase(PlayerStateWriter writer, Phase phase)
		{
			if (IsPhaseActive(phase))
			{
				return false;
			}
			if (IsPhaseComplete(phase))
			{
				return false;
			}
			BitFlags32 bitFlags = ActivePhases;
			bitFlags.set((int)phase, true);
			writer.PlayerState.SetActiveFTUEPhases(bitFlags.ToInt());
			HLEventDispatch.GenerateEvent("OnPhaseStart");
			return true;
		}

		public bool ActivatePhase(NonCriticalPlayerStateWriter writer, Phase phase)
		{
			if (IsPhaseActive(phase))
			{
				return false;
			}
			if (IsPhaseComplete(phase))
			{
				return false;
			}
			BitFlags32 bitFlags = ActivePhases;
			bitFlags.set((int)phase, true);
			writer.PlayerState.SetActiveFTUEPhases(bitFlags.ToInt());
			HLEventDispatch.GenerateEvent("OnPhaseStart");
			return true;
		}

		public bool IsAnyPhaseComplete(Phase phases)
		{
			return ((BitFlags32)PlayerState.Instance.CompletedFTUEPhases).isAnySet((int)phases) || m_pendingCompletedPhases.isAnySet((int)phases);
		}

		public bool IsPhaseComplete(Phase phase)
		{
			return ((BitFlags32)PlayerState.Instance.CompletedFTUEPhases).isSet((int)phase) || m_pendingCompletedPhases.isSet((int)phase);
		}

		public bool IsFTUEActive()
		{
			return !IsPhaseComplete(Phase.FTUE_Run_With_Sprite);
		}

		public bool IsEventFTUEComplete()
		{
			return IsPhaseComplete(Phase.FTUE_Events);
		}

		[Conditional("DEBUG_FTUE")]
		public static void Log(object message)
		{
		}

		public bool GetIsReplayingTutorial()
		{
			return m_replayingTutorial;
		}

		public void TutorialCompletedThisRun()
		{
			m_replayingTutorial = false;
			if (IsPhaseActive(Phase.Tutorial_Gameplay))
			{
				CompletePhase(Phase.Tutorial_Gameplay);
			}
		}

		public float GetDashMultiplier()
		{
			return m_dashMultiplier;
		}

		public void ResetFTUETutorials()
		{
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("ResettingFTUETutorials"))
			{
				playerStateWriter.PlayerState.SetActiveFTUEPhases(m_intialActiveFTUEPhases);
				playerStateWriter.PlayerState.SetCompletedFTUEPhases(0);
				MonoSingleton<CharacterLoader>.Instance.SetupFTUETeam();
				MonoSingleton<MissionManager>.Instance.SetFTUEMission(0, playerStateWriter);
				MonoSingleton<CharacterUnLocks>.Instance.ResetCharacterUnlocks(playerStateWriter);
			}
			HLEventDispatch.GenerateEvent("OnPhaseComplete");
			HLEventDispatch.GenerateEvent("OnPhaseStart");
		}

		public void ReplayTutorial()
		{
			m_replayingTutorial = true;
		}

		public void SkipFTUETutorials()
		{
			LeftDisabled = false;
			RightDisabled = false;
			JumpDisabled = false;
			RollDisabled = false;
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("skipping tutorials"))
			{
				playerStateWriter.PlayerState.SetActiveFTUEPhases(0);
				playerStateWriter.PlayerState.SetCompletedFTUEPhases(-1);
				MonoSingleton<MissionManager>.Instance.SetFTUEMission(-1, playerStateWriter);
			}
			HLEventDispatch.GenerateEvent("OnPhaseComplete");
			HLEventDispatch.GenerateEvent("OnPhaseStart");
		}

		public void StartTurboChargerFTUE()
		{
			using (NonCriticalPlayerStateWriter writer = new NonCriticalPlayerStateWriter())
			{
				ActivatePhase(writer, Phase.FTUE_TurboCharger);
			}
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			writer.PlayerState.SetActiveFTUEPhases(m_intialActiveFTUEPhases);
			writer.PlayerState.SetCompletedFTUEPhases(0);
			writer.PlayerState.AddFreeRedStarRings(m_intialRedRingBalance);
			writer.PlayerState.AddRings(m_initialGoldRingBalance);
			m_pendingCompletedPhases = 0;
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			HLEventDispatch.GenerateEvent("OnPhaseComplete");
			HLEventDispatch.GenerateEvent("OnPhaseStart");
			ClearPendingTelemetryEvents();
			int intialActiveFTUEPhases = m_intialActiveFTUEPhases;
			int completedFTUEPhases = state.CompletedFTUEPhases;
			int activeFTUEPhases = state.ActiveFTUEPhases;
			intialActiveFTUEPhases &= ~completedFTUEPhases;
			intialActiveFTUEPhases &= ~activeFTUEPhases;
			if (intialActiveFTUEPhases != 0)
			{
				using (PlayerStateWriter writer = new PlayerStateWriter("FTUE activate new phases"))
				{
					ActivatePhases(intialActiveFTUEPhases, writer);
				}
			}
			if (!IsPhaseActive(Phase.FTUE_Events) && !IsPhaseComplete(Phase.FTUE_Events))
			{
				int num = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(state.ProgressLadderAnimatedXPAmount) + 1;
				if (num >= MonoSingleton<FeatureUnlockManager>.Instance.GetFeatureUnlockLevelByName("Events"))
				{
					using (PlayerStateWriter writer2 = new PlayerStateWriter("FTUE Locked Events Fix"))
					{
						ActivatePhases(256, writer2);
					}
				}
			}
			if (!IsPhaseActive(Phase.FTUE_Sprite_Get_First_Drop) && !IsPhaseComplete(Phase.FTUE_Sprite_Get_First_Drop))
			{
				int num2 = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(state.ProgressLadderAnimatedXPAmount) + 1;
				if (num2 >= MonoSingleton<FeatureUnlockManager>.Instance.GetFeatureUnlockLevelByName("Sprites"))
				{
					using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("FTUE Locked Sprites Fix"))
					{
						BitFlags32 bitFlags = PlayerState.Instance.CompletedFTUEPhases;
						bitFlags.set(16, true);
						bitFlags.set(32, true);
						bitFlags.set(64, true);
						bitFlags.set(128, true);
						playerStateWriter.PlayerState.SetCompletedFTUEPhases(bitFlags.ToInt());
					}
				}
			}
			if (IsPhaseActive(Phase.FTUE_Character_Purchase) && PlayerState.Instance.RedStarRings < 30)
			{
				using (PlayerStateWriter playerStateWriter2 = new PlayerStateWriter("FTUE Not enough money check"))
				{
					playerStateWriter2.PlayerState.AddFreeRedStarRings(30 - PlayerState.Instance.RedStarRings);
				}
			}
		}

		public void CompleteEnerbeamTutorial()
		{
			CompletePhase(Phase.Tutorial_Enerbeam);
		}

		public void CompleteKnucklesTutorial()
		{
			CompletePhase(Phase.Tutorial_Knuckles);
		}

		public void CompleteShadowTutorial()
		{
			CompletePhase(Phase.Tutorial_Shadow);
		}

		public void CompleteBossTutorial()
		{
			CompletePhase(Phase.Tutorial_Boss);
		}

		public void DebugResetPhases(int phases)
		{
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Debug Reset FTUE Phases"))
			{
				ActivatePhases(phases, playerStateWriter);
				playerStateWriter.PlayerState.SetCompletedFTUEPhases(PlayerState.Instance.CompletedFTUEPhases & ~phases);
			}
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			TimeScaler.Game = 1f;
			LeftDisabled = false;
			RightDisabled = false;
			JumpDisabled = false;
			RollDisabled = false;
			if (m_pendingCompletedPhases.ToInt() != 0)
			{
				for (int i = 0; i < 32; i++)
				{
					if (m_pendingCompletedPhases.isSet(1 << i))
					{
						CompletePhaseImmediately((Phase)(1 << i), writer);
					}
				}
			}
			m_pendingCompletedPhases = 0;
		}

		private void Event_StartRunning()
		{
			if (GameplayTutorialInProgress)
			{
				JumpDisabled = true;
				RollDisabled = true;
				LeftDisabled = true;
				RightDisabled = true;
			}
			m_pendingCompletedPhases = 0;
		}

		private void Event_TeamSwapCharacterSelected()
		{
			CompletePhase(Phase.Tutorial_Junction);
		}

		public void FirstRunTelemetry()
		{
			if (MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile) == 1 && m_firstRunDeathTelemetry != null)
			{
				m_firstRunDeathTelemetry.TriggerFTUEActionTelemetryEvent();
			}
		}

		private void Event_OnUnlockCharacter(PlayerStateWriter writer)
		{
			long stat = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.CharactersUnlocked_TotalProfile);
			if (stat == 2 && m_purchase3rdCharacterTelemetry != null)
			{
				m_purchase3rdCharacterTelemetry.TriggerFTUEActionTelemetryEvent();
			}
		}

		private void CompleteFTUE(PlayerStateWriter writer)
		{
			writer.PlayerState.SetActiveFTUEPhases(0);
			writer.PlayerState.SetCompletedFTUEPhases(5243391);
		}

		private void Event_PlayerStateMigrated(PlayerStateWriter writer, PlayerState migrationState, int newVersion)
		{
			if (newVersion == 6 && migrationState.ProfileAPIVersion == 5 && migrationState.FTUEMission >= 2)
			{
				BitFlags32 bitFlags = migrationState.ActiveFTUEPhases;
				BitFlags32 bitFlags2 = migrationState.CompletedFTUEPhases;
				bitFlags.set(2, false);
				bitFlags.set(8, false);
				bitFlags.set(4, false);
				bitFlags2.set(2, true);
				bitFlags2.set(8, true);
				bitFlags2.set(4, true);
				writer.PlayerState.SetActiveFTUEPhases(bitFlags.ToInt());
				writer.PlayerState.SetCompletedFTUEPhases(bitFlags2.ToInt());
			}
			if (newVersion == 4 && migrationState.ProfileAPIVersion == 3)
			{
				writer.PlayerState.SetActiveFTUEPhases(PlayerState.Instance.ActiveFTUEPhases & -3585);
				if ((PlayerState.Instance.ActiveFTUEPhases & 0x40) != 0)
				{
					writer.PlayerState.SetActiveFTUEPhases((PlayerState.Instance.ActiveFTUEPhases & -65) | 0x80);
				}
			}
			if (newVersion != 3 || migrationState.ProfileAPIVersion != 2)
			{
				return;
			}
			bool flag = Convert.ToBoolean(migrationState.GameplayTutorialComplete);
			bool knucklesTutorialComplete = migrationState.KnucklesTutorialComplete;
			bool flag2 = Convert.ToBoolean(migrationState.EnerbeamTutorialComplete);
			if (migrationState.FTUEState.ContainsKey("FTUE_Final"))
			{
				CompleteFTUE(writer);
				return;
			}
			writer.PlayerState.SetActiveFTUEPhases(m_intialActiveFTUEPhases);
			writer.PlayerState.SetCompletedFTUEPhases(0);
			if (!flag || migrationState.FTUEMission <= 0)
			{
				return;
			}
			CompletePhaseImmediately(Phase.FTUE_Start, writer);
			CompletePhaseImmediately(Phase.Tutorial_Gameplay, writer);
			if (migrationState.FTUEMission == 1)
			{
				int num = ~(1 << CharacterDefines.GetCharacterID(CharacterDefines.Type.Sonic));
				if ((migrationState.CharacterUnlocks & num) != 0)
				{
					CompletePhaseImmediately(Phase.FTUE_Inbox_First_Prize, writer);
					CompletePhaseImmediately(Phase.FTUE_Character_Purchase, writer);
				}
				else if (migrationState.RedStarRings >= 30)
				{
					CompletePhaseImmediately(Phase.FTUE_Inbox_First_Prize, writer);
				}
				return;
			}
			CompletePhaseImmediately(Phase.FTUE_Inbox_First_Prize, writer);
			CompletePhaseImmediately(Phase.FTUE_Character_Purchase, writer);
			CompletePhaseImmediately(Phase.FTUE_Run_With_Second_Character, writer);
			CompletePhaseImmediately(Phase.Tutorial_Junction, writer);
			if (migrationState.FTUEMission == 2)
			{
				if (migrationState.SpriteInventoryState.Count <= 0)
				{
					return;
				}
				CompletePhaseImmediately(Phase.FTUE_Sprite_Get_First_Drop, writer);
				int num2 = 0;
				for (int i = 0; i < 3; i++)
				{
					if (migrationState.SpriteSlots[i] != -1)
					{
						num2++;
					}
				}
				if (num2 > 0)
				{
					CompletePhaseImmediately(Phase.FTUE_Sprite_Equip_First_sprite, writer);
				}
			}
			else
			{
				CompletePhaseImmediately(Phase.FTUE_Sprite_Get_First_Drop, writer);
				CompletePhaseImmediately(Phase.FTUE_Sprite_Equip_First_sprite, writer);
				CompletePhaseImmediately(Phase.FTUE_Run_With_Sprite, writer);
				if (knucklesTutorialComplete)
				{
					CompletePhaseImmediately(Phase.Tutorial_Knuckles, writer);
				}
				if (flag2)
				{
					CompletePhaseImmediately(Phase.Tutorial_Enerbeam, writer);
				}
			}
		}

		public void LogFTUITelemetryEvent(string stepid)
		{
			if (!m_pendingTelemetryEvents.Contains(stepid))
			{
				m_pendingTelemetryEvents.Add(stepid);
			}
		}

		public bool HasTelemetryEventBeenSent(string stepid)
		{
			if (PlayerState.Instance.FTUEActionsTriggered.Contains(stepid))
			{
				return true;
			}
			return m_pendingTelemetryEvents.Contains(stepid);
		}

		public void PostTelemetryEvents(PlayerStateWriter writer)
		{
			for (int i = 0; i < m_pendingTelemetryEvents.Count; i++)
			{
				writer.PlayerState.LogFTUEActionTriggered(m_pendingTelemetryEvents[i]);
			}
			ClearPendingTelemetryEvents();
		}

		public void ClearPendingTelemetryEvents()
		{
			m_pendingTelemetryEvents.Clear();
		}

		private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
		{
			propertyList.AddProperty("FTUEEventListCount", m_pendingTelemetryEvents.Count);
			for (int i = 0; i < m_pendingTelemetryEvents.Count; i++)
			{
				string propertyName = string.Format("FTUEEvent{0}", i.ToString());
				propertyList.AddProperty(propertyName, m_pendingTelemetryEvents[i]);
			}
		}

		private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
		{
			m_pendingTelemetryEvents.Clear();
			if (propertyList.PropertyValid("FTUEEventListCount"))
			{
				int num = propertyList.AsInt("FTUEEventListCount");
				for (int i = 0; i < num; i++)
				{
					string propertyName = string.Format("FTUEEvent{0}", i.ToString());
					m_pendingTelemetryEvents.Add(propertyList.AsString(propertyName));
				}
			}
		}
	}
}
