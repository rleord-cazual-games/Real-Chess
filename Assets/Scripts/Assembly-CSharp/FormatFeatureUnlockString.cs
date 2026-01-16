using Hardlight.Localisation;
using UnityEngine;
using UnityEngine.UI;

public class FormatFeatureUnlockString : MonoBehaviour
{
	[SerializeField]
	private Text m_targetString;

	[SerializeField]
	private LanguageStringIdentifier m_sourceStringID;

	[SerializeField]
	private string m_featureName;

	private void OnEnable()
	{
		string format = HLLanguage.Strings.GetString(m_sourceStringID);
		int featureUnlockLevelByName = MonoSingleton<FeatureUnlockManager>.Instance.GetFeatureUnlockLevelByName(m_featureName);
		m_targetString.text = string.Format(format, featureUnlockLevelByName + 1);
	}
}
