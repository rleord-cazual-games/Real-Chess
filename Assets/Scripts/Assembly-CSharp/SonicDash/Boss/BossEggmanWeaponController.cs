using System.Collections.Generic;
using SonicDash.Objects;
using SonicDash.Player;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Boss
{
	public class BossEggmanWeaponController : MonoBehaviour
	{
		private List<BossMine> m_minePositions = new List<BossMine>();

		private List<BossMine> m_primedMines = new List<BossMine>();

		private List<Pair<BossMine, BossMineController>> m_activeMines = new List<Pair<BossMine, BossMineController>>();

		private BossMovementController m_movementController;

		private BossEggmanEffectsController m_effectController;

		private BossEggmanBehaviour m_bossBehaviour;

		private BossEggmanAnimationController m_animationController;

		private bool m_characterIsMoving = true;

		private List<BossMineController>[] m_mineStagingQueue = new List<BossMineController>[3];

		[SerializeField]
		private BossMineController m_permanentMineObjectPrefab;

		[SerializeField]
		private BossMineController m_interactableMineObjectPrefab;

		[SerializeField]
		private GameObject m_mineEmittingBone;

		[SerializeField]
		private Vector3 m_mineEmittingOffset = Vector3.zero;

		[SerializeField]
		[Range(0.0001f, 5f)]
		private float m_firingDuration = 1f;

		[SerializeField]
		[Range(0f, 5f)]
		private float m_fallToGroundDuration = 0.5f;

		[SerializeField]
		[Range(0f, 5f)]
		private float m_stagingPauseDuration = 1f;

		[SerializeField]
		[Range(-1f, 5f)]
		private float m_stagingYOffset = 1f;

		[SerializeField]
		[Range(0f, 5f)]
		private float m_timeToDodgeMine = 1f;

		[SerializeField]
		[Range(0f, 2f)]
		private float m_invalidTimeToDodgeMine = 1f;

		[SerializeField]
		private Vector3 m_firingRotations = Vector3.up;

		[SerializeField]
		[Range(0f, 10f)]
		private float m_rotationTime = 1f;

		[SerializeField]
		private AnimationCurve m_rotationCurve;

		[SerializeField]
		private AnimationCurve m_rotationCurve2;

		[SerializeField]
		private Vector3 m_queueOffset = Vector3.zero;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_queueOffsetSmoothing;

		public void PrimeFirstForFiring()
		{
			if (m_minePositions.Count > 0)
			{
				m_primedMines.Add(m_minePositions[0]);
				m_minePositions.RemoveAt(0);
			}
		}

		public void KillFirstMine()
		{
			if (m_minePositions.Count > 0)
			{
				m_minePositions.RemoveAt(0);
			}
		}

		public BossMine GetFirstUnprimedMine()
		{
			if (m_minePositions.Count > 0)
			{
				return m_minePositions[0];
			}
			return null;
		}

		private void Awake()
		{
			m_movementController = GetComponent<BossMovementController>();
			m_effectController = GetComponent<BossEggmanEffectsController>();
			m_bossBehaviour = GetComponent<BossEggmanBehaviour>();
			m_animationController = GetComponent<BossEggmanAnimationController>();
			m_mineStagingQueue[0] = new List<BossMineController>();
			m_mineStagingQueue[1] = new List<BossMineController>();
			m_mineStagingQueue[2] = new List<BossMineController>();
		}

		private void OnDestroy()
		{
			for (int i = 0; i < m_activeMines.Count; i++)
			{
				if (m_activeMines[i].Second != null)
				{
					Object.Destroy(m_activeMines[i].Second.gameObject);
				}
			}
		}

		private void Update()
		{
			if (MonoSingleton<Team>.Instance != null && MonoSingleton<Team>.Instance.CurrentCharacter != null)
			{
				Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
				float currentBaseSpeed = currentCharacter.CurrentBaseSpeed;
				float num = currentBaseSpeed * RequiredFiringTime();
				PrimeMines(num);
				float distance = num - m_invalidTimeToDodgeMine * currentBaseSpeed;
				CheckForInvalidPrimedMines(distance);
				m_characterIsMoving = currentCharacter.CurrentActualSpeed > 0.001f;
				bool canFire = HasPrimedMineReady();
				m_animationController.SetCanFire(canFire);
				bool canFireMultiple = HasMultiplePrimedMineReady();
				m_animationController.SetCanFireMultiple(canFireMultiple);
			}
		}

		private float RequiredFiringTime()
		{
			return m_firingDuration + m_fallToGroundDuration + m_timeToDodgeMine + m_stagingPauseDuration;
		}

		private void PrimeMines(float distance)
		{
			Transform transform = MonoSingleton<Team>.Instance.CurrentCharacter.transform;
			Vector3 position = transform.position;
			BossMine bossMine = null;
			while ((bossMine = GetFirstUnprimedMine()) != null)
			{
				float num = bossMine.transform.position.z - position.z;
				if (num < 0f)
				{
					KillFirstMine();
					continue;
				}
				if (num < distance)
				{
					PrimeFirstForFiring();
					continue;
				}
				break;
			}
		}

		private void CheckForInvalidPrimedMines(float distance)
		{
			Transform transform = MonoSingleton<Team>.Instance.CurrentCharacter.transform;
			Vector3 position = transform.position;
			int num = 0;
			while (num < m_primedMines.Count)
			{
				float num2 = m_primedMines[num].transform.position.z - position.z;
				if (num2 < 0f)
				{
					m_primedMines.RemoveAt(0);
				}
				else if (num2 < distance)
				{
					m_primedMines.RemoveAt(0);
				}
				else
				{
					num++;
				}
			}
		}

		public void AddMinePosition(BossMine mine)
		{
			Transform transform = mine.transform;
			if (m_minePositions.Count == 0)
			{
				m_minePositions.Add(mine);
				return;
			}
			if (transform.position.z > m_minePositions[m_minePositions.Count - 1].transform.position.z)
			{
				m_minePositions.Add(mine);
				return;
			}
			for (int num = m_minePositions.Count - 2; num >= 0; num--)
			{
				if (transform.position.z > m_minePositions[num].transform.position.z)
				{
					m_minePositions.Insert(num + 1, mine);
					return;
				}
			}
			m_minePositions.Insert(0, mine);
		}

		public void RemoveMinePosition(BossMine mine)
		{
			m_minePositions.Remove(mine);
			m_primedMines.Remove(mine);
			int num = 0;
			while (num < m_activeMines.Count)
			{
				if (m_activeMines[num].First == mine)
				{
					if (m_activeMines[num].Second != null)
					{
						Object.Destroy(m_activeMines[num].Second.gameObject);
					}
					m_activeMines.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
		}

		public void DestroyMineController(BossMineController mine)
		{
			DestroyMineController(mine, 0f);
		}

		public void DestroyMineController(BossMineController mine, float timer)
		{
			int num = 0;
			while (num < m_activeMines.Count)
			{
				if (m_activeMines[num].Second == mine)
				{
					m_activeMines.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
			RemoveFromStagingQueue(mine);
			Object.Destroy(mine.gameObject, timer);
		}

		public bool HasPrimedMineReady()
		{
			if (!m_characterIsMoving)
			{
				return false;
			}
			return m_primedMines.Count > 0;
		}

		public bool HasMultiplePrimedMineReady()
		{
			if (!m_characterIsMoving)
			{
				return false;
			}
			return m_primedMines.Count > 1;
		}

		public void FirePrimedMine()
		{
			if (m_movementController.Runner != null && HasPrimedMineReady())
			{
				Pair<BossMine, BossMineController> pair = new Pair<BossMine, BossMineController>();
				pair.First = m_primedMines[0];
				pair.Second = null;
				if (m_primedMines[0].Type == BossMine.MineType.Permanent)
				{
					pair.Second = Object.Instantiate(m_permanentMineObjectPrefab, m_mineEmittingBone.transform.position, Quaternion.identity);
				}
				else
				{
					pair.Second = Object.Instantiate(m_interactableMineObjectPrefab, m_mineEmittingBone.transform.position, Quaternion.identity);
				}
				TrackObject component = pair.First.GetComponent<TrackObject>();
				AddToStagingQueue(pair.Second, component.m_lane);
				pair.Second.transform.parent = MonoSingleton<BossLoader>.Instance.ProjectilesHolder;
				pair.Second.MineDestination = new LightweightTransform(pair.First.transform);
				pair.Second.SourceBoss = m_mineEmittingBone.transform;
				pair.Second.SourceBossOffset = m_mineEmittingOffset;
				pair.Second.BossBehaviour = m_bossBehaviour;
				pair.Second.Lane = component.m_lane;
				pair.Second.StartFiring(m_firingDuration, m_stagingYOffset, m_fallToGroundDuration, m_timeToDodgeMine, m_firingRotations, m_rotationTime, m_rotationCurve, m_rotationCurve2, m_queueOffset, m_queueOffsetSmoothing);
				m_activeMines.Add(pair);
				m_primedMines.RemoveAt(0);
				m_effectController.TriggerFiringEffects();
			}
		}

		public void AddToStagingQueue(BossMineController mineController, TrackPiece.Lane lane)
		{
			m_mineStagingQueue[(int)lane].Add(mineController);
		}

		public void RemoveFromStagingQueue(BossMineController mineController)
		{
			for (int i = 0; i < 3; i++)
			{
				m_mineStagingQueue[i].Remove(mineController);
			}
		}

		public int GetPositionInStagingQueue(BossMineController mineController, TrackPiece.Lane lane)
		{
			for (int i = 0; i < m_mineStagingQueue[(int)lane].Count; i++)
			{
				if (m_mineStagingQueue[(int)lane][i] == mineController)
				{
					return i;
				}
			}
			return 0;
		}

		private void OnDrawGizmos()
		{
			for (int i = 0; i < m_minePositions.Count - 1; i++)
			{
				Gizmos.color = ((i % 2 != 1) ? Color.blue : Color.red);
				Gizmos.DrawLine(m_minePositions[i].transform.position, m_minePositions[i + 1].transform.position);
				Gizmos.DrawSphere(m_minePositions[i].transform.position, 1f);
			}
			for (int j = 0; j < m_primedMines.Count; j++)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawLine(base.transform.position, m_primedMines[j].transform.position);
			}
		}
	}
}
