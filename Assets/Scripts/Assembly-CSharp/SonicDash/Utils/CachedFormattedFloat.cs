using Hardlight.Localisation;

namespace SonicDash.Utils
{
	public class CachedFormattedFloat
	{
		private string m_format = "n0";

		private float m_cachedValue;

		private string m_cachedString;

		public CachedFormattedFloat()
		{
		}

		public CachedFormattedFloat(string format)
		{
			m_format = format;
		}

		public string GetString(float value)
		{
			if (m_cachedString == null || value != m_cachedValue)
			{
				m_cachedString = value.ToString(m_format, HLLanguage.Utilities.NumberFormatter);
				m_cachedValue = value;
			}
			return m_cachedString;
		}

		public string GetString(string format, float value)
		{
			if (m_cachedString == null || format != m_format || value != m_cachedValue)
			{
				m_cachedString = value.ToString(format, HLLanguage.Utilities.NumberFormatter);
				m_format = format;
				m_cachedValue = value;
			}
			return m_cachedString;
		}
	}
}
