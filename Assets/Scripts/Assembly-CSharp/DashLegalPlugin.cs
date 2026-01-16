using System;
using System.IO;
using System.Text;
using Hardlight;
using Hardlight.Localisation;
using SonicDash;
using SonicDash.UI;
using UnityEngine;

internal class DashLegalPlugin : MonoSingleton<DashLegalPlugin>, ILegalPlugin
{
	private bool m_restrictedModeInited;

	private bool m_restrictedMode = true;

	private bool m_accessGranted;

	private LegalModule m_legalModule;

	private Action<int> m_requestPlayerAgeCallback_LegalCallback;

	private Action m_requestPlayerConsentCallback_LegalCallback;

	private LegalModule.RequestAccessData m_requestAccessData = new LegalModule.RequestAccessData();

	private const string PlayerAgePropertyName = "LEGAL_PLAYER_AGE";

	private const string LastConsentedAgPropertyNamee = "LEGAL_LAST_CONSENTED_AGE";

	private const string LastConsentedTargetAgePropertyName = "LEGAL_LAST_CONSENTED_TARGET_AGE";

	private const string LastConsentedLegalVersionPropertyName = "LEGAL_LAST_CONSENTED_LEGAL_VERSION";

	private const string LastConsentedCountryVersionPropertyName = "LEGAL_LAST_CONSENTED_COUNTRY_VERSION";

	private int m_userAge;

	public const string VersionFileURL = "https://hl-legals.s3-us-west-2.amazonaws.com/sd2sb/version-file.json";

	public const string CountryRegulationIndexFileURL = "https://social.sega.com/wp-admin/admin-ajax.php?action=agegate&game=sonic-dash-2-sonic-boom";

	public const string LegalFolderInResources = "Legals";

	public const string VersionFilePathResources = "Version";

	public const string CountryRegulationIndexFilePathResources = "CountryRegulationIndex";

	public bool AccessGranted
	{
		get
		{
			return m_accessGranted;
		}
	}

	public bool RestrictedMode
	{
		get
		{
			return m_restrictedMode;
		}
	}

	public int UserAge
	{
		get
		{
			return m_userAge;
		}
	}

	public LegalModule LegalModuleInstance
	{
		get
		{
			return m_legalModule;
		}
	}

	public int AgeRequirement()
	{
		return m_requestAccessData.m_lastConsentedTargetAge;
	}

	private void Start()
	{
		m_restrictedModeInited = false;
		HLEventDispatch.RegisterInterest("PlayersAgeSet", this);
		HLEventDispatch.RegisterInterest("LegalConsentGiven", this);
		HLEventDispatch.RegisterInterest("LegalConsentWithdrawn", this);
		TextAsset textAsset = Resources.Load("Legals/Version") as TextAsset;
		TextAsset textAsset2 = Resources.Load("Legals/CountryRegulationIndex") as TextAsset;
		LoadData();
		LegalModule.InitialisationData initialisationData = new LegalModule.InitialisationData();
		initialisationData.m_appAimedAtChildren = true;
		initialisationData.m_cacheFileName = "legalCache.json";
		initialisationData.m_countryRegulationIndexFileURL = "https://social.sega.com/wp-admin/admin-ajax.php?action=agegate&game=sonic-dash-2-sonic-boom";
		initialisationData.m_versionFileURL = "https://hl-legals.s3-us-west-2.amazonaws.com/sd2sb/version-file.json";
		initialisationData.m_packageCountryRegulationIndexJSON = textAsset2.text;
		initialisationData.m_packagedVersionJSON = textAsset.text;
		LegalModule.InitialisationData data = initialisationData;
		m_legalModule = LegalModule.CreateAndInitialise(data);
		m_legalModule.RegisterPlugin(this);
	}

	private void OnDestroy()
	{
		m_legalModule = null;
	}

	public void RequestLegalModuleAccess()
	{
		string currentCountry = HLLanguageState.GetCurrentCountry();
		m_legalModule.RequestAccess(m_requestAccessData, currentCountry);
	}

	public void RequestPlayerAge(Action<int> callback)
	{
		m_requestPlayerAgeCallback_LegalCallback = callback;
		DialogSystem.Instance.ShowPage(DialogPageIdentifier.age_gate, false);
	}

	public void RequestConsent(bool underAge, Action callback)
	{
		m_requestPlayerConsentCallback_LegalCallback = callback;
		PlayerConsentDialog.s_useUnderAgeText = underAge;
		DialogSystem.Instance.ShowPage(DialogPageIdentifier.player_consent);
	}

	public void OnDataChange(LegalModule.RequestAccessData newDataToSave)
	{
		m_requestAccessData = newDataToSave;
		SaveData();
	}

	public void OnAccessGranted(bool restrictedMode)
	{
		if (!m_accessGranted)
		{
			m_restrictedModeInited = true;
			m_restrictedMode = restrictedMode;
			m_accessGranted = true;
			HLEventDispatch.GenerateEvent("LegalAccessGranted");
		}
	}

	public void OnAccessRevoked(bool dueToOptOut)
	{
		if (dueToOptOut)
		{
			string currentCountry = HLLanguageState.GetCurrentCountry();
			m_legalModule.RequestAccess(m_requestAccessData, currentCountry);
		}
	}

	public string GetLegalDocumentsFileURL()
	{
		return HLLanguage.Strings.GetString("LEGAL_DOCUMENTS_FILE_URL");
	}

	private void LoadData()
	{
		try
		{
			if (File.Exists(GetSaveFilePath()))
			{
				string text = File.ReadAllText(GetSaveFilePath(), Encoding.UTF8);
				if (text != null)
				{
					m_requestAccessData = JsonUtility.FromJson<LegalModule.RequestAccessData>(text);
					m_userAge = m_requestAccessData.m_playerAge;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("error loading cache: " + ex.Message);
		}
	}

	private void SaveData()
	{
		string saveFilePath = GetSaveFilePath();
		string contents = JsonUtility.ToJson(m_requestAccessData);
		File.WriteAllText(saveFilePath, contents, Encoding.UTF8);
	}

	public void DeleteSaveData()
	{
		try
		{
			if (File.Exists(GetSaveFilePath()))
			{
				File.Delete(GetSaveFilePath());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("error deleting legal plugin save file: " + ex.Message);
		}
	}

	private string GetSaveFilePath()
	{
		return string.Format("{0}/{1}", Application.persistentDataPath, "LegalPluginData.json");
	}

	public static void OpenWebView(string URL)
	{
		if (string.IsNullOrEmpty(URL))
		{
			Debug.LogError("Invalid URL, webview will not open");
			return;
		}
		string currentCountry = HLLanguageState.GetCurrentCountry();
		string val = SystemInfo.deviceModel.ToString();
		MonoSingleton<HLWebView>.Instance.PrepareWebViewHeaderField("device-type", val);
		MonoSingleton<HLWebView>.Instance.PrepareWebViewHeaderField("content-language", currentCountry);
		MonoSingleton<HLWebView>.Instance.PrepareWebViewHeaderField("http-referer", "sfsb://client");
		MonoSingleton<HLWebView>.Instance.ConfigureTitleBar(0.9f, 0.9f, 0.9f, 0f, 0f, 0f, null, true, false);
		MonoSingleton<HLWebView>.Instance.ConfigureWebView(1f, 1f, 1f, true);
		MonoSingleton<HLWebView>.Instance.OpenWebView(URL, true, "sfsb://exit", false);
	}

	private void AgeSetAtBoot(int age)
	{
		if (m_requestPlayerAgeCallback_LegalCallback != null)
		{
			m_userAge = age;
			m_requestPlayerAgeCallback_LegalCallback(age);
			m_requestPlayerAgeCallback_LegalCallback = null;
		}
	}

	private void AgeChanged(int newAge)
	{
		m_legalModule.ChangeAge(newAge);
	}

	private void Event_PlayersAgeSet(PlayerStateWriter writer)
	{
		int playersAge = PlayerState.Instance.PlayersAge;
		if (m_requestAccessData.m_playerAge == 0)
		{
			AgeSetAtBoot(playersAge);
		}
		else
		{
			AgeChanged(playersAge);
		}
	}

	private void Event_LegalConsentGiven()
	{
		if (m_requestPlayerConsentCallback_LegalCallback != null)
		{
			m_requestPlayerConsentCallback_LegalCallback();
			m_requestPlayerConsentCallback_LegalCallback = null;
		}
	}

	private void Event_LegalConsentWithdrawn()
	{
		m_legalModule.OptOut();
	}
}
