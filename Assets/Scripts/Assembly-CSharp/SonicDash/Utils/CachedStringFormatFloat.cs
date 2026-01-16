using System.Globalization;

namespace SonicDash.Utils
{
	public class CachedStringFormatFloat
	{
		private NumberFormatInfo m_formatInfo;

		private string m_format = string.Empty;

		private float m_cachedArg0;

		private string m_cachedString;

		public CachedStringFormatFloat()
		{
		}

		public CachedStringFormatFloat(string format, NumberFormatInfo formatInfo = null)
		{
			m_format = format;
			m_formatInfo = formatInfo;
		}

		public string GetString(float value)
		{
			if (m_cachedString == null || value != m_cachedArg0)
			{
				m_cachedString = ((m_formatInfo == null) ? string.Format(m_format, value) : string.Format(m_formatInfo, m_format, value));
				m_cachedArg0 = value;
			}
			return m_cachedString;
		}
	}
}
