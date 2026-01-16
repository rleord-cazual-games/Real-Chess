using UnityEngine;

namespace SonicDash.Track
{
	public class TrackResourcesScenicData : ScriptableObject
	{
		[SerializeField]
		private ScenicSegment[] m_zoneScenics;

		public ScenicSegment[] Scenics
		{
			get
			{
				return m_zoneScenics;
			}
		}
	}
}
