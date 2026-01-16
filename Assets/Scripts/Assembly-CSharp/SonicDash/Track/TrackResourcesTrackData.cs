using UnityEngine;

namespace SonicDash.Track
{
	public class TrackResourcesTrackData : ScriptableObject
	{
		[SerializeField]
		private TrackPiece[] m_zonePieces;

		public TrackPiece[] TrackPieces
		{
			get
			{
				return m_zonePieces;
			}
		}
	}
}
