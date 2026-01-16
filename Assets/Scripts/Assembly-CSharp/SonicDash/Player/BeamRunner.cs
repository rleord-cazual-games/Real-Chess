using SonicDash.Splines;
using SonicDash.Track;
using UnityEngine;

namespace SonicDash.Player
{
	public class BeamRunner
	{
		public Vector3 m_position = Vector3.zero;

		public Quaternion m_orientation = Quaternion.identity;

		private Tracker m_tracker;

		private TrackSegment m_segment;

		private TrackPiece m_piece;

		private BaseSpline m_nextSpline;

		private BaseSpline m_spline;

		public bool Valid
		{
			get
			{
				return m_piece != null && m_segment != null && m_spline != null;
			}
		}

		public Tracker Tracker
		{
			get
			{
				return m_tracker;
			}
		}

		public TrackSegment Segment
		{
			get
			{
				return m_segment;
			}
		}

		public TrackPiece Piece
		{
			get
			{
				return m_piece;
			}
		}

		public BaseSpline NextSpline
		{
			get
			{
				return m_nextSpline;
			}
		}

		public BaseSpline CurrentSpline
		{
			get
			{
				return m_spline;
			}
		}

		public BeamRunner(Vector3 position, SonicDash.Track.Track track, TrackSegment segment)
		{
			SetSegment(track, segment);
			BaseSpline.SplinePosition position2 = CurrentSpline.FindNearestPointOnSpline(position);
			m_tracker = new Tracker();
			SetPosition(position2);
		}

		public void SetSegment(SonicDash.Track.Track track, TrackSegment segment)
		{
			m_spline = null;
			m_segment = null;
			m_piece = null;
			m_nextSpline = null;
			m_segment = segment;
			if (!(m_segment == null))
			{
				m_piece = m_segment.GetPiece(TrackPiece.Lane.Middle);
				if (!(m_piece == null))
				{
					m_spline = m_piece.Spline;
				}
			}
		}

		public void FindNextSpline(SonicDash.Track.Track track)
		{
			m_nextSpline = null;
			TrackSegment nextSegment = track.GetNextSegment(Segment);
			if (!(nextSegment == null))
			{
				TrackPiece piece = nextSegment.GetPiece(TrackPiece.Lane.Middle);
				if (!(piece == null))
				{
					m_nextSpline = piece.Spline;
				}
			}
		}

		public void SetPosition(BaseSpline.SplinePosition position)
		{
			m_tracker.Reset(position);
			Tracker.GetTransform(ref m_position, ref m_orientation);
		}
	}
}
