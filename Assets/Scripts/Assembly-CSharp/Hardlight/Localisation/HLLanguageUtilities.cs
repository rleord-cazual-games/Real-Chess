using System;
using System.Globalization;
using UnityEngine;

namespace Hardlight.Localisation
{
	public class HLLanguageUtilities : MonoBehaviour
	{
		[SerializeField]
		private string m_separatorStringFile;

		[SerializeField]
		private string m_separatorStringID;

		[SerializeField]
		private string m_decimalSeparatorStringID;

		private NumberFormatInfo m_numberFormatter;

		public NumberFormatInfo NumberFormatter
		{
			get
			{
				return m_numberFormatter;
			}
		}

		public static int GetEnumCount<T>()
		{
			return Enum.GetValues(typeof(T)).Length;
		}

		public string FormatNumber(long numberToFormat)
		{
			return FormatNumber(numberToFormat, 0);
		}

		public string FormatNumber(long numberToFormat, int decimalPlaces)
		{
			if (m_numberFormatter == null)
			{
				InitialiseNumberFormatter();
			}
			if (m_numberFormatter == null)
			{
				return numberToFormat.ToString();
			}
			string text = string.Format("n{0}", decimalPlaces);
			return numberToFormat.ToString(text, m_numberFormatter);
		}

		public string FormatNumber(double numberToFormat)
		{
			return FormatNumber(numberToFormat, 0);
		}

		public string FormatNumber(double numberToFormat, int decimalPlaces)
		{
			if (m_numberFormatter == null)
			{
				InitialiseNumberFormatter();
			}
			if (m_numberFormatter == null)
			{
				return numberToFormat.ToString();
			}
			string text = string.Format("n{0}", decimalPlaces);
			return numberToFormat.ToString(text, m_numberFormatter);
		}

		private void Start()
		{
			HLLanguage.Utilities = this;
		}

		private void InitialiseNumberFormatter()
		{
			m_numberFormatter = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
			string text = HLLanguage.Strings.GetString(m_separatorStringID);
			string text2 = HLLanguage.Strings.GetString(m_decimalSeparatorStringID);
			if (text == "*")
			{
				text = " ";
			}
			if (text2 == "*")
			{
				text2 = " ";
			}
			m_numberFormatter.NumberGroupSeparator = text;
			m_numberFormatter.NumberDecimalSeparator = text2;
		}
	}
}
