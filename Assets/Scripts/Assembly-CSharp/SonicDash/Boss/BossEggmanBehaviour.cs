using System.Collections;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.Objects;
using SonicDash.Player;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using UnityEngine;

namespace SonicDash.Boss
{
	public class BossEggmanBehaviour : MonoBehaviour
	{
		private class FiredMineData
		{
			public BossMine m_mineObject;

			public float m_mineFlightTime;

			public Vector3 m_mineStartPosition = Vector3.zero;
		}

		private BossMovementController m_movementController;

		private BossEggmanAnimationController m_animationController;

		private BossEggmanWeaponController m_weaponController;

		private BossEggmanEffectsController m_effectsController;

		[SerializeField]
		private Vector3 m_offsetFromTrack = Vector3.zero;

		[SerializeField]
		[Range(0f, 200f)]
		private float m_splineOffsetFromCharacter = 5f;

		[SerializeField]
		private float m_movementSpeed = 10f;

		[SerializeField]
		private GameObject m_eggManRenderable;

		[SerializeField]
		private Vector3 m_introStartOffset = new Vector3(-10f, 0f, -10f);

		[SerializeField]
		private Vector3 m_introTauntOffset = new Vector3(-10f, 0f, -10f);

		[SerializeField]
		private float m_introInitialPause = 2f;

		public BossEggmanWeaponController WeaponController
		{
			get
			{
				return m_weaponController;
			}
		}

		public BossMovementController MovementController
		{
			get
			{
				return m_movementController;
			}
		}

		public BossEggmanEffectsController EffectsController
		{
			get
			{
				return m_effectsController;
			}
		}

		private void Awake()
		{
			HLEventDispatch.RegisterInterest("ResetToOrigin", this);
			HLEventDispatch.RegisterInterest("CutsceneFinished", this);
			HLEventDispatch.RegisterInterest("StartRunning", this, HLEventDispatch.Priority.Lowest);
		}

		private void Start()
		{
			m_movementController = GetComponent<BossMovementController>();
			m_movementController.enabled = false;
			m_animationController = GetComponent<BossEggmanAnimationController>();
			m_weaponController = GetComponent<BossEggmanWeaponController>();
			m_weaponController.enabled = false;
			m_effectsController = GetComponent<BossEggmanEffectsController>();
			SetRenderableEnabled(false);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		public void StartBehaviour()
		{
			StartCoroutine(PerformBehaviour());
		}

		private IEnumerator PerformBehaviour()
		{
			while (MonoSingleton<Team>.Instance == null)
			{
				yield return null;
			}
			while (MonoSingleton<Team>.Instance.CurrentCharacter == null)
			{
				yield return null;
			}
			yield return StartCoroutine(PerformIntro());
			m_weaponController.enabled = true;
			m_movementController.LookAtCharacter();
			while (true)
			{
				m_movementController.MoveTo(m_splineOffsetFromCharacter, m_offsetFromTrack, m_movementSpeed);
				yield return null;
			}
		}

		private IEnumerator PerformIntro()
		{
			HLEventDispatch.GenerateEvent("CutsceneFinished");
			yield return new WaitForSeconds(m_introInitialPause);
			m_movementController.MoveToImmediate(0f, m_introStartOffset);
			m_movementController.LookAtCharacter();
			m_movementController.enabled = true;
			SetRenderableEnabled(true);
			yield return null;
			m_effectsController.TriggerIntroStartEffects();
			do
			{
				m_movementController.MoveTo(0f, m_introTauntOffset, m_movementSpeed);
				yield return null;
			}
			while (!m_movementController.IsAtDestination(0.1f));
			m_movementController.LookAtCharacter();
			m_animationController.TriggerIntro();
		}

		private void SetRenderableEnabled(bool enabled)
		{
			if (m_eggManRenderable != null)
			{
				m_eggManRenderable.SetActive(enabled);
			}
		}

		private void Event_ResetToOrigin(Matrix4x4 resetTransform)
		{
		}

		private void Event_CutsceneFinished()
		{
		}

		private void Event_StartRunning()
		{
			StartBehaviour();
		}

		private void OnMineHit()
		{
			m_animationController.TriggerTakeHit(Random.Range(0, 9999));
			m_effectsController.TriggerTakeHit();
			int num = 1;
			SpriteInstance instance;
			BossDamageMultiplier equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<BossDamageMultiplier>(out instance);
			if (equippedBehaviour != null)
			{
				num *= equippedBehaviour.GetMultiplier(instance);
			}
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.EggmanHit, num);
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.BossHit, num);
			MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.BossMine, 1f);
		}
	}
}
