using UnityEngine;

namespace Hardlight.Localisation
{
	public class HLLanguageStrings : MonoBehaviour
	{
		[SerializeField]
		private string m_stringFile;

		private HLStrings m_hlStrings;

		public string StringFile
		{
			get
			{
				return m_stringFile;
			}
		}

		public static bool IsLoaded { get; private set; }

		public void SetLiveStrings(HLLiveStrings liveStrings)
		{
			if (!(m_hlStrings == null))
			{
				m_hlStrings.SetLiveStrings(liveStrings);
			}
		}

		public string GetString(string stringID)
		{
			if (m_hlStrings == null)
			{
				return null;
			}
			return m_hlStrings.GetString(stringID);
		}

		public string GetString(LanguageStringIdentifier stringID)
		{
			if (m_hlStrings == null)
			{
				return null;
			}
			return m_hlStrings.GetString(stringID);
		}

		public void ReloadAll()
		{
			ResetAll();
			LoadAllStringFiles(HLLanguage.State.CurrentLanguage);
		}

		public void ResetAll()
		{
			m_hlStrings = null;
		}

		private void Start()
		{
			HLLanguage.Strings = this;
			LoadAllStringFiles(HLLanguage.State.CurrentLanguage);
		}

		private void OverridesAppliedHandler()
		{
			m_hlStrings.GenerateStringLookUp(true);
		}

		public void LoadAllStringFiles(HLLanguageState.Language language)
		{
			LoadStringsFile(m_stringFile, language);
		}

		private void LoadStringsFile(string stringFile, HLLanguageState.Language language)
		{
			string arg = string.Format("{0}_{1}", stringFile, language.ToString());
			string path = string.Format("{0}{1}", "Language Strings/", arg);
			GameObject gameObject = Resources.Load(path, typeof(GameObject)) as GameObject;
			if (gameObject != null)
			{
				m_hlStrings = gameObject.GetComponent<HLStrings>();
				if (m_hlStrings != null)
				{
					m_hlStrings.GenerateStringLookUp(false);
				}
			}
			IsLoaded = true;
		}
	}
}
