using System.Text;
using Hardlight.Localisation;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash
{
	public class LoadingDots : MonoBehaviour
	{
		private float m_timeAccum;

		private Text m_label;

		private string m_loadingString = string.Empty;

		private bool m_loaded;

		private int m_currStep;

		private const float m_timeStep = 0.5f;

		private const int m_numSteps = 4;

		private void Start()
		{
			m_label = GetComponent<Text>();
			UpdateLoadingText();
		}

		private void Update()
		{
			m_timeAccum += Time.deltaTime;
			if (m_timeAccum > 0.5f)
			{
				m_timeAccum = 0f;
				if (m_currStep >= 4)
				{
					m_currStep = 0;
				}
				else
				{
					m_currStep++;
				}
				UpdateLoadingText();
			}
		}

		private void UpdateLoadingText()
		{
			if (!m_loaded && HLLanguage.Strings != null && HLLanguageStrings.IsLoaded)
			{
				m_loadingString = HLLanguage.Strings.GetString(LanguageStringIdentifier.LOADING);
				m_loaded = true;
			}
			if (m_loaded)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(m_loadingString);
				for (int i = 0; i < m_currStep; i++)
				{
					stringBuilder.Append(".");
				}
				m_label.text = stringBuilder.ToString();
			}
		}
	}
}
