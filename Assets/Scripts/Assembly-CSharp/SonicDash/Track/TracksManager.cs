using System;
using System.Collections;
using System.Collections.Generic;
using SonicDash.Boss;
using SonicDash.Constants;
using SonicDash.FTUE;
using SonicDash.Gameplay;
using SonicDash.Objects;
using SonicDash.Player;
using SonicDash.Templates;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Track
{
	public class TracksManager : MonoBehaviour
	{
		public const int NoSegment = -1;

		public static int MaxDifficultyLevel = 10;

		public bool m_debugAutoRunResetDiffAndAutoSelectChar;

		[SerializeField]
		private float m_minTimeBeforeJuntcions;

		[SerializeField]
		private float m_maxTimeBeforeJuntcions;

		[SerializeField]
		private int m_maxJunctionsBeforeForceChangeZone;

		[SerializeField]
		private float m_minTimeBeforeGroundRails;

		[SerializeField]
		private float m_maxTimeBeforeGroundRails;

		[SerializeField]
		private TemplateSection m_tunnelSection;

		[SerializeField]
		private TemplateSection m_startSection;

		[SerializeField]
		private TemplateSection m_FTUESection;

		[SerializeField]
		private TemplateSection m_junctionFTUESection;

		[SerializeField]
		private TemplateSection m_KnucklesTutorial;

		[SerializeField]
		private TemplateSection m_shadowTutorial;

		[SerializeField]
		private TemplateSection m_bossTutorial;

		[SerializeField]
		private Track[] m_tracks = new Track[Enum.GetNames(typeof(Track.Type)).Length];

		[SerializeField]
		private List<ScenicSegment> m_scenicTrack = new List<ScenicSegment>();

		[SerializeField]
		private int[] m_numSegmentsVisible = new int[Enum.GetNames(typeof(Track.Type)).Length];

		[SerializeField]
		private int m_numSegmentsVisibleInTunnel = 4;

		[SerializeField]
		private float m_segmentRatioToDespawnPrevious;

		[SerializeField]
		private float m_enerbeamHeightAboveGround = 30f;

		[SerializeField]
		private float m_enerbeamSafeLandingBefore = 15f;

		[SerializeField]
		private float m_enerbeamSafeLandingAfter = 45f;

		[SerializeField]
		private float m_railsSafeLandingBefore = 15f;

		[SerializeField]
		private float m_railsSafeLandingAfter = 45f;

		[SerializeField]
		private TrackGenerator[] m_trackGenerators = new TrackGenerator[Enum.GetNames(typeof(Track.Type)).Length];

		[SerializeField]
		private ScenicGenerator m_scenicGenerator;

		[SerializeField]
		private bool m_debugQuickJunctions;

		[SerializeField]
		private Vector3 m_relativePointToSpawnRails = new Vector3(0f, 25f, 22.5f);

		private bool[] m_areTracksOrdered = new bool[Enum.GetNames(typeof(Track.Type)).Length];

		private double m_junctionsTimer;

		private double m_timeNextJunction;

		private double m_groundRailsTimer;

		private double m_timeNextGroundRails;

		private int m_numJunctionsBeforeForcedChange;

		private bool m_isNextJunctionForced;

		private bool m_isNextSectiontJunction;

		private bool m_isNextSectionTunnel;

		private bool m_isNextSectionGroundRails;

		private bool m_previousSegmentWasTunnel;

		private bool m_running;

		private bool m_loading;

		private bool m_spawning;

		private bool m_isReadyForRun;

		private bool m_generatingTrack;

		private bool m_resetToOriginPending;

		private int m_zoneIndexAfterReset;

		private string[] m_zonesAfterReset;

		private int m_lastForkProcesedSegmentNumber = -1;

		private int m_nextScenicNeededSegmentNumber;

		private Track.Type m_currentTrackType;

		private Track m_currentTrack;

		private TrackSegment m_currentSegment;

		private TrackPiece m_currentPiece;

		private TrackPiece.Lane? m_currentLane;

		private TrackSegment m_previousSegment;

		private int m_railTrackToSpawn;

		private bool m_railTrackCompleted;

		private int m_enerbeamTrackToSpawn;

		private bool m_enerbeamTrackCompleted;

		private int m_enerbeamCount;

		private int m_railTrackStartAtMainTrackSegment = -1;

		private int m_railTrackAproxEndsAtMainTrackSegment = -1;

		private int m_enerbeamTrackStartAtMainTrackSegment = -1;

		private int m_enerbeamTrackAproxEndAtMainTrackSegment = -1;

		private bool m_isCharacterSwapPending;

		private float m_pendingDifficulty = 1f;

		private TemplateSection[] m_forkSections;

		private static float s_trackLevelHeight = 2f;

		[SerializeField]
		private float m_timeAfterMaxDifficultyBeforeReset;

		private float m_maxDifficultyResetTimer;

		private bool m_hasSpawnedSpringOrEnerbeamThisSegment;

		public static TracksManager Instance { get; private set; }

		public static float TrackLevelHeight
		{
			get
			{
				return s_trackLevelHeight;
			}
		}

		public static bool GeneratingFromEditor { get; set; }

		public bool IsRunning
		{
			get
			{
				return m_running;
			}
		}

		public bool IsLoading
		{
			get
			{
				return m_loading;
			}
		}

		public bool IsGenerating
		{
			get
			{
				return m_generatingTrack;
			}
		}

		public bool IsReadyForRun
		{
			get
			{
				return m_spawning && m_isReadyForRun;
			}
		}

		public Track GetTrack(Track.Type trackType)
		{
			return m_tracks[(int)trackType];
		}

		public Quaternion GetTrackRotation(Track.Type trackType)
		{
			Transform transform = m_trackGenerators[(int)trackType].transform;
			return transform.rotation;
		}

		public TrackGenerator GetTrackGenerator(Track.Type trackType)
		{
			return m_trackGenerators[(int)trackType];
		}

		public bool CanSpawnRail()
		{
			if (m_hasSpawnedSpringOrEnerbeamThisSegment)
			{
				return false;
			}
			if (m_railTrackStartAtMainTrackSegment != -1)
			{
				return false;
			}
			if (m_enerbeamTrackStartAtMainTrackSegment != -1)
			{
				int num = m_tracks[0].GetLastSegment().SegmentNumber + 1;
				return num > m_enerbeamTrackStartAtMainTrackSegment + m_enerbeamTrackToSpawn;
			}
			return true;
		}

		public bool CanSpawnEnerbeam()
		{
			if (m_hasSpawnedSpringOrEnerbeamThisSegment)
			{
				return false;
			}
			if (m_enerbeamTrackStartAtMainTrackSegment != -1)
			{
				return false;
			}
			if (m_railTrackStartAtMainTrackSegment != -1)
			{
				int num = m_tracks[0].GetLastSegment().SegmentNumber + 1;
				return num > m_railTrackStartAtMainTrackSegment + m_railTrackToSpawn;
			}
			return true;
		}

		public void SetOrderedGameplayForTrack(Track.Type trackType, TemplateSection[] sections, bool forceNow, bool resetToBeginning)
		{
			m_trackGenerators[(int)trackType].SetGenerationToOrdered(sections, forceNow, resetToBeginning);
			m_areTracksOrdered[(int)trackType] = true;
		}

		public float GuesstimateExtraProgressAtGenerationPoint()
		{
			float speed = TrackResourcesManager.Instance.GetSpeedDescriptor().GetSpeed();
			float result = 0f;
			if (speed != 0f && m_tracks[0].m_segments.Count > 0)
			{
				float z = m_tracks[0].m_segments[m_tracks[0].m_segments.Count - 1].EndPoints[1].Location.z;
				float z2 = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentPosition.z;
				result = (z - z2) / speed;
			}
			return result;
		}

		public int GetDifficultyAtCharacterPoint()
		{
			float localProgress;
			return TrackResourcesManager.Instance.GetSpeedDescriptor().GetProgressLevel(out localProgress) + 1;
		}

		public int GetDifficultyAtNextNegmentGenerationPoint()
		{
			float localProgress;
			return TrackResourcesManager.Instance.GetSpeedDescriptor().GetProgressLevelWithExtraProgress(GuesstimateExtraProgressAtGenerationPoint(), out localProgress) + 1;
		}

		public void GenerateTunnelExit(TrackSegment playerSegment, bool useKnucklesTutorial, bool useShadowTutorial)
		{
			if (useKnucklesTutorial)
			{
				m_trackGenerators[0].SetGenerationToSpecific(m_KnucklesTutorial, 1, false, true, true);
			}
			else if (useShadowTutorial)
			{
				m_trackGenerators[0].SetGenerationToSpecific(m_shadowTutorial, 1, false, true, true);
			}
			else
			{
				m_trackGenerators[0].GenerateTunnelExit();
			}
			m_isNextSectionTunnel = false;
			m_numJunctionsBeforeForcedChange = 0;
			m_tracks[0].RemoveTunnelSegmentsUntil(m_numSegmentsVisibleInTunnel, playerSegment);
		}

		public Vector3 GetRelativePointToSpawnRails()
		{
			return m_relativePointToSpawnRails;
		}

		public int GetNumSegmentsVisibleForTrack(Track.Type tracktype)
		{
			return m_numSegmentsVisible[(int)tracktype];
		}

		public void SetRailOrEnerbeamHasSpawnedThisSegmentFlag()
		{
			m_hasSpawnedSpringOrEnerbeamThisSegment = true;
		}

		private void Awake()
		{
			StartCoroutine(LoadTemplates());
		}

		private void Start()
		{
			Instance = this;
			HLEventDispatch.RegisterInterest("InitialGameLoadComplete", this, HLEventDispatch.Priority.Highest);
			HLEventDispatch.RegisterInterest("StartRunning", this, HLEventDispatch.Priority.Highest);
			HLEventDispatch.RegisterInterest("EndRunning", this, HLEventDispatch.Priority.Highest);
			HLEventDispatch.RegisterInterest("ChangeZone", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
			m_timeNextJunction = CalculateTimeNextJunction(0.0);
			m_timeNextGroundRails = CalculateTimeNextGroundRails(0.0);
		}

		private IEnumerator LoadTemplates()
		{
			string path = "Track/" + TemplateGroups.GetNameForGroup(TemplateGroups.Group.Junctions);
			TemplateSectionList list = Resources.Load<TemplateSectionList>(path);
			m_forkSections = list.Templates;
			yield return null;
		}

		private void Update()
		{
			if (!m_running)
			{
				return;
			}
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			if (!(currentCharacter == null) && !currentCharacter.MainTrackMovementController.IsDeadState)
			{
				UpdateSpeedAndDifficulty();
				m_currentTrack = currentCharacter.CurrentTrack;
				m_currentSegment = currentCharacter.CurrentSegment;
				m_currentPiece = currentCharacter.CurrentPiece;
				if (!(m_currentSegment == null) && !(m_currentPiece == null))
				{
					m_currentTrackType = m_currentTrack.TrackType;
					m_currentLane = currentCharacter.CurrentLane;
					UpdateTunnelEnterAndExit();
					UpdateDespawning();
					UpdateCharacterSwap();
					UpdateJunctionTimer();
					UpdateGroundRailsTimer();
				}
			}
		}

		private void UpdateSpeedAndDifficulty()
		{
			if (m_currentPiece != null && m_currentSegment != null && m_currentPiece.PieceType != TrackPiece.Type.Tunnel && m_currentSegment.SegmentType != TrackSegment.Type.Energy && !MonoSingleton<Dashing>.Instance.IsDashing && !MonoSingleton<FTUEManager>.Instance.GameplayTutorialInProgress && (!MonoSingleton<BossLoader>.Instance.IsBossLoaded() || !MonoSingleton<FTUEManager>.Instance.ShowBossTutorial) && (MonoSingleton<CharacterLoader>.Instance.PendingTeamSize() <= 1 || !MonoSingleton<FTUEManager>.Instance.ShowJunctionTutorial))
			{
				TrackResourcesManager.Instance.GetSpeedDescriptor().IncreaseProgress(Time.deltaTime);
			}
			if (GeneratingFromEditor && TrackResourcesManager.Instance.GetSpeedDescriptor().m_overrideLevel >= 0)
			{
				TrackResourcesManager.Instance.GetSpeedDescriptor().SetProgressToLevel(TrackResourcesManager.Instance.GetSpeedDescriptor().m_overrideLevel, false);
			}
			int difficultyAtNextNegmentGenerationPoint = GetDifficultyAtNextNegmentGenerationPoint();
			if ((float)difficultyAtNextNegmentGenerationPoint != m_pendingDifficulty)
			{
				if (m_debugAutoRunResetDiffAndAutoSelectChar && difficultyAtNextNegmentGenerationPoint == MaxDifficultyLevel)
				{
					m_maxDifficultyResetTimer = m_timeAfterMaxDifficultyBeforeReset;
				}
				m_pendingDifficulty = difficultyAtNextNegmentGenerationPoint;
				TrackGenerator.ChangeDifficulty(difficultyAtNextNegmentGenerationPoint);
			}
			else if (m_debugAutoRunResetDiffAndAutoSelectChar && difficultyAtNextNegmentGenerationPoint == MaxDifficultyLevel)
			{
				m_maxDifficultyResetTimer -= Time.deltaTime;
				if (m_maxDifficultyResetTimer < 0f)
				{
					m_maxDifficultyResetTimer = 0f;
					TrackResourcesManager.Instance.GetSpeedDescriptor().ResetProgress();
				}
			}
		}

		private void UpdateTunnelEnterAndExit()
		{
			bool flag = false;
			if (!(m_previousSegment != m_currentSegment))
			{
				return;
			}
			if (m_previousSegment != null && m_currentSegment != null)
			{
				flag = m_currentSegment.SegmentType == TrackSegment.Type.Tunnel;
				if (!m_previousSegmentWasTunnel && flag)
				{
					HLEventDispatch.GenerateEvent("EnterTunnel");
				}
				else if (m_previousSegmentWasTunnel && !flag)
				{
					HLEventDispatch.GenerateEvent("ExitTunnel");
				}
				m_previousSegmentWasTunnel = flag;
			}
			m_previousSegment = m_currentSegment;
		}

		private bool CanDespawn()
		{
			if (m_loading)
			{
				return false;
			}
			if (m_currentSegment == m_tracks[(int)m_currentTrackType].m_segments[0])
			{
				return false;
			}
			if (MonoSingleton<FTUEManager>.Instance.GameplayTutorialInProgress)
			{
				if (m_currentSegment == m_tracks[(int)m_currentTrackType].m_segments[1])
				{
					return false;
				}
			}
			else if (MonoSingleton<Team>.Instance.CurrentCharacter.CurrentSegmentProgression < m_segmentRatioToDespawnPrevious)
			{
				return false;
			}
			return true;
		}

		private bool CanDespawnRails()
		{
			if (m_currentTrackType == Track.Type.Rails)
			{
				return true;
			}
			if (m_railTrackStartAtMainTrackSegment > -1 && m_currentTrackType == Track.Type.Main && m_currentSegment.SegmentNumber > m_railTrackStartAtMainTrackSegment)
			{
				return true;
			}
			return false;
		}

		private bool CanDespawnEnerbeam()
		{
			if (m_currentTrackType == Track.Type.Enerbeam)
			{
				return true;
			}
			if (m_enerbeamTrackStartAtMainTrackSegment > -1 && m_currentTrackType == Track.Type.Main && m_currentSegment.SegmentNumber > m_enerbeamTrackStartAtMainTrackSegment)
			{
				return true;
			}
			return false;
		}

		private void UpdateDespawning()
		{
			if (!CanDespawn())
			{
				return;
			}
			if (CanDespawnRails())
			{
				if (m_tracks[1].m_segments.Count > 0)
				{
					m_trackGenerators[1].DespawnFirstSegment();
				}
				else
				{
					m_railTrackStartAtMainTrackSegment = -1;
					m_railTrackAproxEndsAtMainTrackSegment = -1;
				}
			}
			if (CanDespawnEnerbeam())
			{
				if (m_currentTrackType == Track.Type.Main)
				{
					m_enerbeamTrackToSpawn = Math.Min(m_enerbeamTrackToSpawn, m_tracks[2].TrackLength);
					m_enerbeamTrackCompleted = false;
				}
				if (m_tracks[2].m_segments.Count > 0)
				{
					m_trackGenerators[2].DespawnFirstSegment();
				}
				else
				{
					m_enerbeamTrackStartAtMainTrackSegment = -1;
					m_enerbeamTrackAproxEndAtMainTrackSegment = -1;
				}
			}
			m_trackGenerators[0].DespawnFirstSegment();
		}

		private void UpdateCharacterSwap()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			if (m_isCharacterSwapPending && currentCharacter.CurrentPiece != null && currentCharacter.CurrentPiece.PieceType == TrackPiece.Type.Tunnel && currentCharacter.CurrentSegmentProgression >= m_segmentRatioToDespawnPrevious)
			{
				HLEventDispatch.GenerateEvent("StartTeamSwap");
				m_isCharacterSwapPending = false;
			}
		}

		private void UpdateJunctionTimer()
		{
			if (m_currentPiece.PieceType == TrackPiece.Type.Tunnel)
			{
				m_timeNextJunction = CalculateTimeNextJunction(m_junctionsTimer);
			}
			else if (!MonoSingleton<FTUEManager>.Instance.GameplayTutorialInProgress && !MonoSingleton<BossLoader>.Instance.IsBossLoaded())
			{
				m_junctionsTimer += Time.deltaTime;
			}
			if (!(m_junctionsTimer >= m_timeNextJunction) || m_isNextSectionTunnel)
			{
				return;
			}
			if (MonoSingleton<CharacterLoader>.Instance.LoadedTeamSize() == 1)
			{
				m_timeNextJunction = CalculateTimeNextJunction(m_junctionsTimer);
				m_timeNextGroundRails = CalculateTimeNextGroundRails(m_groundRailsTimer);
				m_resetToOriginPending = true;
				return;
			}
			if (m_numJunctionsBeforeForcedChange >= m_maxJunctionsBeforeForceChangeZone)
			{
				m_isNextJunctionForced = true;
				m_numJunctionsBeforeForcedChange = 0;
			}
			m_isNextSectiontJunction = true;
		}

		private void UpdateGroundRailsTimer()
		{
			if (m_currentPiece.PieceType != TrackPiece.Type.Tunnel)
			{
				m_groundRailsTimer += Time.deltaTime;
			}
			else
			{
				m_isNextSectionGroundRails = false;
				m_timeNextGroundRails = CalculateTimeNextGroundRails(m_groundRailsTimer);
			}
			if (m_groundRailsTimer >= m_timeNextGroundRails && !m_isNextSectionTunnel && !m_isNextSectiontJunction && !m_isNextSectiontJunction)
			{
				m_isNextSectionGroundRails = true;
			}
		}

		private bool GeneratorsAreReady()
		{
			for (int i = 0; i < m_trackGenerators.Length; i++)
			{
				if (!m_trackGenerators[i].IsLoaded)
				{
					return false;
				}
			}
			return true;
		}

		private IEnumerator SpawnTrack(bool blocking)
		{
			yield return null;
			while (!GeneratorsAreReady())
			{
				yield return null;
			}
			while (!TrackResourcesManager.IsLoaded)
			{
				yield return null;
			}
			for (int i = 0; i < m_trackGenerators.Length; i++)
			{
				if (!m_trackGenerators[i].IsLoaded)
				{
					yield return null;
				}
				m_trackGenerators[i].Reset(m_areTracksOrdered[i]);
			}
			m_spawning = true;
			if (!GeneratingFromEditor)
			{
				m_trackGenerators[0].SetGenerationToSpecific(m_startSection, 1, true, true, true);
				for (int j = 0; j < m_startSection.m_templateSegments.Length; j++)
				{
					yield return StartCoroutine(CreateNextSegment(Track.Type.Main, TrackPiece.Lane.Middle, blocking));
				}
				if (MonoSingleton<FTUEManager>.Instance.GameplayTutorialInProgress)
				{
					m_trackGenerators[0].SetGenerationToSpecific(m_FTUESection, 1, true, true, true);
				}
				else if (MonoSingleton<BossLoader>.Instance.IsBossLoaded())
				{
					if (MonoSingleton<FTUEManager>.Instance.ShowBossTutorial)
					{
						m_trackGenerators[0].SetGenerationToSpecific(m_bossTutorial, 1, true, true, true);
					}
				}
				else if (!MonoSingleton<CharacterLoader>.Instance.SpecialLineUp)
				{
					if (PlayerState.Instance.GetCharacterSlot(1) == CharacterDefines.Type.Knuckles && MonoSingleton<FTUEManager>.Instance.ShowKnucklesTutorial)
					{
						m_trackGenerators[0].SetGenerationToSpecific(m_KnucklesTutorial, 1, true, true, true);
					}
					else if (PlayerState.Instance.GetCharacterSlot(1) == CharacterDefines.Type.Shadow && MonoSingleton<FTUEManager>.Instance.ShowShadowTutorial)
					{
						m_trackGenerators[0].SetGenerationToSpecific(m_shadowTutorial, 1, true, true, true);
					}
				}
				else if (MonoSingleton<CharacterLoader>.Instance.GetSpecialSetupSlots[1] == 3 && MonoSingleton<FTUEManager>.Instance.ShowKnucklesTutorial)
				{
					m_trackGenerators[0].SetGenerationToSpecific(m_KnucklesTutorial, 1, true, true, true);
				}
				else if (MonoSingleton<CharacterLoader>.Instance.GetSpecialSetupSlots[1] == 6 && MonoSingleton<FTUEManager>.Instance.ShowShadowTutorial)
				{
					m_trackGenerators[0].SetGenerationToSpecific(m_shadowTutorial, 1, true, true, true);
				}
			}
			for (int k = 1; k < m_numSegmentsVisible[0]; k++)
			{
				yield return StartCoroutine(CreateNextSegment(Track.Type.Main, TrackPiece.Lane.Middle, blocking));
			}
			yield return null;
			m_isReadyForRun = true;
			blocking = false;
			while (m_spawning)
			{
				if (m_resetToOriginPending && IsSafeToPerformReset())
				{
					yield return new WaitForEndOfFrame();
					PerformResetToOrigin();
				}
				if (!m_loading)
				{
					m_generatingTrack = true;
					int requiredVisibleSegments = m_numSegmentsVisible[0];
					int actualSegments = m_tracks[0].m_segments.Count;
					if (actualSegments <= requiredVisibleSegments)
					{
						yield return StartCoroutine(CreateNextSegment(Track.Type.Main, TrackPiece.Lane.Middle, blocking));
						if (m_tracks[1].TrackLength == m_railTrackToSpawn)
						{
							m_railTrackCompleted = true;
						}
						if (m_currentTrack != null && m_currentTrack.TrackType == Track.Type.Rails && m_railTrackCompleted)
						{
							Track track = m_tracks[0];
							Track track2 = m_tracks[1];
							int count = track.m_segments.Count;
							int count2 = track2.m_segments.Count;
							Vector3 position = new Vector3(0f, 0f, track2.m_segments[count2 - 1].EndPoints[1].Location.z);
							track.BanishPlaceablesAround(track.m_segments[count - 1], position, m_railsSafeLandingAfter, true, false);
							track.BanishPlaceablesAround(track.m_segments[count - 1], position, m_railsSafeLandingBefore, false, true);
						}
						if (m_tracks[2].TrackLength == m_enerbeamTrackToSpawn)
						{
							m_enerbeamTrackCompleted = true;
						}
						if (m_currentTrack != null && m_currentTrack.TrackType == Track.Type.Enerbeam && m_enerbeamTrackCompleted)
						{
							Track track3 = m_tracks[0];
							Track track4 = m_tracks[2];
							int count3 = track3.m_segments.Count;
							int count4 = track4.m_segments.Count;
							Vector3 position2 = new Vector3(0f, 0f, track4.m_segments[count4 - 1].EndPoints[1].Location.z);
							track3.BanishPlaceablesAround(track3.m_segments[count3 - 1], position2, m_enerbeamSafeLandingAfter, true, false);
							track3.BanishPlaceablesAround(track3.m_segments[count3 - 1], position2, m_enerbeamSafeLandingBefore, false, true);
						}
						if (MonoSingleton<Dashing>.Instance.IsDashing)
						{
							m_tracks[0].HideObjectsWhenDashing(false);
						}
					}
					if (m_tracks[1].m_segments.Count < m_numSegmentsVisible[1] && m_railTrackStartAtMainTrackSegment > 0 && m_tracks[1].TrackLength < m_railTrackToSpawn)
					{
						yield return StartCoroutine(CreateNextSegment(Track.Type.Rails, TrackPiece.Lane.Middle, blocking));
					}
					if (m_tracks[2].m_segments.Count < m_numSegmentsVisible[2] && m_enerbeamTrackStartAtMainTrackSegment > 0 && m_tracks[2].TrackLength < m_enerbeamTrackToSpawn)
					{
						yield return StartCoroutine(CreateNextSegment(Track.Type.Enerbeam, TrackPiece.Lane.Middle, blocking));
					}
					yield return StartCoroutine(HandleTunnelSpawning(blocking));
					m_generatingTrack = false;
				}
				yield return new WaitForFixedUpdate();
			}
			RequestResetRunning();
		}

		private IEnumerator HandleTunnelSpawning(bool blocking)
		{
			if (m_currentSegment == null || !m_currentSegment.IsFork() || m_lastForkProcesedSegmentNumber == m_currentSegment.SegmentNumber || !(MonoSingleton<Team>.Instance.CurrentCharacter.CurrentSegmentProgression >= m_segmentRatioToDespawnPrevious))
			{
				yield break;
			}
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.Junctions, 1L);
			TrackPiece.Lane forkLane = TrackPiece.Lane.Middle;
			switch (m_currentPiece.PieceLane)
			{
			case TrackPiece.Lane.Left:
				switch (m_currentSegment.SegmentType)
				{
				case TrackSegment.Type.ForkLeft:
				case TrackSegment.Type.ForkSplit:
				case TrackSegment.Type.Fork3:
					forkLane = TrackPiece.Lane.Left;
					MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.SetToMiddleLaneOnNextSegment = true;
					break;
				}
				break;
			case TrackPiece.Lane.Right:
				switch (m_currentSegment.SegmentType)
				{
				case TrackSegment.Type.ForkRight:
				case TrackSegment.Type.ForkSplit:
				case TrackSegment.Type.Fork3:
					forkLane = TrackPiece.Lane.Right;
					MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.SetToMiddleLaneOnNextSegment = true;
					break;
				}
				break;
			}
			int nextPieceIndex = m_tracks[0].m_segments.IndexOf(m_currentSegment) + 1;
			bool[] goingToTunnel = m_currentSegment.GoingToTunnel;
			TrackPiece.Lane? currentLane = m_currentLane;
			if (goingToTunnel[(int)currentLane.Value] && m_currentLane != TrackPiece.Lane.Middle)
			{
				m_isNextSectionTunnel = true;
				m_isCharacterSwapPending = true;
				m_isNextSectionGroundRails = false;
				m_timeNextGroundRails = CalculateTimeNextGroundRails(m_groundRailsTimer);
				RemoveSegmentsFromTrack(Track.Type.Main, nextPieceIndex);
				m_trackGenerators[0].SetGenerationToSpecific(m_tunnelSection, 0, true, true, true);
				Pair<TemplateSection, TemplateSegment> generatedPair = new Pair<TemplateSection, TemplateSegment>();
				yield return StartCoroutine(m_trackGenerators[0].GenerateNextSegment(forkLane, generatedPair, false, blocking));
				MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.FindNextSpline(m_currentTrack);
				HLEventDispatch.GenerateEvent("StartBankRings");
			}
			m_lastForkProcesedSegmentNumber = m_currentSegment.SegmentNumber;
		}

		private int NumberOfSegmentsAheadOnMainTrack(TrackSegment segment)
		{
			List<TrackSegment> segments = m_tracks[0].m_segments;
			for (int i = 0; i < segments.Count; i++)
			{
				if (segments[i] == segment)
				{
					return segments.Count - i;
				}
			}
			return 0;
		}

		private int NumberOfSegmentsBehindOnMainTrack(TrackSegment segment)
		{
			List<TrackSegment> segments = m_tracks[0].m_segments;
			for (int i = 0; i < segments.Count; i++)
			{
				if (segments[i] == segment)
				{
					return i;
				}
			}
			return 0;
		}

		private void PrepareGenerationForJunction()
		{
			m_timeNextJunction = CalculateTimeNextJunction(m_junctionsTimer);
			m_isNextSectiontJunction = false;
			m_timeNextGroundRails = CalculateTimeNextGroundRails(m_groundRailsTimer);
			m_resetToOriginPending = true;
			if (MonoSingleton<CharacterLoader>.Instance.PendingTeamSize() > 1 && !MonoSingleton<Team>.Instance.CurrentCharacter.isOnEnerbeam())
			{
				if (MonoSingleton<FTUEManager>.Instance.ShowJunctionTutorial)
				{
					m_trackGenerators[0].SetGenerationToSpecific(m_junctionFTUESection, 1, false, true, true);
					m_timeNextJunction = double.PositiveInfinity;
				}
				else
				{
					int num = SelectRandomJunctionIndex(m_isNextJunctionForced);
					m_trackGenerators[0].SetGenerationToSpecific(m_forkSections[num], 1, false, true, true);
				}
			}
		}

		private int SelectRandomJunctionIndex(bool forcedChange)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < m_forkSections.Length; i++)
			{
				if (!forcedChange || m_forkSections[i].ContainsJuntion() == TrackSegment.Type.ForkSplit)
				{
					list.Add(i);
				}
			}
			int num = list[UnityEngine.Random.Range(0, list.Count)];
			if (m_forkSections[num].ContainsJuntion() == TrackSegment.Type.ForkSplit)
			{
				m_isNextJunctionForced = false;
				m_numJunctionsBeforeForcedChange = 0;
			}
			else
			{
				m_numJunctionsBeforeForcedChange++;
			}
			return num;
		}

		private void PrepareGenerationForGroundRails()
		{
			if (m_trackGenerators[0].CurrentGenerationType != TrackGenerator.GenerationType.SpecificSection && m_trackGenerators[0].NextGenerationType != TrackGenerator.GenerationType.SpecificSection)
			{
				m_trackGenerators[0].GenerateGroundRails();
			}
			m_isNextSectionGroundRails = false;
			m_timeNextGroundRails = double.PositiveInfinity;
		}

		private void SetupSafeLandingZoneForGaps(Track.Type trackType, out bool restrictGaps)
		{
			restrictGaps = false;
			if (trackType != Track.Type.Main || !(MonoSingleton<Team>.Instance.CurrentCharacter != null))
			{
				return;
			}
			if (m_enerbeamTrackStartAtMainTrackSegment != -1)
			{
				int num = m_enerbeamTrackStartAtMainTrackSegment + m_enerbeamTrackToSpawn;
				if (m_tracks[0].TrackLength >= num - 1 && m_tracks[0].TrackLength <= num + 1 && (MonoSingleton<Team>.Instance.CurrentCharacter.isOnEnerbeam() || MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.IsJumpingToEnerbeam() || m_currentSegment.SegmentNumber <= m_enerbeamTrackStartAtMainTrackSegment))
				{
					restrictGaps = true;
				}
			}
			if (m_railTrackStartAtMainTrackSegment != -1)
			{
				int num2 = m_railTrackStartAtMainTrackSegment + m_railTrackToSpawn;
				if (m_tracks[0].TrackLength >= num2 - 1 && m_tracks[0].TrackLength <= num2 + 1 && (m_currentTrackType == Track.Type.Rails || m_currentSegment == null || m_currentSegment.SegmentNumber <= m_railTrackStartAtMainTrackSegment))
				{
					restrictGaps = true;
				}
			}
		}

		private void CheckForRailsAndEnerbeams()
		{
			bool flag = false;
			TrackSegment lastSegment = m_tracks[0].GetLastSegment();
			if (!(lastSegment != null))
			{
				return;
			}
			Spring springGoingOtherTrackInSegment = lastSegment.GetSpringGoingOtherTrackInSegment(Track.Type.Rails);
			if (springGoingOtherTrackInSegment != null && m_railTrackStartAtMainTrackSegment == -1 && lastSegment.SegmentNumber > m_enerbeamTrackAproxEndAtMainTrackSegment)
			{
				SpawnRailTrack(springGoingOtherTrackInSegment);
				flag = true;
			}
			else if (springGoingOtherTrackInSegment != null)
			{
				springGoingOtherTrackInSegment.gameObject.SetActive(false);
			}
			PowerUp powerUp = lastSegment.FindPowerupInSegment(PowerUp.Type.Enerbeam);
			if (powerUp != null)
			{
				if (!flag && m_enerbeamTrackStartAtMainTrackSegment == -1 && lastSegment.SegmentNumber > m_railTrackAproxEndsAtMainTrackSegment)
				{
					SpawnEnerbeamTrack(m_tracks[0].GetLastSegment().SegmentNumber, powerUp.transform);
				}
				else
				{
					powerUp.gameObject.SetActive(false);
				}
			}
		}

		private void SpawnRailTrack(Spring spring)
		{
			m_tracks[1].Clear();
			m_railTrackStartAtMainTrackSegment = m_tracks[0].GetLastSegment().SegmentNumber + 1;
			m_railTrackToSpawn = spring.NumSegmentsToSpawn;
			m_railTrackAproxEndsAtMainTrackSegment = m_railTrackStartAtMainTrackSegment + m_railTrackToSpawn;
			m_railTrackCompleted = false;
			if (spring.SectionToSpawn != null)
			{
				m_trackGenerators[1].SetGenerationToSpecific(spring.SectionToSpawn, 1, true, true, true);
			}
			else
			{
				m_trackGenerators[1].StartNextSection();
			}
			m_tracks[1].transform.position = spring.GetEndOfSpringBounce().Location;
			Quaternion orientation = spring.GetEndOfSpringBounce().Orientation;
			orientation = Quaternion.Euler(0f, orientation.eulerAngles.y, orientation.eulerAngles.z);
			m_tracks[1].transform.rotation = orientation;
		}

		private void SpawnEnerbeamTrack(int startSegment, Transform powerUpTransform)
		{
			if (m_enerbeamTrackStartAtMainTrackSegment != startSegment + 1)
			{
				Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
				int enerbeamTrackToSpawn = ((!(currentCharacter != null)) ? MonoSingleton<CharacterDefaultParameters>.Instance.m_enerbeamControllerParameters.m_enerbeamMinLength : currentCharacter.CalcEnerbeamTrackLength());
				m_tracks[2].Clear();
				m_enerbeamTrackStartAtMainTrackSegment = startSegment + 1;
				m_enerbeamTrackToSpawn = enerbeamTrackToSpawn;
				m_enerbeamTrackAproxEndAtMainTrackSegment = m_enerbeamTrackStartAtMainTrackSegment + m_enerbeamTrackToSpawn;
				m_enerbeamTrackCompleted = false;
				Vector3 position = powerUpTransform.position;
				position.y += m_enerbeamHeightAboveGround;
				if (currentCharacter != null)
				{
					Quaternion trackRotation = GetTrackRotation(Track.Type.Main);
					Vector3 vector = trackRotation * Vector3.forward;
					float num = (currentCharacter.EnerbeamLaunchTime + currentCharacter.EnerbeamInitialPullTime) * currentCharacter.MainTrackMovementController.TrackRunner.CurrentSpeed;
					position += vector * num;
				}
				Quaternion rotation = powerUpTransform.rotation;
				rotation = Quaternion.Euler(0f, rotation.eulerAngles.y, rotation.eulerAngles.z);
				m_tracks[2].transform.position = position;
				m_tracks[2].transform.rotation = rotation;
				if (m_enerbeamCount == 0)
				{
					m_trackGenerators[2].Reset(m_areTracksOrdered[2]);
				}
				else
				{
					m_trackGenerators[2].StartNextSection();
				}
				m_enerbeamCount++;
			}
		}

		private IEnumerator CreateNextSegment(Track.Type trackType, TrackPiece.Lane lane, bool blocking)
		{
			bool restrictGaps = false;
			SetupSafeLandingZoneForGaps(trackType, out restrictGaps);
			if (trackType == Track.Type.Main)
			{
				CheckForRailsAndEnerbeams();
			}
			if (m_isNextSectiontJunction && trackType == Track.Type.Main && !m_areTracksOrdered[0])
			{
				PrepareGenerationForJunction();
			}
			else if (m_isNextSectionGroundRails && trackType == Track.Type.Main && !m_areTracksOrdered[0])
			{
				PrepareGenerationForGroundRails();
			}
			TrackGenerator generator = m_trackGenerators[(int)trackType];
			Pair<TemplateSection, TemplateSegment> generatedPair = new Pair<TemplateSection, TemplateSegment>();
			yield return StartCoroutine(generator.GenerateNextSegment(lane, generatedPair, restrictGaps, blocking));
			switch (trackType)
			{
			case Track.Type.Main:
				yield return StartCoroutine(TryBuildScenic(generatedPair.First, blocking));
				HLEventDispatch.GenerateEvent("OnSegmentSpawned");
				break;
			case Track.Type.Enerbeam:
				HLEventDispatch.GenerateEvent("OnEnerbeamSegmentSpawned");
				break;
			}
			m_hasSpawnedSpringOrEnerbeamThisSegment = false;
		}

		private IEnumerator TryBuildScenic(TemplateSection currentTemplateSection, bool blocking)
		{
			TrackSegment lastSegment = m_tracks[0].GetLastSegment();
			if (lastSegment.SegmentNumber >= m_nextScenicNeededSegmentNumber && currentTemplateSection != m_tunnelSection)
			{
				yield return StartCoroutine(BuildScenic(lastSegment, currentTemplateSection, blocking));
			}
		}

		private IEnumerator BuildScenic(TrackSegment lastSegment, TemplateSection currentTemplateSection, bool blocking)
		{
			ScenicSegment.Type? type = null;
			if (currentTemplateSection != null)
			{
				TrackSegment.Type? type2 = currentTemplateSection.ContainsJuntion();
				if (type2.HasValue)
				{
					switch (type2.Value)
					{
					case TrackSegment.Type.ForkLeft:
						type = ScenicSegment.Type.TurnLeft;
						break;
					case TrackSegment.Type.ForkRight:
						type = ScenicSegment.Type.TurnRight;
						break;
					case TrackSegment.Type.ForkSplit:
					case TrackSegment.Type.Fork3:
						type = ScenicSegment.Type.Fork;
						break;
					}
				}
			}
			int length;
			if (lastSegment.SegmentNumber != 0)
			{
				length = ((!(currentTemplateSection != null) || !type.HasValue) ? 4 : 4);
			}
			else
			{
				type = ScenicSegment.Type.Start;
				length = 6;
			}
			int visibles = m_numSegmentsVisible[0];
			int covered = 0;
			for (int i = 0; i < m_scenicTrack.Count; i++)
			{
				covered = ((m_scenicTrack[i].m_type != ScenicSegment.Type.Straight) ? ((m_scenicTrack[i].m_type != ScenicSegment.Type.Start) ? (covered + 4) : (covered + 6)) : (covered + 4));
			}
			ScenicSegment unneededScenic = null;
			while (covered > visibles + 6)
			{
				covered = ((m_scenicTrack[0].m_type == ScenicSegment.Type.Straight) ? (covered - 4) : ((m_scenicTrack[0].m_type != ScenicSegment.Type.Start) ? (covered - 4) : (covered - 6)));
				if (unneededScenic == null)
				{
					unneededScenic = m_scenicTrack[0];
				}
				else
				{
					m_scenicGenerator.DespawnScenic(m_scenicTrack[0]);
				}
				m_scenicTrack.RemoveAt(0);
			}
			ScenicSegment.Type finalRequiredType = type.GetValueOrDefault();
			ScenicSegment scenic = null;
			if (unneededScenic != null && unneededScenic.m_type == finalRequiredType)
			{
				scenic = unneededScenic;
				unneededScenic = null;
			}
			else
			{
				scenic = m_scenicGenerator.GetNextScenicSegment(finalRequiredType);
			}
			scenic.transform.position = lastSegment.transform.position;
			scenic.transform.rotation = lastSegment.transform.rotation;
			if (unneededScenic != null)
			{
				if (!blocking)
				{
					yield return new WaitForFixedUpdate();
				}
				m_scenicGenerator.DespawnScenic(unneededScenic);
			}
			m_scenicTrack.Add(scenic);
			scenic.gameObject.SetActive(true);
			m_nextScenicNeededSegmentNumber = lastSegment.SegmentNumber + length;
		}

		private double CalculateTimeNextJunction(double currentTime)
		{
			return currentTime + (double)UnityEngine.Random.Range(m_minTimeBeforeJuntcions, m_maxTimeBeforeJuntcions);
		}

		private double CalculateTimeNextGroundRails(double currentTime)
		{
			return currentTime + (double)UnityEngine.Random.Range(m_minTimeBeforeGroundRails, m_maxTimeBeforeGroundRails);
		}

		private IEnumerator ChangeZone()
		{
			m_loading = true;
			while (m_generatingTrack)
			{
				yield return null;
			}
			m_tracks[0].DespawnEverythingBeforeTunnel();
			m_scenicTrack.Clear();
			m_scenicGenerator.Unload();
			yield return StartCoroutine(TrackResourcesManager.Instance.UnLoadZone());
			yield return null;
			int nextZone = TrackResourcesManager.Instance.GetNextZone();
			yield return StartCoroutine(TrackResourcesManager.Instance.LoadZone(nextZone, TrackResourcesManager.Instance.CurrentZones));
			yield return new WaitForEndOfFrame();
			PerformResetToOrigin();
			m_loading = false;
		}

		private bool IsSafeToPerformReset()
		{
			if (m_tracks[1].m_segments.Count > 0)
			{
				return false;
			}
			if (m_tracks[2].m_segments.Count > 0)
			{
				return false;
			}
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			if ((bool)currentCharacter)
			{
				if (currentCharacter.MainTrackMovementController.IsSpringJumping || currentCharacter.MainTrackMovementController.IsFallingState || currentCharacter.MainTrackMovementController.IsJumpingToEnerbeam())
				{
					return false;
				}
				if (currentCharacter.TrackRunner.ChangingLanes)
				{
					return false;
				}
			}
			return true;
		}

		private void PerformResetToOrigin()
		{
			Track track = m_tracks[0];
			Transform transform = track.m_segments[0].transform;
			Matrix4x4 worldToLocalMatrix = transform.worldToLocalMatrix;
			for (int i = 0; i < m_tracks.Length; i++)
			{
				for (int j = 0; j < m_tracks[i].m_segments.Count; j++)
				{
					TrackSegment trackSegment = m_tracks[i].m_segments[j];
					Matrix4x4 matrix = worldToLocalMatrix * trackSegment.transform.localToWorldMatrix;
					trackSegment.transform.position = Vector3Extensions.ExtractTranslationFromMatrix(ref matrix);
					trackSegment.transform.rotation = QuaternionExtensions.ExtractRotationFromMatrix(ref matrix);
					trackSegment.GenerateEndPoints();
				}
				for (int k = 0; k < m_tracks[i].m_sections.Count; k++)
				{
					TrackSection trackSection = m_tracks[i].m_sections[k];
					Matrix4x4 matrix2 = worldToLocalMatrix * trackSection.transform.localToWorldMatrix;
					trackSection.transform.position = Vector3Extensions.ExtractTranslationFromMatrix(ref matrix2);
					trackSection.transform.rotation = QuaternionExtensions.ExtractRotationFromMatrix(ref matrix2);
				}
			}
			for (int l = 0; l < m_scenicTrack.Count; l++)
			{
				ScenicSegment scenicSegment = m_scenicTrack[l];
				Matrix4x4 matrix3 = worldToLocalMatrix * scenicSegment.transform.localToWorldMatrix;
				scenicSegment.transform.position = Vector3Extensions.ExtractTranslationFromMatrix(ref matrix3);
				scenicSegment.transform.rotation = QuaternionExtensions.ExtractRotationFromMatrix(ref matrix3);
			}
			HLEventDispatch.GenerateEvent("ResetToOrigin", worldToLocalMatrix);
			m_resetToOriginPending = false;
		}

		private void RemoveSegmentsFromTrack(Track.Type track, int initialSegmentIndex)
		{
			for (int num = m_tracks[(int)track].m_segments.Count - 1; num >= initialSegmentIndex; num--)
			{
				m_tracks[(int)track].DespawnSegmentAtIndex(num);
			}
		}

		private void Event_InitialGameLoadComplete()
		{
			m_isReadyForRun = false;
			TrackResourcesManager.Instance.GetSpeedDescriptor().ResetProgress();
			StartCoroutine(SpawnTrack(false));
			GameObjectDestroyer[] componentsInChildren = base.gameObject.GetComponentsInChildren<GameObjectDestroyer>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] != null)
				{
					componentsInChildren[i].Evaluate();
				}
			}
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
		}

		private void Event_StartRunning()
		{
			m_running = true;
			m_enerbeamCount = 0;
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			m_running = false;
			m_resetToOriginPending = false;
		}

		private void Event_ChangeZone()
		{
			StartCoroutine(ChangeZone());
		}

		private void RequestResetRunning()
		{
			m_isReadyForRun = false;
			m_junctionsTimer = 0.0;
			m_timeNextJunction = CalculateTimeNextJunction(0.0);
			m_groundRailsTimer = 0.0;
			m_timeNextGroundRails = CalculateTimeNextGroundRails(0.0);
			m_running = false;
			m_loading = false;
			m_previousSegment = null;
			m_previousSegmentWasTunnel = false;
			m_isNextSectiontJunction = false;
			m_isNextSectionTunnel = false;
			m_isNextSectionGroundRails = false;
			m_isCharacterSwapPending = false;
			m_numJunctionsBeforeForcedChange = 0;
			m_isNextJunctionForced = false;
			m_lastForkProcesedSegmentNumber = -1;
			m_railTrackStartAtMainTrackSegment = -1;
			m_railTrackAproxEndsAtMainTrackSegment = -1;
			m_enerbeamTrackStartAtMainTrackSegment = -1;
			m_enerbeamTrackAproxEndAtMainTrackSegment = -1;
			m_nextScenicNeededSegmentNumber = 0;
			m_pendingDifficulty = 1f;
			TrackGenerator.ChangeDifficulty(1f);
			TrackResourcesManager.Instance.GetSpeedDescriptor().ResetProgress();
			m_enerbeamCount = 0;
			m_maxDifficultyResetTimer = 0f;
			for (int i = 0; i < m_scenicTrack.Count; i++)
			{
				m_scenicGenerator.DespawnScenic(m_scenicTrack[i]);
			}
			m_scenicTrack.Clear();
			for (int j = 0; j < m_trackGenerators.Length; j++)
			{
				m_trackGenerators[j].Reset(m_areTracksOrdered[j]);
			}
			StartCoroutine(ChangeZonesIfNeededAndSpawnTrack());
		}

		private IEnumerator ChangeZonesIfNeededAndSpawnTrack()
		{
			bool needReset = true;
			if (m_zonesAfterReset != null)
			{
				for (int i = 0; i < m_zonesAfterReset.Length; i++)
				{
					if (m_zonesAfterReset[i].Equals(TrackResourcesManager.Instance.CurrentZoneID))
					{
						TrackResourcesManager.Instance.RebaseZone(i, m_zonesAfterReset);
						needReset = false;
						break;
					}
				}
				if (needReset)
				{
					yield return StartCoroutine(TrackResourcesManager.Instance.UnLoadZone());
					yield return StartCoroutine(TrackResourcesManager.Instance.LoadZone(m_zoneIndexAfterReset, m_zonesAfterReset));
				}
			}
			HLEventDispatch.GenerateEvent("ResetRunning");
			yield return StartCoroutine(SpawnTrack(true));
		}

		private IEnumerator DeactivatePlaceablesOnMainTrack()
		{
			yield return new WaitForSeconds(2f);
			int numToEmpty = Mathf.Min(m_enerbeamTrackToSpawn + 2, m_tracks[0].m_segments.Count);
			for (int i = 0; i < numToEmpty; i++)
			{
				m_tracks[0].m_segments[i].DeactivatePlaceables();
			}
			if (m_railTrackStartAtMainTrackSegment > -1 && m_railTrackStartAtMainTrackSegment < m_enerbeamTrackStartAtMainTrackSegment + m_enerbeamTrackToSpawn)
			{
				m_tracks[1].Clear();
				m_railTrackStartAtMainTrackSegment = -1;
			}
		}

		public void RemovePlaceablesNearEndOfEnerbeam()
		{
			if (m_enerbeamTrackStartAtMainTrackSegment > -1 && m_tracks[2].TrackLength == m_enerbeamTrackToSpawn)
			{
				TrackSegment lastSegment = m_tracks[2].GetLastSegment();
				float z = lastSegment.EndPoints[1].Location.z;
				float placeablesRestrictionsStart = z + m_enerbeamSafeLandingBefore;
				float placeablesRestrictionsEnd = z + m_enerbeamSafeLandingAfter;
				for (int i = 0; i < m_tracks[0].m_segments.Count; i++)
				{
					m_tracks[0].m_segments[i].RemovePlaceables(placeablesRestrictionsStart, placeablesRestrictionsEnd);
				}
			}
		}

		public void ResetTrack(int zoneIndex = 0, string[] zones = null, bool useStandardTemplates = true)
		{
			m_spawning = false;
			m_zoneIndexAfterReset = zoneIndex;
			m_zonesAfterReset = ((zones != null) ? zones : TrackResourcesManager.s_normalZones);
			if (useStandardTemplates)
			{
				Instance.GetTrackGenerator(Track.Type.Main).UseStandardTemplates(true);
			}
		}
	}
}
