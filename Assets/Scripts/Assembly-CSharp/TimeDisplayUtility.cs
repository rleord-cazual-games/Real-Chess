using System;
using Hardlight.Localisation;

public class TimeDisplayUtility
{
	public static string FormatTimeStartsIn(TimeSpan timespan)
	{
		if (timespan.Days > 1)
		{
			string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAYS_START);
			return string.Format(format, timespan.Days, timespan.Hours, timespan.Minutes, timespan.Seconds);
		}
		if (timespan.Days == 1)
		{
			string format2 = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_1DAY_START);
			return string.Format(format2, timespan.Hours, timespan.Minutes, timespan.Seconds);
		}
		string format3 = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TIME_START);
		return string.Format(format3, timespan.Hours, timespan.Minutes, timespan.Seconds);
	}

	public static string FormatTimeRemaining(TimeSpan timespan)
	{
		if (timespan.Days > 1)
		{
			string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAYS_LEFT);
			return string.Format(format, timespan.Days, timespan.Hours, timespan.Minutes, timespan.Seconds);
		}
		if (timespan.Days == 1)
		{
			string format2 = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_1DAY_LEFT);
			return string.Format(format2, timespan.Hours, timespan.Minutes, timespan.Seconds);
		}
		string format3 = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TIME_LEFT);
		return string.Format(format3, timespan.Hours, timespan.Minutes, timespan.Seconds);
	}

	public static string FormatTimeRemainingSimple(TimeSpan timespan)
	{
		if (timespan.Days > 1)
		{
			string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAYS_LEFT_SIMPLE);
			return string.Format(format, timespan.Days, timespan.Hours, timespan.Minutes, timespan.Seconds);
		}
		if (timespan.Days == 1)
		{
			string format2 = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_1DAY_LEFT_SIMPLE);
			return string.Format(format2, timespan.Hours, timespan.Minutes, timespan.Seconds);
		}
		string format3 = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_TIME_LEFT_SIMPLE);
		return string.Format(format3, timespan.Hours, timespan.Minutes, timespan.Seconds);
	}
}
