using System.Collections.Generic;
using SonicDash.Utils;

namespace SonicDash.UI
{
	public sealed class GuiPageRegistry
	{
		public delegate void OnComplete(GuiPage page);

		public static readonly GuiPageRegistry Instance = new GuiPageRegistry();

		private List<int> s_loadingScenes = new List<int>();

		private Dictionary<int, GuiPage> s_menuPages = new Dictionary<int, GuiPage>();

		private List<Pair<int, OnComplete>> m_pendingDelegates = new List<Pair<int, OnComplete>>();

		private GuiPageRegistry()
		{
		}

		public void PrimePage(int identifier)
		{
			if (identifier != 0 && !IsLoaded(identifier) && !IsLoading(identifier))
			{
				s_loadingScenes.Add(identifier);
				GuiPageLoader.LoadSceneFromValueAsync(identifier);
			}
		}

		public void LoadGuiPage<T>(int identifier, OnComplete onComplete) where T : GuiPage
		{
			GuiPage value = null;
			if (s_menuPages.TryGetValue(identifier, out value) && value != null)
			{
				if (onComplete != null)
				{
					onComplete(value);
				}
				return;
			}
			if (onComplete != null)
			{
				m_pendingDelegates.Add(new Pair<int, OnComplete>(identifier, onComplete));
			}
			if (!IsLoading(identifier))
			{
				s_loadingScenes.Add(identifier);
				GuiPageLoader.LoadSceneFromValue(identifier);
			}
		}

		public void UnloadGuiPage(int identifier)
		{
			GuiPageLoader.UnloadSceneFromValue(identifier);
		}

		public GuiPage GetGuiPageIfLoaded(int identifier)
		{
			GuiPage value = null;
			s_menuPages.TryGetValue(identifier, out value);
			return value;
		}

		public bool IsLoaded(int identifier)
		{
			return s_menuPages.ContainsKey(identifier);
		}

		public bool IsLoading(int identifier)
		{
			return s_loadingScenes.Contains(identifier);
		}

		public T GetGuiPageIfLoaded<T>(int identifier) where T : GuiPage
		{
			GuiPage value = null;
			s_menuPages.TryGetValue(identifier, out value);
			return value as T;
		}

		public T GetGuiPageIfLoaded<T>() where T : GuiPage
		{
			foreach (GuiPage value in s_menuPages.Values)
			{
				T val = value as T;
				if (val != null)
				{
					return val;
				}
			}
			return (T)null;
		}

		public List<T> GetGuiPages<T>() where T : GuiPage
		{
			List<T> list = new List<T>();
			foreach (GuiPage value in s_menuPages.Values)
			{
				T val = value as T;
				if (val != null)
				{
					list.Add(val);
				}
			}
			return list;
		}

		public void RegisterGuiPage(GuiPage page)
		{
			int num = GuiList.IdentifierToCRC(page.Identifier);
			s_menuPages[num] = page;
			s_loadingScenes.Remove(num);
			int num2 = 0;
			while (num2 < m_pendingDelegates.Count)
			{
				if (m_pendingDelegates[num2].First == num)
				{
					m_pendingDelegates[num2].Second(page);
					m_pendingDelegates.RemoveAt(num2);
				}
				else
				{
					num2++;
				}
			}
		}

		public void UnregisterGuiPage(GuiPage page)
		{
			s_menuPages[GuiList.IdentifierToCRC(page.Identifier)] = null;
		}
	}
}
