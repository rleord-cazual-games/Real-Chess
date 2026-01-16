using UnityEngine;

namespace Hardlight.Localisation
{
	public class HLLanguage
	{
		private static GameObject s_languageObject;

		public static HLLanguageState State { get; set; }

		public static HLLanguageStrings Strings { get; set; }

		public static HLLanguageUtilities Utilities { get; set; }

		private static BehaviourType FindLanguageBehaviour<BehaviourType>() where BehaviourType : MonoBehaviour
		{
			BehaviourType val = (BehaviourType)null;
			if (s_languageObject != null)
			{
				val = s_languageObject.GetComponent<BehaviourType>();
			}
			if (val == null)
			{
				val = Object.FindObjectOfType(typeof(BehaviourType)) as BehaviourType;
				s_languageObject = val.gameObject;
			}
			return val;
		}
	}
}
