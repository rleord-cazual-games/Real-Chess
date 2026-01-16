using System;
using System.Collections;
using SonicDash.Player;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Boss
{
	public class BossMineController : MonoBehaviour
	{
		[Serializable]
		protected class EffectsReferences
		{
			[SerializeField]
			public AudioSource m_soundEffect;

			[SerializeField]
			public ParticleSystem m_particleEffect;
		}

		private Collider m_collider;

		private Vector3 m_currentQueueOffset = Vector3.zero;

		[SerializeField]
		private EffectsReferences m_onCreate;

		[SerializeField]
		private EffectsReferences m_onLower;

		[SerializeField]
		private EffectsReferences m_onLand;

		[SerializeField]
		private EffectsReferences m_onExpire;

		[SerializeField]
		protected GameObject m_renderableGameObject;

		[SerializeField]
		protected MeshRenderer m_shadow;

		[SerializeField]
		private float ShadowZOffset;

		[SerializeField]
		private AnimationCurve m_shadowScaleCurve;

		public Transform SourceBoss { get; set; }

		public Vector3 SourceBossOffset { get; set; }

		public LightweightTransform MineDestination { get; set; }

		public BossEggmanBehaviour BossBehaviour { get; set; }

		public TrackPiece.Lane Lane { get; set; }

		private void Awake()
		{
			m_collider = GetComponent<Collider>();
			m_collider.enabled = false;
			HLEventDispatch.RegisterInterest("ResetToOrigin", this);
			SetShadowEnabled(false);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		public void EnableCollider()
		{
			m_collider.enabled = true;
		}

		public void DisableCollider()
		{
			m_collider.enabled = false;
		}

		public void OnHitCharacter()
		{
			base.gameObject.SetActive(false);
			MonoSingleton<BossLoader>.Instance.CurrentBoss.EffectsController.TriggerPlayerTakesHit();
		}

		public void StartFiring(float firingDuration, float stagingHeight, float fallToGroundDuration, float timeToDodgeMine, Vector3 firingRotations, float rotationTime, AnimationCurve rotationCurve1, AnimationCurve rotationCurve2, Vector3 stagingQueueOffset, float stagingQueueSmoothingTime)
		{
			StartCoroutine(StartFiringCoroutine(firingDuration, stagingHeight, fallToGroundDuration, timeToDodgeMine, stagingQueueOffset, stagingQueueSmoothingTime));
			StartCoroutine(StartRotation(firingRotations, rotationTime, rotationCurve1, rotationCurve2));
		}

		private IEnumerator StartRotation(Vector3 firingRotations, float rotationTime, AnimationCurve animationRotationProgress1, AnimationCurve animationRotationProgress2)
		{
			Vector3 originalRotation = m_renderableGameObject.transform.localRotation.eulerAngles;
			float rotationTimeRecip = 1f / rotationTime;
			float progress = 0f;
			float randomValue = UnityEngine.Random.value;
			while (progress <= 1f)
			{
				progress += Time.deltaTime * rotationTimeRecip;
				float curveValue1 = animationRotationProgress1.Evaluate(progress);
				float curveValue2 = animationRotationProgress2.Evaluate(progress);
				float lerpValue = Mathf.Lerp(curveValue1, curveValue2, randomValue);
				Vector3 eulerRotation = Vector3.Lerp(firingRotations, originalRotation, lerpValue);
				m_renderableGameObject.transform.localRotation = Quaternion.Euler(eulerRotation);
				yield return null;
			}
		}

		private IEnumerator StartFiringCoroutine(float durationToStagingArea, float stagingHeight, float fallToGroundDuration, float timeToDodgeMine, Vector3 stagingQueueOffset, float stagingQueueSmoothingTime)
		{
			TriggerEffects(m_onCreate);
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			float stagingZDistanceFromSonic = currentCharacter.CurrentBaseSpeed * timeToDodgeMine;
			Vector3 bossLocation = SourceBoss.transform.position + SourceBossOffset;
			Vector3 stagingOffsetFromBoss = Vector3.zero;
			stagingOffsetFromBoss.x = MineDestination.Location.x - bossLocation.x;
			stagingOffsetFromBoss.y = MineDestination.Location.y + stagingHeight;
			stagingOffsetFromBoss.z = currentCharacter.transform.position.z + stagingZDistanceFromSonic - bossLocation.z;
			float progress = 0f;
			float durationToStagingAreaRecip = 1f / durationToStagingArea;
			Vector3 startOffsetNoZ = bossLocation;
			startOffsetNoZ.z = 0f;
			m_currentQueueOffset = stagingQueueOffset * BossBehaviour.WeaponController.GetPositionInStagingQueue(this, Lane);
			Vector3 queueOffsetVelocity = Vector2.zero;
			Vector3 originalShadowScale = ((!(m_shadow != null)) ? Vector3.zero : m_shadow.transform.localScale);
			Vector3 newLocation = base.transform.position;
			while (progress <= 1f)
			{
				progress += Time.deltaTime * durationToStagingAreaRecip;
				Vector3 bossSourcePosition = startOffsetNoZ;
				bossSourcePosition.z = BossBehaviour.MovementController.Runner.Position.z;
				float normalisedProgress = Mathf.Clamp01(progress);
				newLocation = Vector3.Lerp(startOffsetNoZ, stagingOffsetFromBoss, normalisedProgress);
				newLocation.z += bossSourcePosition.z;
				newLocation += m_currentQueueOffset;
				base.transform.position = newLocation;
				base.transform.localScale = Vector3.one * normalisedProgress;
				yield return null;
			}
			float dropStartZPosition = 0f;
			do
			{
				yield return null;
				m_currentQueueOffset = Vector3.SmoothDamp(target: stagingQueueOffset * BossBehaviour.WeaponController.GetPositionInStagingQueue(this, Lane), current: m_currentQueueOffset, currentVelocity: ref queueOffsetVelocity, smoothTime: stagingQueueSmoothingTime);
				newLocation = Vector3.forward * BossBehaviour.MovementController.Runner.Position.z + stagingOffsetFromBoss;
				newLocation += m_currentQueueOffset;
				base.transform.position = newLocation;
				dropStartZPosition = MineDestination.Location.z - currentCharacter.CurrentBaseSpeed * fallToGroundDuration;
				if (currentCharacter.CurrentActualSpeed < 0.001f)
				{
					TriggerEffects(m_onExpire);
					BossBehaviour.WeaponController.DestroyMineController(this, 3f);
					m_renderableGameObject.gameObject.SetActive(false);
					yield break;
				}
			}
			while (newLocation.z < dropStartZPosition);
			TriggerEffects(m_onLower);
			SetShadowEnabled(true);
			BossBehaviour.WeaponController.RemoveFromStagingQueue(this);
			progress = 0f;
			float fallDurationRecip = 1f / fallToGroundDuration;
			while (progress <= 1f)
			{
				progress += Time.deltaTime * fallDurationRecip;
				newLocation = Vector3.forward * BossBehaviour.MovementController.Runner.Position.z + stagingOffsetFromBoss;
				newLocation += m_currentQueueOffset;
				Vector3 actualPosition = Vector3.Lerp(newLocation, MineDestination.Location, progress * progress);
				actualPosition.z = Mathf.Min(MineDestination.Location.z, newLocation.z);
				base.transform.position = actualPosition;
				if (m_shadow != null)
				{
					float num = m_shadowScaleCurve.Evaluate(progress);
					m_shadow.transform.localScale = originalShadowScale * num;
					m_shadow.transform.position = MineDestination.Location + MineDestination.Up * ShadowZOffset;
				}
				yield return null;
			}
			base.transform.position = MineDestination.Location;
			TriggerEffects(m_onLand);
			EnableCollider();
		}

		protected void SetShadowEnabled(bool enabled)
		{
			if (m_shadow != null)
			{
				m_shadow.gameObject.SetActive(enabled);
			}
		}

		protected void TriggerEffects(EffectsReferences effects)
		{
			if (effects != null)
			{
				if (effects.m_soundEffect != null)
				{
					effects.m_soundEffect.Play();
				}
				if (effects.m_particleEffect != null)
				{
					effects.m_particleEffect.Play();
				}
			}
		}

		protected void Event_ResetToOrigin(Matrix4x4 resetTransform)
		{
			Vector3 vector = Vector3Extensions.ExtractTranslationFromMatrix(ref resetTransform);
			base.transform.localPosition += vector;
			LightweightTransform mineDestination = MineDestination;
			mineDestination.Location += vector;
			MineDestination = mineDestination;
		}
	}
}
