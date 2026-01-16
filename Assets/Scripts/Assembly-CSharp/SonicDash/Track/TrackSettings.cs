namespace SonicDash.Track
{
	public class TrackSettings
	{
		private static TrackSettings s_instance;

		private float m_gridSize = 1.5f;

		public static float GridSize
		{
			get
			{
				return Instance.m_gridSize;
			}
		}

		private static TrackSettings Instance
		{
			get
			{
				if (s_instance == null)
				{
					s_instance = new TrackSettings();
				}
				return s_instance;
			}
		}
	}
}
