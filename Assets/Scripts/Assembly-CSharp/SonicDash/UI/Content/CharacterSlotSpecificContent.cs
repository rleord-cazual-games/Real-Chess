using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class CharacterSlotSpecificContent : CharacterSpecificContent
	{
		[SerializeField]
		private int m_slot;

		[SerializeField]
		private bool m_characterSelectSlot;

		public int Slot
		{
			get
			{
				return m_slot;
			}
		}

		public bool ValidCharacterSelected
		{
			get
			{
				return GetCharacterContent() != null;
			}
			private set
			{
			}
		}

		public void Refresh()
		{
			SetFromCharacterToLoad();
		}

		public Sprite GetCharacterImage()
		{
			GameObject characterContent = GetCharacterContent();
			if (characterContent == null)
			{
				return null;
			}
			Image component = characterContent.GetComponent<Image>();
			return component.sprite;
		}

		protected void OnEnable()
		{
			SetFromCharacterToLoad();
		}

		private void SetFromCharacterToLoad()
		{
			if (m_characterSelectSlot)
			{
				SetCharacter(CharacterSelectPage.Instance.GetCharacterInSlot(m_slot));
			}
			else
			{
				SetCharacter(PlayerState.Instance.GetCharacterSlot(m_slot));
			}
		}
	}
}
