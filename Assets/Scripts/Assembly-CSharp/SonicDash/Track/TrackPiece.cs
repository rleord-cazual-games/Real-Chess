using SonicDash.Splines;
using UnityEngine;

namespace SonicDash.Track
{
	public class TrackPiece : MonoBehaviour
	{
		public enum Type
		{
			Straight = 0,
			Gap = 1,
			Up = 2,
			Down = 3,
			TurnLeft = 4,
			TurnRight = 5,
			Tunnel = 6,
			HalfUp = 7,
			HalfDown = 8,
			TurnLeft2 = 9,
			TurnRight2 = 10,
			DownLeft = 11,
			DownRight = 12,
			SteepUp = 13,
			SteepHalfUp = 14,
			SteepDown = 15,
			SteepHalfDown = 16,
			Empty = 17
		}

		public enum Lane
		{
			Left = 0,
			Middle = 1,
			Right = 2,
			Any = 3
		}

		public const float Width = 1.6f;

		[SerializeField]
		private string m_ID;

		[SerializeField]
		private Type m_type;

		[SerializeField]
		private Lane m_lane;

		[SerializeField]
		private int m_level;

		[SerializeField]
		private bool m_isRail;

		[SerializeField]
		private bool m_isEnerbeam;

		[SerializeField]
		private bool m_isOnlyOverGround;

		[SerializeField]
		private bool m_isOnlySecondLevel;

		[SerializeField]
		private bool m_isTransitionGround;

		[SerializeField]
		private BaseSpline m_spline;

		public Type PieceType
		{
			get
			{
				return m_type;
			}
		}

		public Lane PieceLane
		{
			get
			{
				return m_lane;
			}
			set
			{
				m_lane = value;
			}
		}

		public int Level
		{
			get
			{
				return m_level;
			}
			set
			{
				m_level = value;
			}
		}

		public bool IsRail
		{
			get
			{
				return m_isRail;
			}
		}

		public bool IsEnerbeam
		{
			get
			{
				return m_isEnerbeam;
			}
		}

		public bool IsOnlyOverGround
		{
			get
			{
				return m_isOnlyOverGround;
			}
		}

		public bool IsOnlySecondLvel
		{
			get
			{
				return m_isOnlySecondLevel;
			}
		}

		public bool IsTransitionGround
		{
			get
			{
				return m_isTransitionGround;
			}
		}

		public BaseSpline Spline
		{
			get
			{
				return m_spline;
			}
		}

		public static bool IsSlope(Type pieceType, bool onlyUp)
		{
			switch (pieceType)
			{
			case Type.Up:
			case Type.HalfUp:
			case Type.SteepUp:
			case Type.SteepHalfUp:
				return true;
			case Type.Down:
			case Type.HalfDown:
			case Type.SteepDown:
			case Type.SteepHalfDown:
				return !onlyUp;
			default:
				return false;
			}
		}

		public static bool IsTurn(Type pieceType)
		{
			switch (pieceType)
			{
			case Type.TurnLeft:
			case Type.TurnRight:
			case Type.TurnLeft2:
			case Type.TurnRight2:
				return true;
			default:
				return false;
			}
		}

		public bool IsCommon()
		{
			if (m_type == Type.Tunnel || m_type == Type.Empty || m_isRail || m_isEnerbeam)
			{
				return true;
			}
			return false;
		}

		public static TrackPiece SpawnPieceLike(TrackPiece original)
		{
			GameObject gameObject = TrackResourcesManager.TrackPools.Spawn(TrackResourcesManager.TrackPools.GetPool(original.gameObject.name));
			return gameObject.GetComponent<TrackPiece>();
		}

		public void Despawn()
		{
			TrackResourcesManager.TrackPools.Despawn(base.gameObject);
		}

		public LightweightTransform GetEndOfPiece()
		{
			if (m_spline != null)
			{
				return m_spline.GetTailKnot();
			}
			return default(LightweightTransform);
		}
	}
}
