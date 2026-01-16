using System.Collections.Generic;
using SonicDash.Track;
using UnityEngine;

namespace SonicDash.Templates
{
	public class TemplateSegment : MonoBehaviour
	{
		public TrackSegment.Type m_type;

		public bool m_suppressScoring;

		public const string TemplateSegmentPrefabURL = "Assets/Dash Assets/Prefabs/Track/Templates/TemplateSegment.prefab";

		[SerializeField]
		private TrackPiece[] m_pieces = new TrackPiece[3];

		[SerializeField]
		private Vector3[] m_endPositions = new Vector3[3];

		[SerializeField]
		private Quaternion[] m_endRotations = new Quaternion[3];

		[SerializeField]
		public List<GameObject> m_obstacles = new List<GameObject>();

		[SerializeField]
		public List<GameObject> m_objects = new List<GameObject>();

		[SerializeField]
		private bool[] m_goingToTunnels = new bool[3];

		public TrackPiece[] Pieces
		{
			get
			{
				return m_pieces;
			}
			private set
			{
				m_pieces = value;
			}
		}

		public Vector3[] EndPositions
		{
			get
			{
				return m_endPositions;
			}
			private set
			{
				m_endPositions = value;
			}
		}

		public Quaternion[] EndRotations
		{
			get
			{
				return m_endRotations;
			}
			private set
			{
				m_endRotations = value;
			}
		}

		public bool[] GoingToTunnels
		{
			get
			{
				return m_goingToTunnels;
			}
			private set
			{
				m_goingToTunnels = value;
			}
		}

		public List<GameObject> Obstacles
		{
			get
			{
				return m_obstacles;
			}
			set
			{
				m_obstacles = value;
			}
		}

		public List<GameObject> Objects
		{
			get
			{
				return m_objects;
			}
			set
			{
				m_objects = value;
			}
		}

		public bool IsFork()
		{
			if (m_type == TrackSegment.Type.ForkLeft || m_type == TrackSegment.Type.ForkRight || m_type == TrackSegment.Type.ForkSplit || m_type == TrackSegment.Type.Fork3)
			{
				return true;
			}
			return false;
		}
	}
}
