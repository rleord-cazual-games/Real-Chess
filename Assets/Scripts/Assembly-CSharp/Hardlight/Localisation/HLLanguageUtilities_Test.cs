using System.Collections;
using UnityEngine;

namespace Hardlight.Localisation
{
	public class HLLanguageUtilities_Test : MonoBehaviour
	{
		private void Start()
		{
			StartCoroutine(HLLanguageUtilitiesTests());
		}

		private IEnumerator HLLanguageUtilitiesTests()
		{
			yield return null;
			HLLanguage.State.ForceCurrentLanguage(HLLanguageState.Language.German);
			string formatedNumber = HLLanguage.Utilities.FormatNumber(1234567890L);
		}
	}
}
