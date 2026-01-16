using System;
using Hardlight.Localisation;
using UnityEngine;

namespace SonicDash.UI.Converters
{
	[AddComponentMenu("Boom UI/Converters/Number Formatter")]
	public class NumberFormatter : ValueConverter<string>
	{
		[SerializeField]
		private PropertyReference m_numberInput;

		[SerializeField]
		private int m_decimalPlaces;

		private string m_cachedString;

		private long m_cachedValue;

		public override string Calculate()
		{
			if (!m_numberInput.isValid)
			{
				return string.Empty;
			}
			long num = Convert.ToInt64(m_numberInput.Get());
			if (m_cachedString == null || m_cachedValue != num)
			{
				string cachedString = ((!(HLLanguage.Utilities != null)) ? m_numberInput.Get().ToString() : HLLanguage.Utilities.FormatNumber(num, m_decimalPlaces));
				m_cachedValue = num;
				m_cachedString = cachedString;
			}
			return m_cachedString;
		}
	}
}
