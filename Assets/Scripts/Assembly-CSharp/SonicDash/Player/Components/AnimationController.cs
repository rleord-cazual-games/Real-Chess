using System;
using System.Collections.Generic;
using SonicDash.Cameras;
using UnityEngine;

namespace SonicDash.Player.Components
{
	[Serializable]
	public class AnimationController
	{
		private enum TrackType
		{
			Main = 0,
			Rails = 1,
			Enerbeam = 2
		}

		private TrackType m_currentTrackType;

		private Character m_character;

		private AnimationControllerParameters m_parameters;

		private float m_abilityLevel;

		private int m_reset = Animator.StringToHash("On_Reset");

		private int m_jumpHash = Animator.StringToHash("Enable_Jump");

		private int m_speedHash = Animator.StringToHash("Speed_Value");

		private int m_rollHash = Animator.StringToHash("Enable_Roll");

		private int m_rollTriggerHash = Animator.StringToHash("On_Roll");

		private int m_rollPFXHash = Animator.StringToHash("On_Roll_PFX");

		private int m_rollStartHash = Animator.StringToHash("On_RollStart_PFX");

		private int m_directionHash = Animator.StringToHash("Direction_Value");

		private int m_landHash = Animator.StringToHash("On_Land");

		private int m_slamHash = Animator.StringToHash("On_Slam");

		private int m_slamEndHash = Animator.StringToHash("On_SlamEnd");

		private int m_deathRebound = Animator.StringToHash("On_Death_Rebound");

		private int m_deathFinish = Animator.StringToHash("On_Death");

		private int m_onRevive = Animator.StringToHash("On_Revive");

		private int m_deathTrip = Animator.StringToHash("On_Death_Trip");

		private int m_railGlide = Animator.StringToHash("Enable_Grind");

		private int m_celebrate = Animator.StringToHash("On_Celebrate");

		private int m_falling = Animator.StringToHash("Falling_Value");

		private int m_onGoingToRails = Animator.StringToHash("On_GoingToRails");

		private int m_railsHop = Animator.StringToHash("On_Rail_Hop");

		private int m_smashMode = Animator.StringToHash("On_Dash_Kill");

		private int m_rewind = Animator.StringToHash("Rewind");

		private int m_railJump = Animator.StringToHash("Enable_Rail_Jump");

		private int m_stumble = Animator.StringToHash("On_Stumble");

		private int m_springJump = Animator.StringToHash("Spring_Jump_Value");

		private int m_springToGround = Animator.StringToHash("Enable_Spring_To_Ground");

		private int m_onRunIntoGap = Animator.StringToHash("On_Run_Into_Gap");

		private int m_intro = Animator.StringToHash("On_Intro");

		private int m_introShort = Animator.StringToHash("On_Intro_Short");

		private int m_enterDashing = Animator.StringToHash("On_EnterDashing");

		private int m_exitDashing = Animator.StringToHash("On_ExitDashing");

		private int m_dashing = Animator.StringToHash("Enable_Dashing");

		private int m_dashingEnding = Animator.StringToHash("Enable_DashingEnding");

		private int m_protectedCombo = Animator.StringToHash("On_Protected_Combo");

		private int m_transitionRun = Animator.StringToHash("Enable_Transition_Run");

		private int m_killMotoBug = Animator.StringToHash("On_Kill_MotoBug");

		private int m_killCrab = Animator.StringToHash("On_Kill_Crab");

		private int m_killBee = Animator.StringToHash("On_Kill_Bee");

		private int m_killBeeAttack = Animator.StringToHash("On_Kill_BeeAttack");

		private int m_killMine = Animator.StringToHash("On_Kill_Mine");

		private int m_onEnableEnerbeam = Animator.StringToHash("On_Enable_Enerbeam");

		private int m_onDisableEnerbeam = Animator.StringToHash("On_Disable_Enerbeam");

		private int m_enerbeamDirection = Animator.StringToHash("Enerbeam_Direction_Value");

		private int m_onRingCollect = Animator.StringToHash("On_Ring_Collect");

		private int m_onOrbCollect = Animator.StringToHash("On_Orb_Collect");

		private int m_onMagnetCollect = Animator.StringToHash("On_Magnet_Collect");

		private int m_onMagnetExpire = Animator.StringToHash("On_Magnet_Expire");

		private int m_onShieldCollect = Animator.StringToHash("On_Shield_Collect");

		private int m_onShieldExpire = Animator.StringToHash("On_Shield_Expire");

		private int m_onSmashCollect = Animator.StringToHash("On_Smash_Collect");

		private int m_onSmashExpire = Animator.StringToHash("On_Smash_Expire");

		private int m_onScoreDoublerCollect = Animator.StringToHash("On_ScoreDoubler_Collect");

		private int m_onScoreDoublerExpire = Animator.StringToHash("On_ScoreDoubler_Expire");

		private int m_onLargeRingsCollect = Animator.StringToHash("On_Large_Rings_Collect");

		private int m_onSmallRingsCollect = Animator.StringToHash("On_Small_Rings_Collect");

		private int m_onRSRCollect = Animator.StringToHash("On_RSR_Collect");

		private int m_onHooped = Animator.StringToHash("On_Hooped");

		private int m_onForceTailsRevive = Animator.StringToHash("On_Force_Tails_Revive");

		private int m_onBonusAbility1Unlocked = Animator.StringToHash("On_Bonus_Ability_1_Unlocked");

		private int m_onBonusAbility2Unlocked = Animator.StringToHash("On_Bonus_Ability_2_Unlocked");

		private int m_upgradableAbilityLevel = Animator.StringToHash("Upgradable_Ability_Level");

		private int m_onBankRings = Animator.StringToHash("On_Bank_Rings");

		private int m_amountBankRings = Animator.StringToHash("Amount_Bank_Rings");

		private int m_passedMotoBug = Animator.StringToHash("On_PassedMotoBug");

		private int m_onEnterTunnel = Animator.StringToHash("On_EnterTunnel");

		private int m_onExitTunnel = Animator.StringToHash("On_ExitTunnel");

		private int m_enableTrack = Animator.StringToHash("EnableTrack");

		private int m_enableRails = Animator.StringToHash("EnableRails");

		private int m_enableBeam = Animator.StringToHash("EnableBeam");

		private int m_tailsReviveAbilityTrigger = Animator.StringToHash("On_Tails_Ability");

		[SerializeField]
		private List<Animator> m_animator;

		[SerializeField]
		private Animator[] m_prefabAnimatorsToSpawn;

		private bool m_prefabAnimatorsSpawned;

		public bool Enabled { get; set; }

		public float ReviveFromGapAnimDuration
		{
			get
			{
				return m_parameters.m_reviveFromGapAnimationLength;
			}
		}

		public float ReviveFromGroundAnimDuration
		{
			get
			{
				return m_parameters.m_reviveFromGroundAnimationLength;
			}
		}

		public void Initialise(Character character)
		{
			if (!m_prefabAnimatorsSpawned)
			{
				if (m_prefabAnimatorsToSpawn != null)
				{
					for (int i = 0; i < m_prefabAnimatorsToSpawn.Length; i++)
					{
						Animator animator = UnityEngine.Object.Instantiate(m_prefabAnimatorsToSpawn[i]);
						animator.transform.parent = character.transform;
						animator.transform.localPosition = Vector3.zero;
						animator.transform.localRotation = Quaternion.identity;
						m_animator.Add(animator);
					}
				}
				m_prefabAnimatorsSpawned = true;
			}
			AnimationControllerParametersOverride componentInChildren = character.GetComponentInChildren<AnimationControllerParametersOverride>();
			m_parameters = ((!(null == componentInChildren)) ? componentInChildren.m_animationParameters : MonoSingleton<CharacterDefaultParameters>.Instance.m_animationControllerParameters);
			m_character = character;
			Enabled = true;
			for (int j = 0; j < m_animator.Count; j++)
			{
				if (m_animator[j] != null)
				{
					m_animator[j].logWarnings = false;
				}
			}
			Reset();
		}

		public void Update()
		{
			if (!Enabled || null == m_character || m_character.TrackRunner == null)
			{
				return;
			}
			if (!m_character.isOnRails() && m_character.TrackRunner.ChangingLanes && m_parameters.m_leanCurve != null)
			{
				float changingLaneProgress = m_character.TrackRunner.ChangingLaneProgress;
				float num = m_parameters.m_leanCurve.Evaluate(changingLaneProgress);
				if (m_character.TrackRunner.ChangingLanesDirection == TrackRunner.Direction.Left)
				{
					num = 0f - num;
				}
				SetDirection(num);
			}
			else
			{
				SetDirection(0f);
			}
			if (m_character.isOnEnerbeam())
			{
				SetTrackType(TrackType.Enerbeam);
			}
			else if (m_character.isOnRails())
			{
				SetTrackType(TrackType.Rails);
			}
			else
			{
				SetTrackType(TrackType.Main);
			}
			float currentSpeed = m_character.TrackRunner.CurrentSpeed;
			float x = m_character.TrackRunner.Orientation.eulerAngles.x;
			currentSpeed *= m_parameters.m_gradientAnimationMultiplier.Evaluate(x);
			SetSpeedProgress(currentSpeed);
		}

		private void SetTrackType(TrackType trackType)
		{
			if (m_currentTrackType != trackType)
			{
				SetBool(m_enableBeam, trackType == TrackType.Enerbeam);
				SetBool(m_enableRails, trackType == TrackType.Rails);
				SetBool(m_enableTrack, trackType == TrackType.Main);
				m_currentTrackType = trackType;
			}
		}

		public void Reset()
		{
			SetDirection(0f);
			ExitJump();
			ExitRoll();
			TriggerExitDashing();
			ExitRailGlide();
			ExitRailJump();
			LeaveEnerbeam();
			DisableTransitionRun();
			ExitRewind();
			ExitTunnel();
			LightingManager.Instance.SetCloudsActive(false);
			SetTrigger(m_reset);
		}

		public void TriggerLanding()
		{
			ExitJump();
			SetTrigger(m_landHash);
		}

		public void TriggerRailsHop()
		{
			SetTrigger(m_railsHop);
		}

		public void TriggerSlam()
		{
			SetTrigger(m_slamHash);
		}

		public void TriggerSlamEnd()
		{
			SetTrigger(m_slamEndHash);
		}

		public void TriggerSmashModeKill()
		{
			SetTrigger(m_smashMode);
		}

		public void TriggerKillMotoBug()
		{
			SetTrigger(m_killMotoBug);
		}

		public void TriggerKillCrab()
		{
			SetTrigger(m_killCrab);
		}

		public void TriggerKillBee()
		{
			SetTrigger(m_killBee);
		}

		public void TriggerKillBeeAttack()
		{
			SetTrigger(m_killBeeAttack);
		}

		public void TriggerKillMine()
		{
			SetTrigger(m_killMine);
			CameraWobble.WobbleCamera(5f);
		}

		public void EnterRoll()
		{
			SetBool(m_rollHash, true);
			SetTrigger(m_rollTriggerHash);
			SetTrigger(m_rollStartHash);
			SetTrigger(m_rollPFXHash);
		}

		public void ExitRoll()
		{
			SetBool(m_rollHash, false);
		}

		public void TriggerRollPFX()
		{
			SetTrigger(m_rollPFXHash);
		}

		public void EnterJump()
		{
			SetBool(m_jumpHash, true);
		}

		public void ExitJump()
		{
			SetBool(m_jumpHash, false);
		}

		public void EnterRailJump()
		{
			SetBool(m_railJump, true);
		}

		public void ExitRailJump()
		{
			SetBool(m_railJump, false);
		}

		public void EnterRailGlide()
		{
			SetBool(m_railGlide, true);
		}

		public void ExitRailGlide()
		{
			SetBool(m_railGlide, false);
		}

		public void TriggerReboundDeath()
		{
			SetTrigger(m_deathRebound);
		}

		public void TriggerTripDeath()
		{
			SetTrigger(m_deathTrip);
		}

		public void TriggerDeathFinish()
		{
			SetTrigger(m_deathFinish);
		}

		public void TriggerCelebration()
		{
			SetTrigger(m_celebrate);
		}

		public void TriggerStumble()
		{
			SetTrigger(m_stumble);
		}

		public void SetSpringToGround(bool springToGorund)
		{
			SetBool(m_springToGround, springToGorund);
		}

		public void SetSpeedProgress(float speedProgress)
		{
			SetFloat(m_speedHash, speedProgress);
		}

		public void SetFall(float fallProgress)
		{
			SetFloat(m_falling, fallProgress);
		}

		private void SetDirection(float dir)
		{
			SetFloat(m_directionHash, dir);
		}

		public void EnterRewind()
		{
			SetBool(m_rewind, true);
		}

		public void ExitRewind()
		{
			SetBool(m_rewind, false);
		}

		public void TriggerEnterDashing()
		{
			SetTrigger(m_enterDashing);
			SetBool(m_dashing, true);
		}

		public void TriggerExitDashing()
		{
			SetTrigger(m_exitDashing);
			SetBool(m_dashing, false);
			SetBool(m_dashingEnding, false);
		}

		public void EndingDashing()
		{
			SetBool(m_dashingEnding, true);
		}

		public void ProtectedCombo()
		{
			SetTrigger(m_protectedCombo);
		}

		public void SetSpringJumpValue(float value)
		{
			SetFloat(m_springJump, value);
		}

		public void TriggerIntro(bool shortVersion)
		{
			SetTrigger((!shortVersion) ? m_intro : m_introShort);
		}

		public void TriggerFallIntoGap()
		{
			SetTrigger(m_onRunIntoGap);
		}

		public void EnableTransitionRun()
		{
			SetBool(m_transitionRun, true);
		}

		public void DisableTransitionRun()
		{
			SetBool(m_transitionRun, false);
		}

		public void JumpOnEnerbeam()
		{
			SetBool(m_onEnableEnerbeam, true);
			SetBool(m_onDisableEnerbeam, false);
			SetFloat(m_enerbeamDirection, 0f);
		}

		public void SetEnerbeamDirection(float direction)
		{
			SetFloat(m_enerbeamDirection, direction);
		}

		public void LeaveEnerbeam()
		{
			SetBool(m_onEnableEnerbeam, false);
			SetBool(m_onDisableEnerbeam, true);
			SetFloat(m_enerbeamDirection, 0f);
		}

		public void MagnetCollect()
		{
			SetBool(m_onMagnetCollect, true);
			SetBool(m_onMagnetExpire, false);
		}

		public void MagnetExpire()
		{
			SetBool(m_onMagnetCollect, false);
			SetBool(m_onMagnetExpire, true);
		}

		public void ShieldCollect()
		{
			SetBool(m_onShieldCollect, true);
			SetBool(m_onShieldExpire, false);
		}

		public void ShieldExpire()
		{
			SetBool(m_onShieldCollect, false);
			SetBool(m_onShieldExpire, true);
		}

		public void SmashCollect()
		{
			SetBool(m_onSmashCollect, true);
			SetBool(m_onSmashExpire, false);
		}

		public void SmashExpire()
		{
			SetBool(m_onSmashCollect, false);
			SetBool(m_onSmashExpire, true);
		}

		public void ScoreDoublerCollect()
		{
			SetBool(m_onScoreDoublerCollect, true);
			SetBool(m_onScoreDoublerExpire, false);
		}

		public void ScoreDoublerExpire()
		{
			SetBool(m_onScoreDoublerCollect, false);
			SetBool(m_onScoreDoublerExpire, true);
		}

		public void RingCollected()
		{
			SetTrigger(m_onRingCollect);
		}

		public void OrbCollected()
		{
			SetTrigger(m_onOrbCollect);
		}

		public void LargeRingsCollect()
		{
			SetTrigger(m_onLargeRingsCollect);
		}

		public void SmallRingsCollect()
		{
			SetTrigger(m_onSmallRingsCollect);
		}

		public void RSRCollect()
		{
			SetTrigger(m_onRSRCollect);
		}

		public void BankRings(int ringsBanking)
		{
			SetFloat(m_amountBankRings, ringsBanking);
			SetTrigger(m_onBankRings);
		}

		public void OnBonusAbility1Unlocked()
		{
			SetBool(m_onBonusAbility1Unlocked, true);
		}

		public void OnBonusAbility2Unlocked()
		{
			SetBool(m_onBonusAbility2Unlocked, true);
		}

		public void UpgradableAbilityLevel(float f)
		{
			if (f != m_abilityLevel)
			{
				SetFloat(m_upgradableAbilityLevel, f);
				m_abilityLevel = f;
			}
		}

		public void Hooped()
		{
			SetTrigger(m_onHooped);
		}

		public void Revive()
		{
			SetTrigger(m_onRevive);
		}

		public void GoingToRails()
		{
			SetTrigger(m_onGoingToRails);
		}

		public void PassedMotoBug()
		{
			SetTrigger(m_passedMotoBug);
		}

		public void EnterTunnel()
		{
			SetTrigger(m_onEnterTunnel);
		}

		public void ExitTunnel()
		{
			SetTrigger(m_onExitTunnel);
		}

		public void SetTailsReviveTrigger()
		{
			SetTrigger(m_tailsReviveAbilityTrigger);
		}

		public void TriggerForceTailsRevive()
		{
			SetTrigger(m_onForceTailsRevive);
		}

		private void SetFloat(int hash, float val)
		{
			for (int i = 0; i < m_animator.Count; i++)
			{
				if (m_animator[i] != null)
				{
					m_animator[i].SetFloat(hash, val);
				}
			}
		}

		private void SetBool(int hash, bool val)
		{
			for (int i = 0; i < m_animator.Count; i++)
			{
				if (m_animator[i] != null)
				{
					m_animator[i].SetBool(hash, val);
				}
			}
		}

		private void SetTrigger(int hash)
		{
			for (int i = 0; i < m_animator.Count; i++)
			{
				if (m_animator[i] != null)
				{
					m_animator[i].SetTrigger(hash);
				}
			}
		}
	}
}
