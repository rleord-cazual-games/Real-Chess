using System.Globalization;

namespace SonicDash.Utils
{
	public class CachedStringFormatInt
	{
		private NumberFormatInfo m_formatInfo;

		private string m_format = string.Empty;

		private int m_cachedArg0;

		private string m_cachedString;

		public CachedStringFormatInt()
		{
		}

		public CachedStringFormatInt(string format, NumberFormatInfo formatInfo = null)
		{
			m_format = format;
			m_formatInfo = formatInfo;
		}

		public string GetString(int arg0)
		{
			if (m_cachedString == null || arg0 != m_cachedArg0)
			{
				m_cachedString = ((m_formatInfo == null) ? string.Format(m_format, arg0) : string.Format(m_formatInfo, m_format, arg0));
				m_cachedArg0 = arg0;
			}
			return m_cachedString;
		}
	}
}
