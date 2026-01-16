using System;
using System.Collections;
using SonicDash.FTUE;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.Objects;
using SonicDash.Player.Components;
using SonicDash.Rings;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Track;
using SonicDash.UI;
using SonicDash.UI.Content;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Player
{
	public class Character : CharacterBase
	{
		[Flags]
		private enum Flags
		{
			SmashMode = 2,
			MagnetMode = 4,
			ShieldMode = 8,
			ScoreDoublerMode = 0x10
		}

		private CharacterParameters m_parameters;

		private Vector3 m_previousPosition = Vector3.zero;

		private BitFlags32 m_flags = 0;

		private float m_magnetModeTimer;

		private float m_shieldModeTimer;

		private float m_scoreDoublerModeTimer;

		private float m_scoreDoublerModeMaxTimeInverse;

		[SerializeField]
		private TrackCollisionController m_trackCollision;

		[SerializeField]
		private Invincibility m_invincibility;

		[SerializeField]
		private EnerbeamController m_beamController = new EnerbeamController();

		[SerializeField]
		private GameObject m_renderableGameObject;

		[SerializeField]
		private GameObject m_headBone;

		[SerializeField]
		private GameObject m_handBone;

		[SerializeField]
		private GameObject m_skeletonRoot;

		[SerializeField]
		private GameObject m_shadow;

		[SerializeField]
		private GameObject m_shieldObject;

		[SerializeField]
		private GameObject m_spriteTargetCenter;

		[SerializeField]
		private GameObject m_spriteTargetLeft;

		[SerializeField]
		private GameObject m_spriteTargetRight;

		[SerializeField]
		private Color m_enerbeamWhipColour = Color.white;

		[SerializeField]
		private NearMissController m_nearMissDetector;

		[SerializeField]
		private JumpDetectionController m_jumpDetector;

		public static float SpeedTimer { get; private set; }

		public float ScoreDoublerModeRemaining
		{
			get
			{
				return m_scoreDoublerModeMaxTimeInverse * m_scoreDoublerModeTimer;
			}
		}

		public TrackCollisionController TrackCollisionController
		{
			get
			{
				return m_trackCollision;
			}
		}

		public Invincibility Invincibility
		{
			get
			{
				return m_invincibility;
			}
		}

		public EnerbeamController EnerbeamController
		{
			get
			{
				return m_beamController;
			}
		}

		public TrackRunner TrackRunner
		{
			get
			{
				return m_MainTrackMovementController.TrackRunner;
			}
		}

		public string StateText
		{
			get
			{
				return m_MainTrackMovementController.StateName;
			}
		}

		public bool IsAlive { get; private set; }

		public GameObject HeadBone
		{
			get
			{
				return m_headBone;
			}
		}

		public GameObject HandBone
		{
			get
			{
				return m_handBone;
			}
		}

		public GameObject RenderableGameObject
		{
			get
			{
				return m_renderableGameObject;
			}
		}

		public GameObject SpriteTargetCenter
		{
			get
			{
				return m_spriteTargetCenter;
			}
		}

		public GameObject SpriteTargetLeft
		{
			get
			{
				return m_spriteTargetLeft;
			}
		}

		public GameObject SpriteTargetRight
		{
			get
			{
				return m_spriteTargetRight;
			}
		}

		public Color EnerbeamWhipColour
		{
			get
			{
				return m_enerbeamWhipColour;
			}
		}

		public NearMissController NearMissDetector
		{
			get
			{
				return m_nearMissDetector;
			}
		}

		public JumpDetectionController JumpDetector
		{
			get
			{
				return m_jumpDetector;
			}
		}

		public float DashingChargePerRing
		{
			get
			{
				return m_parameters.m_dashingChargePerRing;
			}
		}

		public float DashDuration
		{
			get
			{
				return m_parameters.m_dashDuration;
			}
		}

		public float DashingSpeedMultiplier
		{
			get
			{
				return m_parameters.m_dashingSpeedMultiplier;
			}
		}

		public float EnerbeamHangingDistance
		{
			get
			{
				return m_beamController.EnerbeamHangingDistance;
			}
		}

		public float EnerbeamLaunchTime
		{
			get
			{
				return m_beamController.EnerbeamLaunchTime;
			}
		}

		public float EnerbeamInitialPullTime
		{
			get
			{
				return m_beamController.EnerbeamInitialPullTime;
			}
		}

		public float EnerbeamMaxAngle
		{
			get
			{
				return m_beamController.EnerbeamMaxAngle;
			}
		}

		public int MaxNumAdRevives
		{
			get
			{
				return m_parameters.m_numAdRevives;
			}
		}

		public float CooldownTimeBetweenNearMisses
		{
			get
			{
				return m_parameters.m_cooldownTimeBetweenNearMisses;
			}
		}

		public SonicDash.Track.Track CurrentTrack
		{
			get
			{
				if (m_MainTrackMovementController != null && m_MainTrackMovementController.Enabled)
				{
					return m_MainTrackMovementController.TrackRunner.GetCurrentTrack();
				}
				if (m_beamController != null && m_beamController.Enabled)
				{
					return m_beamController.GetCurrentTrack();
				}
				return null;
			}
		}

		public TrackSegment CurrentSegment
		{
			get
			{
				if (m_MainTrackMovementController != null && m_MainTrackMovementController.Enabled)
				{
					return m_MainTrackMovementController.TrackRunner.GetCurrentSegment();
				}
				if (m_beamController != null && m_beamController.Enabled)
				{
					return m_beamController.GetCurrentSegment();
				}
				return null;
			}
		}

		public TrackSegment LastKnownSegment
		{
			get
			{
				if (m_MainTrackMovementController != null && m_MainTrackMovementController.Enabled)
				{
					return m_MainTrackMovementController.TrackRunner.GetCurrentSegment();
				}
				if (m_beamController != null && m_beamController.Enabled)
				{
					return m_beamController.GetCurrentSegment();
				}
				if (m_MainTrackMovementController != null)
				{
					return m_MainTrackMovementController.TrackRunner.GetCurrentSegment();
				}
				if (m_beamController != null)
				{
					return m_beamController.GetCurrentSegment();
				}
				return null;
			}
		}

		public TrackPiece CurrentPiece
		{
			get
			{
				if (m_MainTrackMovementController != null && m_MainTrackMovementController.Enabled)
				{
					return m_MainTrackMovementController.TrackRunner.GetCurrentPiece();
				}
				if (m_beamController != null && m_beamController.Enabled)
				{
					return m_beamController.GetCurrentPiece();
				}
				return null;
			}
		}

		public TrackPiece TargetPiece
		{
			get
			{
				if (m_MainTrackMovementController != null && m_MainTrackMovementController.Enabled)
				{
					return m_MainTrackMovementController.TrackRunner.GetTargetPiece();
				}
				if (m_beamController != null && m_beamController.Enabled)
				{
					return m_beamController.GetCurrentPiece();
				}
				return null;
			}
		}

		public TrackPiece.Lane? CurrentLane
		{
			get
			{
				if (m_MainTrackMovementController != null && m_MainTrackMovementController.Enabled)
				{
					return m_MainTrackMovementController.TrackRunner.GetCurrentLane();
				}
				if (m_beamController != null && m_beamController.Enabled)
				{
					return TrackPiece.Lane.Middle;
				}
				return null;
			}
		}

		public float CurrentSegmentProgression
		{
			get
			{
				if (m_MainTrackMovementController != null && m_MainTrackMovementController.Enabled)
				{
					return m_MainTrackMovementController.TrackRunner.SplineProgress;
				}
				if (m_beamController != null && m_beamController.Enabled)
				{
					return m_beamController.SplineProgress;
				}
				return 0f;
			}
		}

		public Vector3 CurrentPosition
		{
			get
			{
				return base.transform.position;
			}
		}

		public Vector3 PreviousPosition
		{
			get
			{
				return m_previousPosition;
			}
		}

		public float VariableGapProportionOfTotalJumpDistance
		{
			get
			{
				return m_parameters.m_variableGapProportionOfTotalJumpDistance;
			}
		}

		public float JumpTimeLength
		{
			get
			{
				return m_MainTrackMovementController.JumpTimeLength;
			}
		}

		public float JumpHeight
		{
			get
			{
				return m_MainTrackMovementController.JumpHeight;
			}
		}

		public float SpringJumpHeight
		{
			get
			{
				return m_MainTrackMovementController.SpringJumpHeight;
			}
		}

		public float CurrentBaseSpeed
		{
			get
			{
				return TrackRunner.CurrentSpeed;
			}
		}

		public float CurrentActualSpeed
		{
			get
			{
				return TrackRunner.CurrentSpeed * base.MainTrackMovementController.SpeedMultiplier;
			}
		}

		public void GetEnerbeamTransform(out Vector3 enerbeamPosition, out Quaternion enerbeamRotation)
		{
			enerbeamPosition = m_beamController.Runner.m_position;
			enerbeamRotation = m_beamController.Runner.m_orientation;
		}

		public int MaxNumRevives()
		{
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct("Revive");
			for (int i = 0; i < product.GetCostIndexCount(); i++)
			{
				if (product.GetRawCostValue(i) == -1)
				{
					return i;
				}
			}
			return product.GetCostIndexCount();
		}

		public int GetReviveCost(int index)
		{
			if (index >= 0 && index < MaxNumRevives())
			{
				return m_parameters.m_reviveCosts[index];
			}
			return 0;
		}

		public new void SetActive(bool active)
		{
			base.SetActive(active);
			base.AnimationController.Enabled = active;
			base.MainTrackMovementController.Enabled = active;
			if (active)
			{
				Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
				base.MainTrackMovementController.RejoinTrack(currentCharacter.CharacterRigidBody.position, TrackPiece.Lane.Middle);
				m_characterSwapController.Deactivate();
			}
		}

		public void RemoveMainTrackMovementController(SonicDash.Track.Track.Type destinationLevel)
		{
			m_MainTrackMovementController.Enabled = false;
			DisableBeamController();
		}

		public void MoveToBeam()
		{
			m_MainTrackMovementController.Enabled = false;
			EnableBeamController();
			m_beamController.SetUpHanger(TracksManager.Instance.GetTrack(SonicDash.Track.Track.Type.Enerbeam));
			if (m_parameters.m_enerbeamTutorialPage != OverlayPageIdentifier.None && MonoSingleton<FTUEManager>.Instance.ShowEnerbeamTutorial)
			{
				OverlaySystem.Instance.ShowPage(m_parameters.m_enerbeamTutorialPage);
			}
			TracksManager.Instance.RemovePlaceablesNearEndOfEnerbeam();
		}

		public int CalcEnerbeamTrackLength()
		{
			return m_beamController.CalcEnerbeamTrackLength();
		}

		public bool isOverGap()
		{
			if (m_parameters.m_debugInvincible || !base.EnableInput)
			{
				return false;
			}
			return TrackRunner.isOverGap();
		}

		public bool isInAir()
		{
			return m_MainTrackMovementController.IsJumping || m_MainTrackMovementController.IsFallingState;
		}

		public bool isOnRails()
		{
			if (TrackRunner.GetCurrentPiece() != null)
			{
				return TrackRunner.GetCurrentPiece().IsRail;
			}
			return false;
		}

		public bool isOnHighRails()
		{
			if (TrackRunner.TrackType == SonicDash.Track.Track.Type.Rails)
			{
				return isOnRails();
			}
			return false;
		}

		public bool isOnEnerbeam()
		{
			if (m_beamController != null)
			{
				return m_beamController.Enabled;
			}
			return false;
		}

		public void ClearPlaceablesAfterDash()
		{
			for (int i = 0; i < CurrentTrack.m_segments.Count; i++)
			{
				CurrentTrack.BanishPlaceablesAround(CurrentTrack.m_segments[i], CurrentPosition, m_parameters.m_dashEndClearDistance, true, true);
			}
		}

		public void ClearPlaceablesAfterRevive()
		{
			for (int i = 0; i < CurrentTrack.m_segments.Count; i++)
			{
				CurrentTrack.BanishPlaceablesAround(CurrentTrack.m_segments[i], CurrentPosition, m_parameters.m_afterReviveClearDistance, true, true);
			}
		}

		public bool ProtectedAgainst(TrackObstacle.Type obstacle)
		{
			ProtectionAbility.ThreatType threat = ProtectionAbility.ThreatType.None;
			if (obstacle == TrackObstacle.Type.Mine)
			{
				threat = ProtectionAbility.ThreatType.Mine;
			}
			if (obstacle == TrackObstacle.Type.Trap)
			{
				threat = ProtectionAbility.ThreatType.Spike;
			}
			return ProtectedAgainst(threat);
		}

		public bool ProtectedAgainst(Enemy enemy)
		{
			ProtectionAbility.ThreatType threatType = ProtectionAbility.ThreatType.None;
			switch (enemy.m_kind)
			{
			case Enemy.Kind.MotoBug:
				threatType = ProtectionAbility.ThreatType.MotoBug;
				break;
			case Enemy.Kind.Bee:
			case Enemy.Kind.BeeWithAttack:
				threatType = ProtectionAbility.ThreatType.BuzzBomber;
				break;
			case Enemy.Kind.Crab:
				threatType = ProtectionAbility.ThreatType.Crabmeat;
				break;
			default:
				threatType = ProtectionAbility.ThreatType.None;
				break;
			}
			return ProtectedAgainst(threatType);
		}

		public bool ProtectedAgainst(ProtectionAbility.ThreatType threat)
		{
			if (threat == ProtectionAbility.ThreatType.None)
			{
				return false;
			}
			return false;
		}

		private new void Start()
		{
			CharacterParametersOverride componentInChildren = GetComponentInChildren<CharacterParametersOverride>();
			m_parameters = ((!(null == componentInChildren)) ? componentInChildren.m_characterParameters : MonoSingleton<CharacterDefaultParameters>.Instance.m_characterParameters);
			m_rigidBody = GetComponent<Rigidbody>();
			m_rigidBody.interpolation = m_parameters.m_rigidbodyInterpolation;
			base.Start();
			m_MainTrackMovementController.Initialise(this, TrackResourcesManager.Instance.GetSpeedDescriptor());
			m_trackCollision.Initialise(this);
			m_beamController.Initialise(this, TrackResourcesManager.Instance.GetSpeedDescriptor());
			m_animationController.Initialise(this);
			m_invincibility.Initialise(this);
			HLEventDispatch.RegisterInterest("ResetRunning", this);
			HLEventDispatch.RegisterInterest("StartRunning", this, HLEventDispatch.Priority.Highest);
			HLEventDispatch.RegisterInterest("EndRunning", this, HLEventDispatch.Priority.Lowest);
			HLEventDispatch.RegisterInterest("FinishTeamSwap", this);
			HLEventDispatch.RegisterInterest("EnterTunnel", this);
			HLEventDispatch.RegisterInterest("ExitTunnel", this);
			HLEventDispatch.RegisterInterest("ResetToOrigin", this);
			HLEventDispatch.RegisterInterest("CutsceneFinished", this);
			HLEventDispatch.RegisterInterest("TeamSwapCharacterSelected", this);
			HLEventDispatch.RegisterInterest("EndTeamSwap", this);
			if (!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.CharacterProjectorShadows) && m_shadow != null)
			{
				UnityEngine.Object.Destroy(m_shadow);
				m_shadow = null;
			}
		}

		private void OnDestroy()
		{
			m_beamController.Shutdown();
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void FixedUpdate()
		{
			if (!base.Hibernate)
			{
				if (m_MainTrackMovementController != null)
				{
					m_MainTrackMovementController.FixedUpdate(TimeDelta.Delta);
				}
				if (m_beamController != null)
				{
					m_beamController.FixedUpdate(TimeDelta.Delta);
				}
			}
		}

		private void Update()
		{
			if (base.Hibernate)
			{
				if (m_renderableGameObject != null && m_renderableGameObject.activeSelf)
				{
					m_renderableGameObject.SetActive(false);
					m_trackCollision.DisableAllColliders();
					if (m_shadow != null)
					{
						m_shadow.SetActive(false);
					}
				}
				return;
			}
			if (m_renderableGameObject != null && !m_renderableGameObject.activeSelf)
			{
				m_renderableGameObject.SetActive(true);
				m_trackCollision.EnableStandardCollider();
				if (m_shadow != null)
				{
					m_shadow.SetActive(true);
				}
			}
			m_previousPosition = base.transform.position;
			if (MonoSingleton<CharacterAbilityLevels>.Instance != null)
			{
				MonoSingleton<CharacterAbilityLevels>.Instance.CheckAbilityStatus(m_animationController, m_characterDefineType);
			}
			UpdatePowerUpAbilities();
			if (m_MainTrackMovementController != null)
			{
				m_MainTrackMovementController.Update(TimeDelta.Delta);
			}
			if (m_invincibility != null)
			{
				m_invincibility.Update(TimeDelta.Delta);
			}
			if (m_beamController != null)
			{
				m_beamController.Update(TimeDelta.Delta);
			}
			if (m_animationController != null)
			{
				m_animationController.Update();
			}
		}

		private void LateUpdate()
		{
			if (m_beamController != null)
			{
				m_beamController.LateUpdate();
			}
		}

		private void UpdatePowerUpAbilities()
		{
			if (IsInMagnetMode())
			{
				m_magnetModeTimer -= Time.deltaTime;
				if (m_magnetModeTimer < 0f)
				{
					SetMagnetMode(false, Magnetizer.MagneticObject.All);
					HLEventDispatch.GenerateEvent("OnMagnetEnded");
				}
			}
			if (m_flags.isSet(8))
			{
				m_shieldModeTimer -= Time.deltaTime;
				if (m_shieldModeTimer < 0f)
				{
					SetShieldMode(false);
				}
			}
			if (m_flags.isSet(16))
			{
				m_scoreDoublerModeTimer -= Time.deltaTime;
				if (m_scoreDoublerModeTimer < 0f)
				{
					SetScoreDoublerMode(false);
				}
			}
		}

		public void KillPlayer()
		{
			IsAlive = false;
			MonoSingleton<PlayerStats>.Instance.ResetStat(PlayerStats.Stat.DamageAvoidedDistance_Run);
			using (PlayerStateWriter parameter = new PlayerStateWriter("End of Run"))
			{
				HLEventDispatch.GenerateEvent("EndRunning", parameter, "Completed");
			}
		}

		public void GenerateOnPlayerDeathEvent()
		{
			MonoSingleton<PlayerStats>.Instance.ResetStat(PlayerStats.Stat.DamageAvoidedDistance_Run);
			using (PlayerStateWriter parameter = new PlayerStateWriter("OnPlayerDeath"))
			{
				HLEventDispatch.GenerateEvent("OnPlayerDeath", parameter);
			}
		}

		public Transform GetRingExplosionPosition()
		{
			return m_skeletonRoot.transform;
		}

		private void DoStumble()
		{
			m_invincibility.Invincible = true;
			m_animationController.TriggerStumble();
		}

		public void Revive()
		{
			MonoSingleton<PlayerStats>.Instance.ResetStat(PlayerStats.Stat.DamageAvoidedDistance_Run);
			m_invincibility.Invincible = true;
			m_invincibility.JustRespawned = true;
			m_MainTrackMovementController.SetReviveCountDown();
			m_magnetModeTimer = 0f;
			m_shieldModeTimer = 0f;
			m_scoreDoublerModeTimer = 0f;
			m_scoreDoublerModeMaxTimeInverse = 0f;
		}

		public void BreakCombo(bool isDead)
		{
			if (!MonoSingleton<UnbreakableComboController>.Instance.CharacterHasUnbreakableCombo(m_characterDefineType))
			{
				MonoSingleton<Combo>.Instance.BreakCombo();
			}
			else
			{
				if (MonoSingleton<Combo>.Instance.ComboCount <= 0)
				{
					return;
				}
				if (!isDead)
				{
					OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_combo_protected);
				}
				else if (isDead && m_MainTrackMovementController.isAbleToResurrect())
				{
					OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_combo_protected);
					MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.ProtectedCombo();
					if (base.MainTrackMovementController.IsDeadState)
					{
						MonoSingleton<Combo>.Instance.PauseTimer();
					}
				}
			}
		}

		public void TakeSoftHit(bool tripForwardIfDeath)
		{
			MonoSingleton<PlayerStats>.Instance.ResetStat(PlayerStats.Stat.DamageAvoidedDistance_Run);
			BreakCombo(false);
			if (IsInShieldMode())
			{
				BreakShield();
				DoStumble();
			}
			else if (MonoSingleton<Scoring>.Instance.CurrentHeldRings > 0)
			{
				DoStumble();
				MonoSingleton<RingExplosion>.Instance.TriggerRingLoss(MonoSingleton<Scoring>.Instance.CurrentHeldRings);
				SpriteInstance instance;
				BankDroppedRingsBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<BankDroppedRingsBehaviour>(out instance);
				if ((bool)equippedBehaviour)
				{
					int NumRingsToBank = (int)((float)MonoSingleton<Scoring>.Instance.CurrentHeldRings * equippedBehaviour.GetMultiplier(instance));
					if (NumRingsToBank != 0)
					{
						MonoSingleton<Scoring>.Instance.BankRingsAmount(NumRingsToBank);
						instance.SetEffectActive(true);
						OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.sprite_ingame_feedback, delegate(OverlayPage page)
						{
							((SpriteBehaviourOverlay)page).SetUpRingsBankedOverlay(instance.DisplayImage, instance.Parent.PrimaryColour, NumRingsToBank);
						});
					}
				}
				MonoSingleton<Scoring>.Instance.ResetCurrentHeldRings();
			}
			else
			{
				m_MainTrackMovementController.TriggerDeathState(tripForwardIfDeath);
			}
		}

		public bool IsDebugInvincible()
		{
			return m_parameters.m_debugInvincible;
		}

		public void SetShieldActive(bool active)
		{
			if ((bool)m_shieldObject)
			{
				m_shieldObject.SetActive(active);
			}
		}

		private void OnDrawGizmos()
		{
			if (!Camera.current.orthographic && TrackRunner != null)
			{
				if (Application.isPlaying && Time.realtimeSinceStartup > 2f)
				{
					TrackRunner.DrawGizmos();
				}
				Gizmos.color = Color.white;
				Gizmos.DrawWireSphere(base.transform.position, 0.1f);
			}
		}

		private void Event_ResetToOrigin(Matrix4x4 resetTransform)
		{
			Matrix4x4 matrix = resetTransform * base.transform.localToWorldMatrix;
			RigidbodyInterpolation interpolation = base.CharacterRigidBody.interpolation;
			base.CharacterRigidBody.interpolation = RigidbodyInterpolation.None;
			base.transform.position = Vector3Extensions.ExtractTranslationFromMatrix(ref matrix);
			base.transform.rotation = QuaternionExtensions.ExtractRotationFromMatrix(ref matrix);
			base.MainTrackMovementController.ResetToOrigin(resetTransform);
			m_MainTrackMovementController.TrackRunner.RecalculatePosition(base.transform.position);
			base.CharacterRigidBody.interpolation = interpolation;
		}

		private void Event_ResetRunning()
		{
			m_beamController.Reset();
		}

		private void Event_StartRunning()
		{
			base.transform.position = Vector3.zero;
			base.transform.rotation = Quaternion.identity;
			m_flags = 0;
			TrackPiece.Lane startLane = MonoSingleton<Team>.Instance.getStartLane(this);
			m_MainTrackMovementController.Reset(Vector3.zero, startLane, TrackResourcesManager.Instance.GetSpeedDescriptor());
			m_trackCollision.Reset();
			m_beamController.Initialise(this, TrackResourcesManager.Instance.GetSpeedDescriptor());
			m_animationController.Reset();
			m_invincibility.Reset();
			m_characterSwapController.Deactivate();
			base.EnableInput = true;
			IsAlive = true;
			base.Hibernate = startLane != TrackPiece.Lane.Middle;
			m_renderableGameObject.transform.position = Vector3.zero;
			SetShieldActive(false);
			MonoSingleton<BonusReviveController>.Instance.Reset(GetCharacterType());
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			m_MainTrackMovementController.Enabled = false;
			DisableBeamController();
			m_animationController.Reset();
			m_magnetModeTimer = 0f;
			m_shieldModeTimer = 0f;
			m_scoreDoublerModeTimer = 0f;
			m_scoreDoublerModeMaxTimeInverse = 0f;
		}

		private void Event_FinishTeamSwap()
		{
			base.EnableInput = true;
			m_MainTrackMovementController.TrackRunner.IncreaseSpeed = true;
		}

		private void Event_EnterTunnel()
		{
			m_animationController.EnterTunnel();
		}

		private void Event_ExitTunnel()
		{
			m_animationController.ExitTunnel();
		}

		private void Event_CutsceneFinished()
		{
			m_MainTrackMovementController.TriggerLeaveIntro();
		}

		private void Event_TeamSwapCharacterSelected()
		{
			m_MainTrackMovementController.TriggerLeaveIntro();
		}

		private void Event_EndTeamSwap()
		{
			IsAlive = true;
		}

		private void SplinePoolTraversalFinished()
		{
			m_MainTrackMovementController.TriggerRailGrinding();
		}

		private void DirectionalSpringTraversalFinished()
		{
			m_MainTrackMovementController.Enabled = true;
			DisableBeamController();
		}

		public void EnerbeamFinished()
		{
			m_MainTrackMovementController.Enabled = true;
			DisableBeamController();
			m_MainTrackMovementController.TriggerFalling();
			m_MainTrackMovementController.RejoinTrack(base.transform.position, TrackPiece.Lane.Any);
			if (MonoSingleton<FTUEManager>.Instance.ShowEnerbeamTutorial)
			{
				OverlaySystem.Instance.HidePage(m_parameters.m_enerbeamTutorialPage);
			}
			MonoSingleton<FTUEManager>.Instance.CompleteEnerbeamTutorial();
			StartCoroutine(WaitForRejoinTrack());
		}

		public void EnterHighRails()
		{
			StartCoroutine(WaitForEnterHighRails());
		}

		private IEnumerator WaitForEnterHighRails()
		{
			while (!isOnRails())
			{
				yield return null;
			}
			while (isOnHighRails())
			{
				yield return null;
			}
			StartCoroutine(WaitForRejoinTrack());
		}

		private IEnumerator WaitForRejoinTrack()
		{
			yield return new WaitForSeconds(0.1f);
			while (isInAir())
			{
				yield return null;
			}
			MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.Touchdown, 1f);
			LightingManager.Instance.SetCloudsActive(false);
		}

		private void EnableBeamController()
		{
			m_beamController.Enabled = true;
			SimpleGestureMonitor.Instance.RequestGyroEnabled();
		}

		private void DisableBeamController()
		{
			m_beamController.Enabled = false;
			SimpleGestureMonitor.Instance.RequestGyroDisabled();
		}

		private void OnTriggerEnter(Collider collider)
		{
			if (CurrentTrack != null)
			{
				m_trackCollision.OnTriggerEnter(collider);
			}
		}

		public void SetMagnetMode(bool activate, Magnetizer.MagneticObject magnetType)
		{
			float num = 0f;
			if (magnetType == Magnetizer.MagneticObject.Rings || magnetType == Magnetizer.MagneticObject.All)
			{
				SpriteInstance instance;
				RingMagnetDurationBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<RingMagnetDurationBehaviour>(out instance);
				if ((bool)equippedBehaviour)
				{
					num = equippedBehaviour.GetExtraDuration(instance);
					instance.SetEffectActive(activate);
				}
			}
			m_flags.set(4, activate);
			if (activate)
			{
				base.AnimationController.MagnetCollect();
				HLEventDispatch.GenerateEvent("OnMagnetActivated", magnetType);
				m_magnetModeTimer = m_parameters.m_magnetModeDuration + num;
			}
			else
			{
				base.AnimationController.MagnetExpire();
			}
		}

		public void SetShieldMode(bool activate)
		{
			float num = 0f;
			SpriteInstance instance;
			ShieldDurationBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<ShieldDurationBehaviour>(out instance);
			if ((bool)equippedBehaviour)
			{
				instance.SetEffectActive(activate);
				num = equippedBehaviour.GetExtraDuration(instance);
			}
			m_flags.set(8, activate);
			SetShieldActive(activate);
			if (activate)
			{
				base.AnimationController.ShieldCollect();
				m_shieldModeTimer = m_parameters.m_shieldModeDuration + num;
			}
			else
			{
				base.AnimationController.ShieldExpire();
			}
		}

		public void BreakShield()
		{
			m_shieldModeTimer = Mathf.Min(m_shieldModeTimer, m_parameters.m_shieldBreakTime);
		}

		public void SetScoreDoublerMode(bool activate)
		{
			float num = 0f;
			SpriteInstance instance;
			TwoTimesMultiplierDurationBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<TwoTimesMultiplierDurationBehaviour>(out instance);
			if ((bool)equippedBehaviour)
			{
				instance.SetEffectActive(activate);
				num = equippedBehaviour.GetDurationFactor(instance);
			}
			m_flags.set(16, activate);
			if (activate)
			{
				base.AnimationController.ScoreDoublerCollect();
				m_scoreDoublerModeTimer = m_parameters.m_scoreDoublerModeDuration + num;
				m_scoreDoublerModeMaxTimeInverse = 1f / m_scoreDoublerModeTimer;
				HLEventDispatch.GenerateEvent("DoubleScoreModeStarted");
			}
			else
			{
				base.AnimationController.ScoreDoublerExpire();
				HLEventDispatch.GenerateEvent("DoubleScoreModeEnded");
			}
		}

		public bool IsInSmashMode()
		{
			return m_flags.isSet(2);
		}

		public bool IsInMagnetMode()
		{
			return m_flags.isSet(4);
		}

		public bool IsInShieldMode()
		{
			return m_flags.isSet(8);
		}

		public bool IsInScoreDoublerMode()
		{
			return m_flags.isSet(16);
		}
	}
}
