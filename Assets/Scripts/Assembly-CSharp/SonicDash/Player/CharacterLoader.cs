using System;
using System.Collections.Generic;
using System.Text;
using SonicDash.Constants;
using SonicDash.UI.Content;
using UnityEngine;

namespace SonicDash.Player
{
	public class CharacterLoader : MonoSingleton<CharacterLoader>
	{
		public enum PrefabType
		{
			Full = 0,
			SideRunner = 1
		}

		private struct LoadedCharacterData
		{
			public CharacterDefines.Type m_character;

			public GameObject m_gameObject;

			public PrefabType m_prefabType;
		}

		private LoadedCharacterData[] m_currentCharacters = new LoadedCharacterData[3];

		private int[] m_specialCharacterSlots = new int[3];

		public int[] GetSpecialSetupSlots
		{
			get
			{
				return m_specialCharacterSlots;
			}
		}

		public bool SpecialLineUp { get; private set; }

		public void SetupDefault()
		{
			if (PendingTeamSize() == 0)
			{
				SetupFTUETeam();
			}
			if (!SpecialLineUp)
			{
				MonoSingleton<Team>.Instance.laneSelection = 1;
			}
		}

		public void SetupFTUETeam()
		{
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Setting initial team roster"))
			{
				playerStateWriter.PlayerState.SetCharacterSlots(new CharacterDefines.Type[3]
				{
					CharacterDefines.Type.None,
					CharacterDefines.Type.Sonic,
					CharacterDefines.Type.None
				});
			}
		}

		public int PendingTeamSize()
		{
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				if (PlayerState.Instance.GetCharacterSlot(i) != CharacterDefines.Type.None)
				{
					num++;
				}
			}
			return num;
		}

		public int LoadedTeamSize()
		{
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				if (m_currentCharacters[i].m_character != CharacterDefines.Type.None)
				{
					num++;
				}
			}
			return num;
		}

		public void SetSpecialCharacterLineUp(CharacterDefines.Type[] specialCharacterSlots)
		{
			MonoSingleton<Team>.Instance.ResetCurrentCharacters();
			SpecialLineUp = true;
			for (int i = 0; i < 3; i++)
			{
				m_specialCharacterSlots[i] = (int)specialCharacterSlots[i];
				TeamSwapInformation.UpdateTeam(i, specialCharacterSlots[i]);
			}
		}

		public void SetRegularCharacterLineUp()
		{
			SpecialLineUp = false;
			MonoSingleton<Team>.Instance.ResetCurrentCharacters();
			for (int i = 0; i < 3; i++)
			{
				if (m_currentCharacters[i].m_character != CharacterDefines.Type.None)
				{
					m_currentCharacters[i].m_character = CharacterDefines.Type.None;
				}
				TeamSwapInformation.UpdateTeam(i, (CharacterDefines.Type)PlayerState.Instance.CharacterSlots[i]);
			}
		}

		public void PerformCharacterLoading()
		{
			MonoSingleton<Team>.Instance.retrieveCameraDummy();
			int[] array = ((!SpecialLineUp) ? PlayerState.Instance.CharacterSlots : m_specialCharacterSlots);
			CharacterDefines.Type type = CharacterDefines.Type.None;
			type = MonoSingleton<Team>.Instance.GetCharacterType(MonoSingleton<Team>.Instance.laneSelection);
			if (type == CharacterDefines.Type.None)
			{
				type = (CharacterDefines.Type)array[1];
			}
			for (int i = 0; i < m_currentCharacters.Length; i++)
			{
				if (array[i] == (int)m_currentCharacters[i].m_character)
				{
					if (m_currentCharacters[i].m_character == type)
					{
						if (m_currentCharacters[i].m_prefabType != PrefabType.Full)
						{
							DestroyCharacterInSlot(i);
						}
					}
					else if (m_currentCharacters[i].m_prefabType != PrefabType.SideRunner)
					{
						DestroyCharacterInSlot(i);
					}
				}
				else
				{
					DestroyCharacterInSlot(i);
				}
			}
			LoadedCharacterData[] array2 = new LoadedCharacterData[3];
			for (int j = 0; j < 3; j++)
			{
				CharacterDefines.Type type2 = CharacterDefines.Type.None;
				if (!SpecialLineUp && (bool)MonoSingleton<Team>.Instance)
				{
					type2 = MonoSingleton<Team>.Instance.GetCharacterType(j);
				}
				if (type2 == CharacterDefines.Type.None)
				{
					type2 = (CharacterDefines.Type)array[j];
				}
				if (type2 == CharacterDefines.Type.None)
				{
					continue;
				}
				bool flag = false;
				for (int k = 0; k < m_currentCharacters.Length; k++)
				{
					if (m_currentCharacters[k].m_character == type2)
					{
						array2[j] = m_currentCharacters[k];
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					array2[j] = LoadCharacter(type2, (type2 != type) ? PrefabType.SideRunner : PrefabType.Full);
				}
			}
			Array.Copy(array2, m_currentCharacters, 3);
			List<GameObject> list = new List<GameObject>();
			List<CharacterDefines.Type> list2 = new List<CharacterDefines.Type>();
			for (int l = 0; l < m_currentCharacters.Length; l++)
			{
				if (m_currentCharacters[l].m_character != CharacterDefines.Type.None)
				{
					list2.Add(m_currentCharacters[l].m_character);
					list.Add(m_currentCharacters[l].m_gameObject);
				}
				else
				{
					list2.Add(CharacterDefines.Type.None);
					list.Add(null);
				}
			}
			MonoSingleton<Team>.Instance.InitialiseCharacters(list.ToArray(), list2.ToArray());
			HLEventDispatch.GenerateEvent("CharacterLoadingComplete");
		}

		public void UpdateCharacters()
		{
			PerformCharacterLoading();
		}

		private bool ContainsRepeatedCharacters(LoadedCharacterData[] characters)
		{
			for (int i = 0; i < characters.Length; i++)
			{
				if (characters[i].m_character == CharacterDefines.Type.None)
				{
					continue;
				}
				for (int j = i + 1; j < characters.Length; j++)
				{
					if (characters[i].m_character == characters[j].m_character)
					{
						return true;
					}
				}
			}
			return false;
		}

		private void DestroyCharacterInSlot(int slot)
		{
			GameObject obj = m_currentCharacters[slot].m_gameObject;
			UnityEngine.Object.Destroy(obj);
			m_currentCharacters[slot].m_character = CharacterDefines.Type.None;
			m_currentCharacters[slot].m_gameObject = null;
		}

		private LoadedCharacterData LoadCharacter(CharacterDefines.Type character, PrefabType prefabType)
		{
			StringBuilder stringBuilder = new StringBuilder(150);
			stringBuilder.Append("Characters/");
			stringBuilder.Append(CharacterDefines.GetProductName(character));
			stringBuilder.Append("/");
			stringBuilder.Append(CharacterDefines.GetSceneName(character));
			if (prefabType == PrefabType.SideRunner)
			{
				stringBuilder.Append("_SideRunner");
			}
			GameObject gameObject = Resources.Load(stringBuilder.ToString(), typeof(GameObject)) as GameObject;
			LoadedCharacterData result = default(LoadedCharacterData);
			if (gameObject != null)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
				result.m_character = character;
				result.m_gameObject = gameObject2;
				result.m_prefabType = prefabType;
			}
			return result;
		}
	}
}
