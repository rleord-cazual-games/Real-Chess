using SonicDash.Constants;
using SonicDash.Inventory;
using UnityEngine;

namespace SonicDash.UI
{
	public class CharacterOwnershipHelper : MonoBehaviour
	{
		[SerializeField]
		private CharacterDefines.Type m_character;

		public bool IsCharacterOwned
		{
			get
			{
				if (m_character != CharacterDefines.Type.None && MonoSingleton<CharacterUnLocks>.Instance != null)
				{
					return MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(m_character);
				}
				return false;
			}
			private set
			{
			}
		}

		public bool IsCharacterNotOwned
		{
			get
			{
				return !IsCharacterOwned;
			}
			private set
			{
			}
		}
	}
}
