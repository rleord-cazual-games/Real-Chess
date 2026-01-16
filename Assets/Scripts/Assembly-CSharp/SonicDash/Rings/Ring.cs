using System;
using System.Collections.Generic;
using SonicDash.Gameplay;
using SonicDash.Player;
using UnityEngine;

namespace SonicDash.Rings
{
	[Serializable]
	public class Ring : IComparer<Ring>
	{
		public enum Type
		{
			Gold = 0,
			Green = 1,
			Pink = 2,
			Blue = 3
		}

		[Flags]
		private enum State
		{
			Active = 1
		}

		public static readonly int TypeLength = Enum.GetValues(typeof(Type)).Length;

		[NonSerialized]
		private Vector3 m_position;

		[NonSerialized]
		private State m_state;

		[SerializeField]
		private Vector3 m_offset;

		[SerializeField]
		private Vector3 m_up;

		[SerializeField]
		private Type m_type;

		private bool m_magnetized;

		private Vector3 m_originalPosition;

		private float m_timeMoving;

		private float m_attractionTime;

		private float m_zValueForSorting;

		public Vector3 Position
		{
			get
			{
				return m_position;
			}
			set
			{
				m_position = value;
			}
		}

		public bool Magnetized
		{
			get
			{
				return m_magnetized;
			}
			set
			{
				m_magnetized = value;
			}
		}

		public Vector3 OriginalPosition
		{
			get
			{
				return m_originalPosition;
			}
			set
			{
				m_originalPosition = value;
			}
		}

		public float TimeMoving
		{
			get
			{
				return m_timeMoving;
			}
			set
			{
				m_timeMoving = value;
			}
		}

		public float AttractionTimeReciprocal
		{
			get
			{
				return m_attractionTime;
			}
			set
			{
				m_attractionTime = value;
			}
		}

		public float ZValueForSorting
		{
			get
			{
				return m_zValueForSorting;
			}
			set
			{
				m_zValueForSorting = value;
			}
		}

		public Vector3 Up
		{
			get
			{
				return m_up;
			}
		}

		public Vector3 Offset
		{
			get
			{
				return m_offset;
			}
		}

		public Type RingType
		{
			get
			{
				if (MonoSingleton<Dashing>.Instance != null && MonoSingleton<Dashing>.Instance.IsDashing && m_type == Type.Blue)
				{
					return Type.Gold;
				}
				return m_type;
			}
		}

		public bool Active
		{
			get
			{
				return (m_state & State.Active) != 0;
			}
			set
			{
				if (value)
				{
					m_state |= State.Active;
				}
				else
				{
					m_state &= ~State.Active;
				}
			}
		}

		public Ring(Type type, Vector3 position, Vector3 up, Vector3 streakStart)
		{
			m_type = type;
			m_position = position;
			m_up = up;
			m_state = State.Active;
			m_offset = position - streakStart;
			m_magnetized = false;
			m_originalPosition = position;
			m_timeMoving = 0f;
			m_attractionTime = 1f;
			m_zValueForSorting = 0f;
		}

		public int Compare(Ring x, Ring y)
		{
			return Mathf.FloorToInt((x.ZValueForSorting - y.ZValueForSorting) * 1000f);
		}

		public bool CheckCollection(Vector3 previousPosition, Vector3 currentPosition)
		{
			Vector3 vector = previousPosition + m_up * Settings.Offset;
			Vector3 vector2 = currentPosition + m_up * Settings.Offset;
			Vector3 lhs = m_position - vector;
			Vector3 rhs = m_position - vector2;
			float num = 0.9f;
			float num2 = Vector3.Dot(lhs, rhs);
			if (num2 <= 0f || (vector2 - m_position).sqrMagnitude <= num * num)
			{
				if (RingType == Type.Gold)
				{
					Audio.RingCollected();
					MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.RingsCollected, 1f);
					if (Magnetized)
					{
						MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RingsCollectedWithMagnet, 1L);
					}
					MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.RingCollected();
				}
				else if (RingType == Type.Blue)
				{
					Audio.OrbCollected();
					MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.OrbsCollected, 1f);
					MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.OrbCollected();
					MonoSingleton<Dashing>.Instance.IncreaseCharge(MonoSingleton<Team>.Instance.CurrentCharacter.DashingChargePerRing);
				}
				m_state &= ~State.Active;
				return true;
			}
			return false;
		}
	}
}
