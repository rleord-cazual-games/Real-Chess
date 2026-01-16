using SonicDash.Constants;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI
{
	public class CharacterInfoDialog : DialogPage
	{
		private CharacterDefines.Type m_character;

		[SerializeField]
		private UnityEvent m_onSonicDialog;

		[SerializeField]
		private UnityEvent m_onTailsDialog;

		[SerializeField]
		private UnityEvent m_onKnucklesDialog;

		[SerializeField]
		private UnityEvent m_onAmyDialog;

		[SerializeField]
		private UnityEvent m_onSticksDialog;

		public void SetUpDialog(CharacterDefines.Type character)
		{
			m_character = character;
			switch (m_character)
			{
			case CharacterDefines.Type.Sonic:
				m_onSonicDialog.Invoke();
				break;
			case CharacterDefines.Type.Tails:
				m_onTailsDialog.Invoke();
				break;
			case CharacterDefines.Type.Knuckles:
				m_onKnucklesDialog.Invoke();
				break;
			case CharacterDefines.Type.Amy:
				m_onAmyDialog.Invoke();
				break;
			case CharacterDefines.Type.Sticks:
				m_onSticksDialog.Invoke();
				break;
			}
		}
	}
}
