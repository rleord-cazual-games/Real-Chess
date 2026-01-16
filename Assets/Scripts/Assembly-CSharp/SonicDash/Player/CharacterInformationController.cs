using System.Text;
using SonicDash.Constants;
using SonicDash.Player.Components;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Player
{
	public class CharacterInformationController : MonoSingleton<CharacterInformationController>
	{
		private TeamSwapCharacterInformation[] m_characterInfoDictionary;

		public TeamSwapCharacterInformation GetTeamSwapCharacterInformation(CharacterDefines.Type character)
		{
			if ((int)character < m_characterInfoDictionary.Length)
			{
				return m_characterInfoDictionary[(int)character];
			}
			return null;
		}

		private void Start()
		{
			m_characterInfoDictionary = new TeamSwapCharacterInformation[EnumUtilities.GetCount<CharacterDefines.Type>()];
			PopulateDictionary();
		}

		private void PopulateDictionary()
		{
			for (int i = 0; i < EnumUtilities.GetCount<CharacterDefines.Type>(); i++)
			{
				CharacterDefines.Type character = (CharacterDefines.Type)i;
				m_characterInfoDictionary[i] = LoadInformationPrefab(character);
			}
		}

		private TeamSwapCharacterInformation LoadInformationPrefab(CharacterDefines.Type character)
		{
			StringBuilder stringBuilder = new StringBuilder(100);
			if (character == CharacterDefines.Type.None)
			{
				stringBuilder.Append("Characters/None_info");
			}
			else
			{
				stringBuilder.Append("Characters/");
				stringBuilder.Append(CharacterDefines.GetProductName(character));
				stringBuilder.Append("/");
				stringBuilder.Append(CharacterDefines.GetSceneName(character));
				stringBuilder.Append("_info");
			}
			GameObject gameObject = Resources.Load(stringBuilder.ToString(), typeof(GameObject)) as GameObject;
			if (gameObject != null)
			{
				GameObject gameObject2 = Object.Instantiate(gameObject);
				gameObject2.transform.parent = base.transform;
				TeamSwapCharacterInformation component = gameObject2.GetComponent<TeamSwapCharacterInformation>();
				if (component != null)
				{
					return component;
				}
			}
			return null;
		}
	}
}
