using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEngine;

namespace Hardlight
{
	public class LegalModule : IDisposable
	{
		public class InitialisationData
		{
			public bool m_appAimedAtChildren = true;

			public string m_cacheFileName;

			public string m_versionFileURL;

			public string m_countryRegulationIndexFileURL;

			public string m_packagedVersionJSON;

			public string m_packageCountryRegulationIndexJSON;
		}

		public class RequestAccessData
		{
			public int m_playerAge;

			public int m_lastConsentedAge;

			public int m_lastConsentedTargetAge;

			public int m_lastConsentedLegalVersion;

			public int m_lastConsentedCountryVersion;
		}

		[Serializable]
		public sealed class LegalModuleCacheAPI
		{
			public VersionAPI m_versionData;

			public CountryRegulationIndexAPI m_countryIndex;
		}

		public enum UpdateState
		{
			CheckingForUpdates = 0,
			UpToDate = 1,
			UpdateFailed = 2
		}

		public enum LegalDocumentType
		{
			TermsOfUse = 0,
			PrivacyPolicy = 1
		}

		public const string CountryTypeConsent = "consent";

		public const string CountryTypeCoppa = "coppa";

		public const string CountryTypeNone = "none";

		public const string DefaultType = "coppa";

		public const int DefaultAge = 13;

		private InitialisationData m_initialisationData;

		private LegalModuleCacheAPI m_cacheData;

		private Coroutine m_downloadCoroutine;

		private Coroutine m_legalDocumentCoroutine;

		private CountryRegulationIndexAPI.Country m_currentCountry;

		private readonly CountryRegulationIndexAPI.Country DefaultCountry = new CountryRegulationIndexAPI.Country
		{
			age = 13,
			id = "default",
			type = "coppa"
		};

		private ILegalPlugin m_plugin;

		private RequestAccessData m_requestAccessData;

		public Action<string> OnOutput = delegate
		{
		};

		public UpdateState State { get; private set; }

		protected LegalModule(InitialisationData data)
		{
			m_initialisationData = data;
			SetState(UpdateState.CheckingForUpdates);
			if (string.IsNullOrEmpty(m_initialisationData.m_countryRegulationIndexFileURL))
			{
				throw new ArgumentException("m_countryRegulationIndexFileURL is null or empty.");
			}
			if (string.IsNullOrEmpty(m_initialisationData.m_packageCountryRegulationIndexJSON))
			{
				throw new ArgumentException("m_packageCountryRegulationIndexJSON is null or empty.");
			}
			if (string.IsNullOrEmpty(m_initialisationData.m_packagedVersionJSON))
			{
				throw new ArgumentException("m_packagedVersionJSON is null or empty.");
			}
			if (string.IsNullOrEmpty(m_initialisationData.m_versionFileURL))
			{
				throw new ArgumentException("m_versionFileURL is null or empty.");
			}
			if (string.IsNullOrEmpty(m_initialisationData.m_cacheFileName))
			{
				throw new ArgumentException("m_cacheFilePath is null or empty.");
			}
		}

		public static LegalModule CreateAndInitialise(InitialisationData data)
		{
			LegalModule legalModule = new LegalModule(data);
			legalModule.Initialise();
			return legalModule;
		}

		public void RegisterPlugin(ILegalPlugin plugin)
		{
			m_plugin = plugin;
		}

		public void RequestAccess(RequestAccessData data, string isoCountryCode)
		{
			if (m_plugin == null)
			{
				throw new UnityException("No plugin as been registered, call RegisterPlugin before RequestAccess");
			}
			if (string.IsNullOrEmpty(isoCountryCode))
			{
				throw new ArgumentException("m_deviceISOCountryCode is null or empty.");
			}
			m_requestAccessData = data;
			m_currentCountry = FindCountryData(isoCountryCode);
			CheckForPlayerAge(data, isoCountryCode);
		}

		public bool CanShowOptOutButton()
		{
			return CountryRequiresConsent();
		}

		public void OptOut()
		{
			if (m_plugin == null)
			{
				throw new UnityException("No plugin as been registered, call RegisterPlugin before RequestAccess");
			}
			if (CanShowOptOutButton())
			{
				m_requestAccessData.m_lastConsentedAge = 0;
				m_requestAccessData.m_lastConsentedCountryVersion = 0;
				m_requestAccessData.m_lastConsentedLegalVersion = 0;
				m_requestAccessData.m_lastConsentedTargetAge = 0;
				m_plugin.OnDataChange(m_requestAccessData);
				m_plugin.OnAccessRevoked(true);
			}
		}

		public bool CanShowSetAgeButton()
		{
			return CountryRequiresAgeGate();
		}

		public void ChangeAge(int age)
		{
			if (m_plugin == null)
			{
				throw new UnityException("No plugin as been registered, call RegisterPlugin before RequestAccess");
			}
			if (age == m_requestAccessData.m_playerAge)
			{
				return;
			}
			bool flag = m_requestAccessData.m_playerAge < m_currentCountry.age;
			bool flag2 = age < m_currentCountry.age;
			m_requestAccessData.m_playerAge = age;
			bool flag3 = false;
			if (flag != flag2)
			{
				if (CountryRequiresConsent())
				{
					m_requestAccessData.m_lastConsentedAge = 0;
					m_requestAccessData.m_lastConsentedCountryVersion = 0;
					m_requestAccessData.m_lastConsentedLegalVersion = 0;
					m_requestAccessData.m_lastConsentedTargetAge = 0;
					flag3 = true;
				}
				else if (CountryRequiresAgeGate())
				{
					flag3 = true;
				}
			}
			m_plugin.OnDataChange(m_requestAccessData);
			if (flag3)
			{
				m_plugin.OnAccessRevoked(false);
			}
		}

		public void RetrieveLegalDocumentURL(LegalDocumentType documentType, Action<bool, string> callback)
		{
			if (m_plugin == null)
			{
				throw new UnityException("No plugin as been registered, call RegisterPlugin before RequestAccess");
			}
			m_legalDocumentCoroutine = HLCoroutine.Instance.StartCoroutine(RetrieveLegalDocumentURLCoroutine(documentType, callback));
		}

		public bool IsCountryGDPR()
		{
			if (m_plugin == null)
			{
				throw new UnityException("No plugin as been registered, call RegisterPlugin before RequestAccess");
			}
			if (m_currentCountry == null)
			{
				throw new UnityException("Country has no been set, call RequestAccess with a valid country.");
			}
			return CountryRequiresConsent();
		}

		private IEnumerator RetrieveLegalDocumentURLCoroutine(LegalDocumentType documentType, Action<bool, string> callback)
		{
			string url = m_plugin.GetLegalDocumentsFileURL();
			using (WWW www = new WWW(url))
			{
				yield return www;
				if (www.error != null)
				{
					callback(false, null);
					yield break;
				}
				try
				{
					string json = Encoding.UTF8.GetString(www.bytes);
					LegalDocumentsAPI legalDocumentsAPI = JsonUtility.FromJson<LegalDocumentsAPI>(json);
					if (legalDocumentsAPI != null)
					{
						switch (documentType)
						{
						case LegalDocumentType.PrivacyPolicy:
							callback(true, legalDocumentsAPI.PP);
							break;
						case LegalDocumentType.TermsOfUse:
							callback(true, legalDocumentsAPI.TOU);
							break;
						}
					}
				}
				catch (Exception)
				{
					callback(false, null);
				}
				finally
				{
					m_legalDocumentCoroutine = null;
				}
			}
		}

		private CountryRegulationIndexAPI.Country FindCountryData(string isoCountryCode)
		{
			CountryRegulationIndexAPI.Country[] countries = m_cacheData.m_countryIndex.countries;
			foreach (CountryRegulationIndexAPI.Country country in countries)
			{
				if (country.id.Equals(isoCountryCode, StringComparison.OrdinalIgnoreCase))
				{
					return country;
				}
			}
			return DefaultCountry;
		}

		private void CheckForPlayerAge(RequestAccessData data, string isoCountryCode)
		{
			if (CountryRequiresAgeGate() && data.m_playerAge <= 0)
			{
				m_plugin.RequestPlayerAge(delegate(int age)
				{
					data.m_playerAge = age;
					m_plugin.OnDataChange(data);
					CheckForConsent(data);
				});
			}
			else
			{
				CheckForConsent(data);
			}
		}

		private bool CountryRequiresAgeGate()
		{
			if (m_currentCountry.type.Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (m_currentCountry.type.Equals("consent", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return m_initialisationData.m_appAimedAtChildren;
		}

		private bool ConsentIsValid(RequestAccessData data)
		{
			if (data.m_lastConsentedAge == 0)
			{
				return false;
			}
			if (m_cacheData.m_versionData.L > data.m_lastConsentedLegalVersion)
			{
				return false;
			}
			bool flag = data.m_playerAge < m_currentCountry.age;
			bool flag2 = data.m_lastConsentedAge < data.m_lastConsentedTargetAge;
			if (flag2 != flag)
			{
				return false;
			}
			return true;
		}

		private void CheckForConsent(RequestAccessData data)
		{
			bool useRestrictedAds = UseRestrictedAds(data);
			if (CountryRequiresConsent() && !ConsentIsValid(data))
			{
				m_plugin.RequestConsent(useRestrictedAds, delegate
				{
					data.m_lastConsentedAge = data.m_playerAge;
					data.m_lastConsentedTargetAge = m_currentCountry.age;
					data.m_lastConsentedCountryVersion = m_cacheData.m_versionData.C;
					data.m_lastConsentedLegalVersion = m_cacheData.m_versionData.L;
					m_plugin.OnDataChange(data);
					m_plugin.OnAccessGranted(useRestrictedAds);
				});
			}
			else
			{
				m_plugin.OnAccessGranted(useRestrictedAds);
			}
		}

		private bool CountryRequiresConsent()
		{
			if (m_currentCountry.type.Equals("consent", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}

		private bool UseRestrictedAds(RequestAccessData data)
		{
			if (!CountryRequiresAgeGate())
			{
				return false;
			}
			if (data.m_playerAge >= m_currentCountry.age)
			{
				return false;
			}
			return true;
		}

		public void Dispose()
		{
			if (m_downloadCoroutine != null)
			{
				HLCoroutine.Instance.StopCoroutine(m_downloadCoroutine);
				m_downloadCoroutine = null;
			}
			if (m_legalDocumentCoroutine != null)
			{
				HLCoroutine.Instance.StopCoroutine(m_legalDocumentCoroutine);
				m_legalDocumentCoroutine = null;
			}
		}

		private string GetSaveFilePath()
		{
			return string.Format("{0}/{1}", Application.persistentDataPath, m_initialisationData.m_cacheFileName);
		}

		private void Initialise()
		{
			try
			{
				if (File.Exists(GetSaveFilePath()))
				{
					string text = File.ReadAllText(GetSaveFilePath(), Encoding.UTF8);
					if (text != null)
					{
						m_cacheData = JsonUtility.FromJson<LegalModuleCacheAPI>(text);
					}
				}
			}
			catch (Exception)
			{
			}
			if (m_cacheData == null)
			{
				m_cacheData = new LegalModuleCacheAPI();
				m_cacheData.m_versionData = JsonUtility.FromJson<VersionAPI>(m_initialisationData.m_packagedVersionJSON);
				if (m_cacheData.m_versionData == null)
				{
					SetState(UpdateState.UpdateFailed);
					throw new FormatException("String passed into m_packagedVersionJSON must be valid JSON");
				}
				m_cacheData.m_countryIndex = JsonUtility.FromJson<CountryRegulationIndexAPI>(m_initialisationData.m_packageCountryRegulationIndexJSON);
				if (m_cacheData.m_countryIndex == null || m_cacheData.m_countryIndex.countries == null)
				{
					SetState(UpdateState.UpdateFailed);
					throw new FormatException("String passed into m_packageCountryRegulationIndexJSON must be valid JSON");
				}
				SaveCache();
			}
			m_downloadCoroutine = HLCoroutine.Instance.StartCoroutine(StartVersionFileDownload());
		}

		private IEnumerator StartVersionFileDownload()
		{
			using (WWW www = new WWW(m_initialisationData.m_versionFileURL))
			{
				yield return www;
				if (www.error != null)
				{
					SetState(UpdateState.UpdateFailed);
					m_downloadCoroutine = null;
					yield break;
				}
				VersionAPI versionAPI = null;
				bool decodingFailed = false;
				try
				{
					string json = Encoding.UTF8.GetString(www.bytes);
					versionAPI = JsonUtility.FromJson<VersionAPI>(json);
				}
				catch (Exception)
				{
					decodingFailed = true;
				}
				if (decodingFailed || versionAPI == null)
				{
					SetState(UpdateState.UpdateFailed);
					m_downloadCoroutine = null;
					yield break;
				}
				if (m_cacheData.m_versionData.L != versionAPI.L)
				{
					m_cacheData.m_versionData.L = versionAPI.L;
					SaveCache();
				}
				if (versionAPI.C != m_cacheData.m_versionData.C)
				{
					IEnumerator nested = StartCountryRegulationIndexFileDownload(versionAPI.C);
					while (nested.MoveNext())
					{
						yield return nested.Current;
					}
				}
				else
				{
					SetState(UpdateState.UpToDate);
				}
			}
		}

		private IEnumerator StartCountryRegulationIndexFileDownload(int clientRegulationIndexVersion)
		{
			using (WWW www = new WWW(m_initialisationData.m_countryRegulationIndexFileURL))
			{
				yield return www;
				if (www.error == null)
				{
					string json = Encoding.UTF8.GetString(www.bytes);
					CountryRegulationIndexAPI countryRegulationIndexAPI = JsonUtility.FromJson<CountryRegulationIndexAPI>(json);
					if (countryRegulationIndexAPI != null)
					{
						m_cacheData.m_versionData.C = clientRegulationIndexVersion;
						m_cacheData.m_countryIndex = countryRegulationIndexAPI;
						SaveCache();
						SetState(UpdateState.UpToDate);
					}
				}
				else
				{
					SetState(UpdateState.UpdateFailed);
				}
			}
		}

		private void SaveCache()
		{
			string saveFilePath = GetSaveFilePath();
			string contents = JsonUtility.ToJson(m_cacheData);
			File.WriteAllText(saveFilePath, contents, Encoding.UTF8);
		}

		private void SetState(UpdateState newState)
		{
			if (newState != State)
			{
				State = newState;
			}
		}

		[Conditional("UNITY_EDITOR")]
		private void Log(string message)
		{
			OnOutput("[Legal] " + message);
		}
	}
}
