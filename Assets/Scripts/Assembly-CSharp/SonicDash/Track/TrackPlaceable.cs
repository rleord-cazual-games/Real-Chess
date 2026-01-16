using System.Collections;
using SonicDash.Objects;
using SonicDash.Splines;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Track
{
	[ExecuteInEditMode]
	public class TrackPlaceable : MonoBehaviour
	{
		private TrackMovable m_movable;

		private Spring m_spring;

		private Enemy m_enemy;

		private PowerUp m_powerup;

		[SerializeField]
		public TrackPiece.Lane m_lane;

		[SerializeField]
		public bool m_laneValid;

		[SerializeField]
		public float m_enerbeamAngle;

		[SerializeField]
		public Vector3 m_enerbeamAnchorPoint = Vector3.zero;

		[SerializeField]
		public BaseSpline m_spline;

		private void Awake()
		{
			m_movable = GetComponent<TrackMovable>();
			m_spring = GetComponent<Spring>();
			m_enemy = GetComponent<Enemy>();
			m_powerup = GetComponent<PowerUp>();
		}

		public void Banish()
		{
			base.gameObject.SetActive(false);
		}

		public void Despawn()
		{
			if (m_movable != null)
			{
				m_movable.Clear();
			}
			if (m_spring != null)
			{
				Spring.Despawn(m_spring, TrackResourcesManager.ObjectPools);
			}
			if (m_enemy != null)
			{
				m_enemy.Clear();
			}
			if (m_powerup != null && m_powerup.PowerUpType == PowerUp.Type.RedStarRing)
			{
				if (m_powerup.gameObject.activeSelf)
				{
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RSRMissedAprox, 1L);
				}
				MonoSingleton<PowerUpManager>.Instance.RSRDespawned();
			}
			if (this as TrackObstacle != null)
			{
				TrackResourcesManager.TrackPools.Despawn(base.gameObject);
			}
			else
			{
				TrackResourcesManager.ObjectPools.Despawn(base.gameObject);
			}
		}

		public void CopyMovability(TrackMovable originalMovable)
		{
			if (originalMovable != null)
			{
				originalMovable.SpeedDescriptor = originalMovable.SpeedDescriptor ?? originalMovable.GetComponent<SpeedDescriptor>();
				m_movable.SpeedDescriptor = originalMovable.SpeedDescriptor ?? m_movable.GetComponent<SpeedDescriptor>();
				if (originalMovable.SpeedDescriptor == null)
				{
					m_movable.enabled = false;
					return;
				}
				if (m_movable.SpeedDescriptor == null)
				{
					m_movable.enabled = false;
					return;
				}
				m_movable.enabled = originalMovable.enabled;
				Utilities.DeepCopy_Slow(originalMovable.SpeedDescriptor, m_movable.SpeedDescriptor);
				m_movable.ActivationDistance = originalMovable.ActivationDistance;
				m_movable.Initialize(TrackPiece.Lane.Any);
			}
			else if (m_movable != null)
			{
				m_movable.enabled = false;
			}
		}

		public void SetLaneLike(TrackPlaceable original)
		{
			if (original.m_lane == TrackPiece.Lane.Any)
			{
				if (base.transform.localPosition.x < 0f)
				{
					m_lane = TrackPiece.Lane.Left;
				}
				else if (base.transform.localPosition.x > 0f)
				{
					m_lane = TrackPiece.Lane.Right;
				}
				else
				{
					m_lane = TrackPiece.Lane.Middle;
				}
			}
			else
			{
				m_lane = original.m_lane;
			}
		}

		public void RemoveModel()
		{
			for (int num = base.transform.childCount - 1; num >= 0; num--)
			{
				Object.DestroyImmediate(base.transform.GetChild(num).gameObject);
			}
			Collider[] components = GetComponents<Collider>();
			for (int i = 0; i < components.Length; i++)
			{
				Object.DestroyImmediate(components[i]);
			}
			Rigidbody[] components2 = GetComponents<Rigidbody>();
			for (int j = 0; j < components2.Length; j++)
			{
				Object.DestroyImmediate(components2[j]);
			}
		}

		public void UpdateHangPosition(float hangDistance)
		{
			Vector3 vector = Quaternion.AngleAxis(m_enerbeamAngle, Vector3.forward) * -(Vector3.up * hangDistance);
			base.transform.localPosition += vector;
			base.transform.localEulerAngles = new Vector3(0f, 0f, m_enerbeamAngle);
		}

		public void RotateIfNeeded()
		{
			if (m_spline == null)
			{
				return;
			}
			BaseSpline.SplinePosition splinePosition = m_spline.FindAdjacentPointOnSpline(base.transform.position, Vector3.forward);
			if (splinePosition.m_valid)
			{
				TrackObstacle trackObstacle = this as TrackObstacle;
				TrackObject trackObject = this as TrackObject;
				if ((trackObstacle != null && (trackObstacle.m_type == TrackObstacle.Type.Trap || trackObstacle.m_type == TrackObstacle.Type.Low)) || (trackObject != null && (trackObject.GetComponent<Dashpad>() != null || trackObject.GetComponent<BossMine>() != null)))
				{
					Vector3 position = Vector3.zero;
					Quaternion rotation = Quaternion.identity;
					BaseSpline.GetTransform(ref position, ref rotation, splinePosition, false);
					base.transform.position = position;
					base.transform.rotation = rotation;
				}
			}
		}

		private IEnumerator DelayedDestroy()
		{
			yield return null;
			Object.DestroyImmediate(base.gameObject);
		}
	}
}
