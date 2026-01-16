using UnityEngine;

namespace Hardlight.Localisation
{
	public class HLLanguageFontManager : MonoSingleton<HLLanguageFontManager>
	{
		[SerializeField]
		private Font[] m_baseFonts;
	}
}
