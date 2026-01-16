using System;
using System.Collections.Generic;
using SonicDash.Events;
using SonicDash.FTUE;

namespace SonicDash.UI
{
	public sealed class OverlaySystem
	{
		public delegate void OnLoaded(OverlayPage page);

		public static readonly OverlaySystem Instance = new OverlaySystem();

		private List<OverlayPage> m_openPages = new List<OverlayPage>();

		private List<OverlayPage> m_pendingClosures = new List<OverlayPage>();

		private List<OverlayPage> m_pendingShows = new List<OverlayPage>();

		private OverlaySystem()
		{
		}

		public void ShowPage(OverlayPage page)
		{
			if (!IsOpen(page))
			{
				page.m_onShowComplete.AddListener(PageOpenedHandler);
				page.Show(null);
				m_openPages.Add(page);
			}
		}

		public void ShowPage(OverlayPageIdentifier identifier)
		{
			ShowPage(identifier, null);
		}

		public void ShowPage(OverlayPageIdentifier identifier, OnLoaded callback)
		{
			GuiPageRegistry.Instance.LoadGuiPage<OverlayPage>((int)identifier, delegate(GuiPage page)
			{
				if (callback != null)
				{
					callback((OverlayPage)page);
				}
				if (page.IsHidden)
				{
					ShowPage((OverlayPage)page);
				}
				else if (page.IsClosing)
				{
					m_pendingShows.Add((OverlayPage)page);
				}
			});
		}

		public void HidePage(OverlayPage page)
		{
			if (IsOpen(page))
			{
				if (!page.IsTranstioning)
				{
					page.OnPageTransitionDelayElapsed += PageClosedHandler;
					page.Hide();
				}
				else
				{
					m_pendingClosures.Add(page);
				}
				m_openPages.Remove(page);
			}
		}

		private void PageClosedHandler(GuiPage page)
		{
			page.OnPageTransitionDelayElapsed -= PageClosedHandler;
			int num = 0;
			while (num < m_pendingShows.Count)
			{
				if (m_pendingShows[num] != null && !m_pendingShows[num].IsClosing)
				{
					ShowPage(m_pendingShows[num]);
					m_pendingShows.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
			if (!IsOpen((OverlayPage)page))
			{
				GuiPageLoader.UnloadSceneFromValue(GuiList.IdentifierToCRC(page.Identifier));
			}
		}

		private void PageOpenedHandler()
		{
			int num = 0;
			while (num < m_pendingClosures.Count)
			{
				if (m_pendingClosures[num] != null && !m_pendingClosures[num].IsTranstioning)
				{
					m_pendingClosures[num].OnPageTransitionDelayElapsed += PageClosedHandler;
					m_pendingClosures[num].Hide();
					m_pendingClosures.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
		}

		public void HidePage(OverlayPageIdentifier identifier)
		{
			HidePage(GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>((int)identifier));
		}

		public bool IsOpen(OverlayPage page)
		{
			if (page == null)
			{
				return false;
			}
			return m_openPages.Contains(page);
		}

		public bool IsOpen(OverlayPageIdentifier identifier)
		{
			return IsOpen(GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>((int)identifier));
		}

		public bool AnyOpen()
		{
			return m_openPages.Count > 0;
		}

		public void LoadInGameOverlays(Event currentEvent)
		{
			Array values = Enum.GetValues(typeof(OverlayPageIdentifier));
			foreach (int item in values)
			{
				if (ShouldLoadInGame((OverlayPageIdentifier)item, currentEvent))
				{
					GuiPageLoader.LoadPermanently(item);
				}
			}
		}

		private bool ShouldLoadInGame(OverlayPageIdentifier identifier, Event currentEvent)
		{
			switch (identifier)
			{
			case OverlayPageIdentifier.ingame_mission:
			case OverlayPageIdentifier.sprite_ingame_feedback:
			case OverlayPageIdentifier.combo:
			case OverlayPageIdentifier.ingame_ringsbanked:
			case OverlayPageIdentifier.ingame_combo_protected:
			case OverlayPageIdentifier.ingameHUD:
			case OverlayPageIdentifier.ingame_dashchargedprompt:
			case OverlayPageIdentifier.ingame_floating_score:
			case OverlayPageIdentifier.ingame_freerevive:
			case OverlayPageIdentifier.ingame_switch:
			case OverlayPageIdentifier.ingame_friend_score:
			case OverlayPageIdentifier.ingame_countdown:
				return true;
			case OverlayPageIdentifier.menu_background:
			case OverlayPageIdentifier.info_results:
			case OverlayPageIdentifier.dialog_background:
			case OverlayPageIdentifier.info:
			case OverlayPageIdentifier.game_swipe:
			case OverlayPageIdentifier.purchase_blocker:
			case OverlayPageIdentifier.debug_display:
			case OverlayPageIdentifier.debug_status:
				return false;
			case OverlayPageIdentifier.eggman_ftue_01:
			case OverlayPageIdentifier.eggman_ftue_04:
			case OverlayPageIdentifier.eggman_ftue_02:
			case OverlayPageIdentifier.eggman_ftue_03:
				if (currentEvent != null && currentEvent.Def.SpecialBoss != null && currentEvent.Def.SpecialBoss != string.Empty)
				{
					return MonoSingleton<FTUEManager>.Instance.ShowBossTutorial;
				}
				break;
			case OverlayPageIdentifier.event_pop_up:
			case OverlayPageIdentifier.ingame_event:
				return currentEvent != null;
			case OverlayPageIdentifier.gesture_up:
			case OverlayPageIdentifier.gesture_right:
			case OverlayPageIdentifier.ftue_enerbeam:
			case OverlayPageIdentifier.ftue_text_box:
			case OverlayPageIdentifier.gesture_taps:
			case OverlayPageIdentifier.ftue_dash_bar:
			case OverlayPageIdentifier.gesture_left:
			case OverlayPageIdentifier.gesture_success:
			case OverlayPageIdentifier.gesture_down:
				return MonoSingleton<FTUEManager>.Instance.GameplayTutorialInProgress;
			case OverlayPageIdentifier.knuckle_slam:
				return MonoSingleton<FTUEManager>.Instance.ShowKnucklesTutorial;
			case OverlayPageIdentifier.shadow_ftue_01:
			case OverlayPageIdentifier.shadow_ftue_02:
			case OverlayPageIdentifier.shadow_ftue_03:
				return MonoSingleton<FTUEManager>.Instance.ShowShadowTutorial;
			}
			return false;
		}
	}
}
