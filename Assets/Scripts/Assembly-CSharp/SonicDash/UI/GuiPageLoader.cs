using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace SonicDash.UI
{
	public class GuiPageLoader
	{
		private static Dictionary<int, string> m_sceneNameLookup = new Dictionary<int, string>();

		private static List<int> m_permanentScenes = new List<int>();

		public static void InitialiseGUIPageLoader()
		{
			InitaliseGUIPageLoaderFromEnum<OverlayPageIdentifier>("s_overlay_");
			InitaliseGUIPageLoaderFromEnum<MenuPageIdentifier>("s_menu_");
			InitaliseGUIPageLoaderFromEnum<DialogPageIdentifier>("s_dialog_");
		}

		private static void InitaliseGUIPageLoaderFromEnum<T>(string prefix)
		{
			Array values = Enum.GetValues(typeof(T));
			int num = 0;
			foreach (int item in values)
			{
				if (item != 0)
				{
					string value = string.Format("{0}{1}", prefix, Enum.GetName(typeof(T), item));
					m_sceneNameLookup.Add(item, value);
					num++;
				}
			}
		}

		public static void LoadSceneFromEnum<T>(T identifier)
		{
			LoadSceneFromValue(Convert.ToInt32(identifier));
		}

		public static void LoadSceneFromValue(int val)
		{
			string value;
			if (m_sceneNameLookup.TryGetValue(val, out value))
			{
				LoadSceneFromString(value);
			}
		}

		public static void LoadSceneFromValueAsync(int val)
		{
			string value;
			if (m_sceneNameLookup.TryGetValue(val, out value))
			{
				LoadSceneFromStringAsync(value);
			}
		}

		public static void LoadSceneFromString(string name)
		{
			SceneManager.LoadScene(name, LoadSceneMode.Additive);
		}

		public static void LoadSceneFromStringAsync(string name)
		{
			SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive);
		}

		public static void UnloadSceneFromValue(int val)
		{
			string value;
			if (!IsPermanentScene(val) && m_sceneNameLookup.TryGetValue(val, out value))
			{
				UnloadSceneFromString(value);
			}
		}

		private static void UnloadSceneFromString(string name)
		{
			SceneManager.UnloadScene(name);
		}

		public static string GetSceneFromID(int id)
		{
			string value;
			if (m_sceneNameLookup.TryGetValue(id, out value))
			{
				return value;
			}
			return string.Empty;
		}

		public static void LoadPermanently(int identifier)
		{
			if (!IsPermanentScene(identifier))
			{
				LoadSceneFromValue(identifier);
			}
			m_permanentScenes.Add(identifier);
		}

		public static bool IsPermanentScene(int identifier)
		{
			return m_permanentScenes.Contains(identifier);
		}
	}
}
