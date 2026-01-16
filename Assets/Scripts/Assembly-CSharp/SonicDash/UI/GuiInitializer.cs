using System.Collections;
using SonicDash.Flow;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SonicDash.UI
{
	public class GuiInitializer : MonoSingleton<GuiInitializer>
	{
		[SerializeField]
		private MenuPageIdentifier m_defaultMenuPageIdentifier;

		[SerializeField]
		private DialogPageIdentifier m_defaultDialogPageIdentifier;

		[SerializeField]
		private OverlayPageIdentifier m_defaultOverlayPageIdentifier;

		[SerializeField]
		private MenuPageIdentifier[] m_alwaysLoadedMenuPages;

		[SerializeField]
		private DialogPageIdentifier[] m_alwaysLoadedDialogs;

		[SerializeField]
		private OverlayPageIdentifier[] m_alwaysLoadedOverlays;

		[SerializeField]
		private float defaultPixelDragThreshold = 8f;

		[SerializeField]
		private float defaultPixelDragDPI = 100f;

		[SerializeField]
		private EventSystem m_eventSystem;

		private static MenuPageIdentifier s_initialMenuPage;

		private static DialogPageIdentifier s_initialDialogPage;

		private static OverlayPageIdentifier s_initialOverlayPage;

		private static bool canOpen;

		private static bool open;

		public static void OverrideDefaultPage(MenuPageIdentifier page)
		{
			if (page != MenuPageIdentifier.None)
			{
				s_initialMenuPage = page;
			}
		}

		public static void OverrideDefaultPage(OverlayPageIdentifier page)
		{
			if (page != OverlayPageIdentifier.None)
			{
				s_initialOverlayPage = page;
			}
		}

		public static void OverrideDefaultPage(DialogPageIdentifier page)
		{
			if (page != DialogPageIdentifier.None)
			{
				s_initialDialogPage = page;
			}
		}

		public static void OpenPages()
		{
			canOpen = true;
			if (MonoSingleton<GuiInitializer>.Instance != null)
			{
				MonoSingleton<GuiInitializer>.Instance.Start();
			}
		}

		protected void Start()
		{
			FixPixelDragThreshold();
			if (canOpen && !open)
			{
				StartCoroutine(OpenGuiPages());
			}
		}

		private IEnumerator OpenGuiPages()
		{
			open = true;
			GuiPageLoader.InitialiseGUIPageLoader();
			if (m_alwaysLoadedMenuPages != null)
			{
				for (int i = 0; i < m_alwaysLoadedMenuPages.Length; i++)
				{
					GuiPageLoader.LoadPermanently((int)m_alwaysLoadedMenuPages[i]);
				}
			}
			if (m_alwaysLoadedDialogs != null)
			{
				for (int j = 0; j < m_alwaysLoadedDialogs.Length; j++)
				{
					GuiPageLoader.LoadPermanently((int)m_alwaysLoadedDialogs[j]);
				}
			}
			if (m_alwaysLoadedOverlays != null)
			{
				for (int k = 0; k < m_alwaysLoadedOverlays.Length; k++)
				{
					GuiPageLoader.LoadPermanently((int)m_alwaysLoadedOverlays[k]);
				}
			}
			if (GuiPageRegistry.Instance != null)
			{
				s_initialMenuPage = ((s_initialMenuPage != MenuPageIdentifier.None) ? s_initialMenuPage : m_defaultMenuPageIdentifier);
				s_initialDialogPage = ((s_initialDialogPage != DialogPageIdentifier.None) ? s_initialDialogPage : m_defaultDialogPageIdentifier);
				s_initialOverlayPage = ((s_initialOverlayPage != OverlayPageIdentifier.None) ? s_initialOverlayPage : m_defaultOverlayPageIdentifier);
			}
			if (s_initialMenuPage != MenuPageIdentifier.None)
			{
				MenuSystem.Instance.MoveToPage(s_initialMenuPage);
			}
			if (s_initialDialogPage != DialogPageIdentifier.None)
			{
				DialogSystem.Instance.ShowPage(s_initialDialogPage);
			}
			if (s_initialOverlayPage != OverlayPageIdentifier.None)
			{
				OverlaySystem.Instance.ShowPage(s_initialOverlayPage);
			}
			yield return null;
			BootFlow.HideCanvas();
		}

		public void ResetToInitialMenuPage()
		{
			if (s_initialMenuPage != MenuPageIdentifier.None)
			{
				MenuSystem.Instance.MoveToPage(s_initialMenuPage);
			}
		}

		private void FixPixelDragThreshold()
		{
			m_eventSystem.pixelDragThreshold = Mathf.RoundToInt(Screen.dpi / defaultPixelDragDPI * defaultPixelDragThreshold);
		}
	}
}
