using Hardlight.UI;
using SonicDash.Constants;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.UI
{
	public class TeamColouriserGradient : MonoBehaviour
	{
		[SerializeField]
		private Color[] StartColours = new Color[EnumUtilities.GetCount<CharacterDefines.Type>()];

		[SerializeField]
		private Color[] EndColours = new Color[EnumUtilities.GetCount<CharacterDefines.Type>()];

		public void Colourise(CharacterDefines.Type character)
		{
			Hardlight.UI.Gradient component = GetComponent<Hardlight.UI.Gradient>();
			Colourise(component, (int)character);
		}

		public void Colourise(Hardlight.UI.Gradient gradient, CharacterDefines.Type character)
		{
			Colourise(gradient, (int)character);
		}

		public void Colourise(Hardlight.UI.Gradient gradient, int index)
		{
			if (index <= StartColours.Length)
			{
				gradient.StartColour = StartColours[index];
				gradient.EndColour = EndColours[index];
			}
		}
	}
}
