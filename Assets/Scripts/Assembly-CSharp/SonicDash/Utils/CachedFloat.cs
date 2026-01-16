namespace SonicDash.Utils
{
	public class CachedFloat
	{
		private float m_cachedValue;

		private string m_cachedString;

		public string GetString(float value)
		{
			if (m_cachedString == null || value != m_cachedValue)
			{
				m_cachedString = value.ToString();
				m_cachedValue = value;
			}
			return m_cachedString;
		}
	}
}
