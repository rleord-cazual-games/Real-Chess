using Hardlight.Localisation;
using SonicDash.Player;
using UnityEngine;

public class DailyLoginBonusPage : MonoBehaviour
{
	[HideInInspector]
	[DefaultPropertyValue(10000)]
	public int m_prizeTotalDay1;

	[HideInInspector]
	[DefaultPropertyValue(10000)]
	public int m_prizeTotalDay2;

	[HideInInspector]
	[DefaultPropertyValue(10000)]
	public int m_prizeTotalDay3;

	[HideInInspector]
	[DefaultPropertyValue(10000)]
	public int m_prizeTotalDay4;

	[HideInInspector]
	[DefaultPropertyValue(10000)]
	public int m_prizeTotalDay5;

	[HideInInspector]
	[DefaultPropertyValue(10000)]
	public int m_prizeTotalDay6;

	[HideInInspector]
	[DefaultPropertyValue(10000)]
	public int m_prizeTotalDay7;

	[HideInInspector]
	[DefaultPropertyValue(10000)]
	public int m_prizeTotalDay8;

	[HideInInspector]
	[DefaultPropertyValue("Day 1")]
	public string m_prizeLableDay1;

	[HideInInspector]
	[DefaultPropertyValue("Day 2")]
	public string m_prizeLableDay2;

	[HideInInspector]
	[DefaultPropertyValue("Day 3")]
	public string m_prizeLableDay3;

	[HideInInspector]
	[DefaultPropertyValue("Day 4")]
	public string m_prizeLableDay4;

	[HideInInspector]
	[DefaultPropertyValue("Day 5")]
	public string m_prizeLableDay5;

	[HideInInspector]
	[DefaultPropertyValue("Day 6")]
	public string m_prizeLableDay6;

	[HideInInspector]
	[DefaultPropertyValue("Day 7")]
	public string m_prizeLableDay7;

	[HideInInspector]
	[DefaultPropertyValue("Day 8")]
	public string m_prizeLableDay8;

	public void ClaimBonuses()
	{
		MonoSingleton<DailyLoginBonusManager>.Instance.ClaimBonuses();
	}

	public void SetAllDailyPrizeTotals()
	{
		m_prizeLableDay1 = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAY_NUMBER), 1);
		m_prizeLableDay2 = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAY_NUMBER), 2);
		m_prizeLableDay3 = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAY_NUMBER), 3);
		m_prizeLableDay4 = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAY_NUMBER), 4);
		m_prizeLableDay5 = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAY_NUMBER), 5);
		m_prizeLableDay6 = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAY_NUMBER), 6);
		m_prizeLableDay7 = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAY_NUMBER), 7);
		m_prizeLableDay8 = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAY_NUMBER), 8);
		int[] dailyPrizeTotals = MonoSingleton<DailyLoginBonusManager>.Instance.GetDailyPrizeTotals();
		SetTotal(ref m_prizeTotalDay1, dailyPrizeTotals, 0);
		SetTotal(ref m_prizeTotalDay2, dailyPrizeTotals, 1);
		SetTotal(ref m_prizeTotalDay3, dailyPrizeTotals, 2);
		SetTotal(ref m_prizeTotalDay4, dailyPrizeTotals, 3);
		SetTotal(ref m_prizeTotalDay5, dailyPrizeTotals, 4);
		SetTotal(ref m_prizeTotalDay6, dailyPrizeTotals, 5);
		SetTotal(ref m_prizeTotalDay7, dailyPrizeTotals, 6);
		SetTotal(ref m_prizeTotalDay8, dailyPrizeTotals, 7);
	}

	private void SetTotal(ref int total, int[] dailyPrizeTotals, int index)
	{
		if (index < dailyPrizeTotals.Length)
		{
			total = dailyPrizeTotals[index];
		}
	}
}
