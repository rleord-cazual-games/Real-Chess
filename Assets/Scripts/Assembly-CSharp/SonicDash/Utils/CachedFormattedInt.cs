using Hardlight.Localisation;

namespace SonicDash.Utils
{
	public class CachedFormattedInt
	{
		private string m_format = "n0";

		private int m_cachedValue;

		private string m_cachedString;

		public CachedFormattedInt()
		{
		}

		public CachedFormattedInt(string format)
		{
			m_format = format;
		}

		public string GetString(int value)
		{
			if (m_cachedString == null || value != m_cachedValue)
			{
				m_cachedString = value.ToString(m_format, HLLanguage.Utilities.NumberFormatter);
				m_cachedValue = value;
			}
			return m_cachedString;
		}

		public string GetString(string format, int value)
		{
			if (m_cachedString == null || m_format != format || value != m_cachedValue)
			{
				m_cachedString = value.ToString(format, HLLanguage.Utilities.NumberFormatter);
				m_format = format;
				m_cachedValue = value;
			}
			return m_cachedString;
		}
	}
}
