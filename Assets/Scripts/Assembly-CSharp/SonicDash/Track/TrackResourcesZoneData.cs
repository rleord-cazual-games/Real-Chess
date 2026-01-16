using SonicDash.Skybox;
using UnityEngine;

namespace SonicDash.Track
{
	public class TrackResourcesZoneData : ScriptableObject
	{
		[SerializeField]
		private TrackObstacle[] m_zoneObstacles;

		[SerializeField]
		private SkyboxController m_skyboxController;

		[SerializeField]
		private ZoneLighting m_zoneLighting;

		[SerializeField]
		private AudioClip m_normalClip;

		[SerializeField]
		private Animation m_bendAnimation;

		public TrackObstacle[] Obstacles
		{
			get
			{
				return m_zoneObstacles;
			}
		}

		public SkyboxController SkyBox
		{
			get
			{
				return m_skyboxController;
			}
		}

		public ZoneLighting Lighting
		{
			get
			{
				return m_zoneLighting;
			}
		}

		public AudioClip NormalMusic
		{
			get
			{
				return m_normalClip;
			}
		}

		public Animation BendAnimation
		{
			get
			{
				return m_bendAnimation;
			}
		}
	}
}
