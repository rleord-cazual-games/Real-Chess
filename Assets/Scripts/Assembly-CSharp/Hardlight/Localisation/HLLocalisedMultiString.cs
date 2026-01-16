using UnityEngine;
using UnityEngine.UI;

namespace Hardlight.Localisation
{
	[RequireComponent(typeof(Text))]
	public class HLLocalisedMultiString : MonoBehaviour
	{
		public LanguageStringIdentifier[] m_stringIDs;

		private Text m_targetLabel;

		private bool m_stringSet;

		private void Start()
		{
			m_targetLabel = GetComponent<Text>();
			UpdateString();
		}

		private void UpdateString()
		{
			if (m_stringIDs == null || !HLLanguageStrings.IsLoaded)
			{
				m_targetLabel.text = string.Empty;
				return;
			}
			int num = Random.Range(0, m_stringIDs.Length - 1);
			m_targetLabel.text = HLLanguage.Strings.GetString(m_stringIDs[num]);
			m_stringSet = true;
		}

		private void Update()
		{
			if (!m_stringSet)
			{
				UpdateString();
			}
		}
	}
}
