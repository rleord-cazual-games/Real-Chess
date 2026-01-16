using SonicDash.Constants;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class TeamColouriser : MonoBehaviour
	{
		public static Color s_sonicColour = new Color(0f, 8f / 51f, 0.4627451f, 1f);

		public static Color s_tailsColour = new Color(81f / 85f, 29f / 51f, 2f / 51f);

		public static Color s_knucklesColour = new Color(0.8862745f, 0f, 0.30980393f);

		public static Color s_amyColour = new Color(13f / 15f, 0.4f, 0.6313726f);

		public static Color s_sticksColour = new Color(0.2509804f, 0.4f, 8f / 85f);

		public void OnEnable()
		{
			Image component = base.gameObject.GetComponent<Image>();
			CharacterDefines.Type characterSlot = PlayerState.Instance.GetCharacterSlot(1);
			Colourise(component, characterSlot);
		}

		public static void Colourise(Image image, CharacterDefines.Type currentCharacter)
		{
			switch (currentCharacter)
			{
			case CharacterDefines.Type.Sonic:
				image.color = s_sonicColour;
				break;
			case CharacterDefines.Type.Tails:
				image.color = s_tailsColour;
				break;
			case CharacterDefines.Type.Knuckles:
				image.color = s_knucklesColour;
				break;
			case CharacterDefines.Type.Amy:
				image.color = s_amyColour;
				break;
			case CharacterDefines.Type.Sticks:
				image.color = s_sticksColour;
				break;
			case CharacterDefines.Type.Shadow:
				image.color = s_sonicColour;
				break;
			default:
				image.color = s_sonicColour;
				break;
			}
		}
	}
}
