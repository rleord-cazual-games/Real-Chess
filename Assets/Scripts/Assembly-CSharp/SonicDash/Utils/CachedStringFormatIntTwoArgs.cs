using System.Globalization;

namespace SonicDash.Utils
{
	public class CachedStringFormatIntTwoArgs
	{
		private NumberFormatInfo m_formatInfo;

		private string m_format = string.Empty;

		private int m_cachedArg0;

		private int m_cachedArg1;

		private string m_cachedString;

		public CachedStringFormatIntTwoArgs()
		{
		}

		public CachedStringFormatIntTwoArgs(string format, NumberFormatInfo formatInfo = null)
		{
			m_format = format;
			m_formatInfo = formatInfo;
		}

		public string GetString(int arg0, int arg1)
		{
			if (m_cachedString == null || arg0 != m_cachedArg0 || arg1 != m_cachedArg1)
			{
				m_cachedString = ((m_formatInfo == null) ? string.Format(m_format, arg0, arg1) : string.Format(m_formatInfo, m_format, arg0, arg1));
				m_cachedArg0 = arg0;
				m_cachedArg1 = arg1;
			}
			return m_cachedString;
		}
	}
}
