using UnityEngine;

namespace Hardlight.Localisation
{
	public class HLLanguageState_Test : MonoBehaviour
	{
		private void Start()
		{
			HLLanguageState state = HLLanguage.State;
			HLLanguageState.Language currentLanguage = state.CurrentLanguage;
			HLLanguageState.Locale currentLocale = state.CurrentLocale;
			if (currentLanguage == HLLanguageState.Language.English_UK)
			{
			}
			if (currentLocale == HLLanguageState.Locale.Brazil)
			{
			}
			HLLanguage.State.ForceCurrentLanguage(HLLanguageState.Language.Korean);
			currentLanguage = state.CurrentLanguage;
		}
	}
}
