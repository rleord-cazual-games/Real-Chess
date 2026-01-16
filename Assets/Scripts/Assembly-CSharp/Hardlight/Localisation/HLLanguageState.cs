using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hardlight.Localisation
{
	public class HLLanguageState : MonoBehaviour
	{
		[Flags]
		public enum Language
		{
			English_UK = 1,
			English_US = 2,
			French = 4,
			Italian = 8,
			German = 0x10,
			Spanish = 0x20,
			Portuguese = 0x40,
			Portuguese_Brazil = 0x80,
			Russian = 0x100,
			Korean = 0x200,
			Chinese_Simplified = 0x400,
			Japanese = 0x800,
			Chinese_Traditional = 0x1000
		}

		[Flags]
		public enum Locale
		{
			Other = 1,
			US = 2,
			Brazil = 4,
			Japan = 8,
			Korea = 0x10,
			China = 0x20,
			Noof = 0x21
		}

		private Language m_language = Language.English_UK;

		private readonly Dictionary<Language, string> LanguageExtensions = new Dictionary<Language, string>
		{
			{
				Language.English_UK,
				"uk"
			},
			{
				Language.English_US,
				"us"
			},
			{
				Language.French,
				"fr"
			},
			{
				Language.Italian,
				"it"
			},
			{
				Language.German,
				"ge"
			},
			{
				Language.Spanish,
				"sp"
			},
			{
				Language.Portuguese,
				"pr"
			},
			{
				Language.Portuguese_Brazil,
				"br"
			},
			{
				Language.Russian,
				"ru"
			},
			{
				Language.Korean,
				"kr"
			},
			{
				Language.Chinese_Simplified,
				"chs"
			},
			{
				Language.Japanese,
				"ja"
			},
			{
				Language.Chinese_Traditional,
				"chs"
			}
		};

		[SerializeField]
		private Language m_supportedLanguages;

		[SerializeField]
		private Locale m_supportedLocales;

		[SerializeField]
		private Language m_defaultLanguage = Language.English_US;

		[SerializeField]
		private Locale m_defaultLocale = Locale.Other;

		[SerializeField]
		private bool m_forceLanguage;

		[SerializeField]
		private Language m_forcedLanguage = Language.English_US;

		[SerializeField]
		private string[] m_stringOverrides;

		public Language CurrentLanguage
		{
			get
			{
				return m_language;
			}
			private set
			{
				m_language = value;
			}
		}

		public Locale CurrentLocale { get; private set; }

		public string CurrentCountry { get; private set; }

		public void ForceCurrentLanguage(Language forcedLanguage)
		{
			m_forceLanguage = true;
			m_forcedLanguage = forcedLanguage;
			CurrentLanguage = CalculateLanguage();
			CurrentLanguage = ValidateSelectedLanguage(CurrentLanguage);
			if (HLLanguage.Strings != null)
			{
				HLLanguage.Strings.ReloadAll();
			}
		}

		public string GetExtension()
		{
			Language currentLanguage = CurrentLanguage;
			return LanguageExtensions[currentLanguage];
		}

		public string GetExtensionGroup()
		{
			string result = string.Empty;
			switch (CurrentLanguage)
			{
			case Language.English_UK:
			case Language.English_US:
			case Language.French:
			case Language.Italian:
			case Language.German:
			case Language.Spanish:
			case Language.Portuguese:
			case Language.Portuguese_Brazil:
			case Language.Russian:
				result = "efigsr";
				break;
			case Language.Chinese_Simplified:
			case Language.Chinese_Traditional:
				result = "chs";
				break;
			case Language.Korean:
			case Language.Japanese:
				result = GetExtension();
				break;
			}
			return result;
		}

		private void Awake()
		{
			HLLanguage.State = this;
			CurrentLanguage = CalculateLanguage();
			CurrentLocale = CalculateLocale();
			CurrentCountry = GetCurrentCountry();
			CurrentLanguage = ValidateSelectedLanguage(CurrentLanguage);
			CurrentLocale = ValidateSelectedLocale(CurrentLocale);
		}

		public Language CalculateLanguage()
		{
			if (m_forceLanguage)
			{
				return m_forcedLanguage;
			}
			SystemLanguage[] array = new SystemLanguage[10]
			{
				SystemLanguage.English,
				SystemLanguage.French,
				SystemLanguage.Italian,
				SystemLanguage.German,
				SystemLanguage.Spanish,
				SystemLanguage.Portuguese,
				SystemLanguage.Russian,
				SystemLanguage.Chinese,
				SystemLanguage.Japanese,
				SystemLanguage.Korean
			};
			SystemLanguage systemLanguage = Application.systemLanguage;
			Locale currentLocale = CurrentLocale;
			SystemLanguage unityLanguage = SystemLanguage.English;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == systemLanguage)
				{
					unityLanguage = array[i];
					break;
				}
			}
			return GetGameLanguage(unityLanguage, currentLocale);
		}

		public Locale CalculateLocale()
		{
			return (Locale)HLSGetCurrentLocale();
		}

		private Language GetGameLanguage(SystemLanguage unityLanguage, Locale currentLocale)
		{
			Language language = Language.English_UK;
			switch (unityLanguage)
			{
			case SystemLanguage.English:
				if (CurrentLocale == Locale.US)
				{
					return Language.English_US;
				}
				return Language.English_UK;
			case SystemLanguage.French:
				return Language.French;
			case SystemLanguage.Italian:
				return Language.Italian;
			case SystemLanguage.German:
				return Language.German;
			case SystemLanguage.Spanish:
				return Language.Spanish;
			case SystemLanguage.Portuguese:
				if (CurrentLocale == Locale.Brazil)
				{
					return Language.Portuguese_Brazil;
				}
				return Language.Portuguese;
			case SystemLanguage.Russian:
				return Language.Russian;
			case SystemLanguage.Korean:
				return Language.Korean;
			case SystemLanguage.Chinese:
				return Language.Chinese_Simplified;
			case SystemLanguage.Japanese:
				return Language.Japanese;
			default:
				return Language.English_UK;
			}
		}

		private Language ValidateSelectedLanguage(Language selectedLanguage)
		{
			switch (selectedLanguage)
			{
			case Language.English_UK:
				selectedLanguage = CheckLanguageSupportFallThrough(Language.English_UK, Language.English_US);
				break;
			case Language.English_US:
				selectedLanguage = CheckLanguageSupportFallThrough(Language.English_US, Language.English_UK);
				break;
			case Language.Portuguese:
				selectedLanguage = CheckLanguageSupportFallThrough(Language.Portuguese, Language.Portuguese_Brazil);
				break;
			case Language.Portuguese_Brazil:
				selectedLanguage = CheckLanguageSupportFallThrough(Language.Portuguese_Brazil, Language.Portuguese);
				break;
			case Language.French:
			case Language.Italian:
			case Language.German:
			case Language.Spanish:
			case Language.Russian:
			case Language.Korean:
			case Language.Chinese_Simplified:
			case Language.Japanese:
			case Language.Chinese_Traditional:
				if ((m_supportedLanguages & selectedLanguage) != selectedLanguage)
				{
					selectedLanguage = m_defaultLanguage;
				}
				break;
			}
			return selectedLanguage;
		}

		private Locale ValidateSelectedLocale(Locale selectedLocale)
		{
			if ((m_supportedLocales & selectedLocale) != selectedLocale)
			{
				selectedLocale = m_defaultLocale;
			}
			return selectedLocale;
		}

		private Language CheckLanguageSupportFallThrough(Language initialLanguage, Language secondaryLanguage)
		{
			if ((m_supportedLanguages & initialLanguage) == initialLanguage)
			{
				return initialLanguage;
			}
			if ((m_supportedLanguages & secondaryLanguage) == secondaryLanguage)
			{
				return secondaryLanguage;
			}
			return m_defaultLanguage;
		}

		private int HLSGetCurrentLocale()
		{
			AndroidJavaClass androidJavaClass = null;
			try
			{
				androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.HLUtils");
			}
			catch (AndroidJavaException)
			{
				return 1;
			}
			return androidJavaClass.CallStatic<int>("GetCurrentLocale", new object[0]);
		}

		public static string GetCurrentCountry()
		{
			AndroidJavaClass androidJavaClass = null;
			try
			{
				androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.HLUtils");
			}
			catch (AndroidJavaException)
			{
				return null;
			}
			return androidJavaClass.CallStatic<string>("GetISOLocale_TwoDigit", new object[0]);
		}

		public static bool IsCountryValid(string country)
		{
			AndroidJavaClass androidJavaClass = null;
			try
			{
				androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.HLUtils");
			}
			catch (AndroidJavaException)
			{
				return false;
			}
			return androidJavaClass.CallStatic<bool>("IsCountryValid", new object[1] { country });
		}
	}
}
