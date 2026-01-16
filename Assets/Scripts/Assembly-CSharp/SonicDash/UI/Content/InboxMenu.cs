using System;
using System.Collections.Generic;
using Hardlight;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class InboxMenu : MenuPage
	{
		[SerializeField]
		public GameObject m_inboxBanner;

		[SerializeField]
		public GameObject m_inboxPanel;

		private bool m_shownNoInternetDialog;

		public int TotalInboxMessages { get; private set; }

		public bool InboxEmpty
		{
			get
			{
				return TotalInboxMessages == 0;
			}
			private set
			{
			}
		}

		public int UnreadInboxMessages
		{
			get
			{
				return MonoSingleton<InboxManager>.Instance ? MonoSingleton<InboxManager>.Instance.NumItems : 0;
			}
			set
			{
			}
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			Refresh();
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.InboxVisit, 1L);
			if (!m_shownNoInternetDialog && !ServerDispatch.EnsureConnectionNotifyUser(null))
			{
				m_shownNoInternetDialog = true;
			}
			if (!Ads.IsPlayerPurchaseMade)
			{
				Ads.DisplayBanner(false, false);
			}
		}

		public override void Hide()
		{
			base.Hide();
			HLEventDispatch.GenerateEvent("OnPauseCounterReset");
			Ads.CloseBanner(false);
		}

		private void LateUpdate()
		{
			if (MenuSystem.Instance.CurrentPage == this && MonoSingleton<InboxManager>.Instance.IsUpdated)
			{
				Refresh();
				MonoSingleton<InboxManager>.Instance.IsUpdated = false;
			}
		}

		public void Refresh()
		{
			MonoSingleton<InboxManager>.Instance.Refresh();
			TotalInboxMessages = MonoSingleton<InboxManager>.Instance.NumItems;
			if (m_inboxPanel == null)
			{
				return;
			}
			m_inboxBanner.SetActive(true);
			RectTransform rectTransform = (RectTransform)m_inboxPanel.transform;
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < rectTransform.childCount; i++)
			{
				Transform child = rectTransform.GetChild(i);
				if (child.gameObject.tag == "InboxBanner")
				{
					RectTransform item = (RectTransform)child;
					list.Add(item);
				}
			}
			int val = ((!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.DetailedUI)) ? 10 : 20);
			int num = Math.Min(MonoSingleton<InboxManager>.Instance.NumItems, val);
			for (int j = 0; j < list.Count; j++)
			{
				if (j < num)
				{
					InboxBanner componentInChildren = list[j].gameObject.GetComponentInChildren<InboxBanner>(true);
					componentInChildren.Setup(MonoSingleton<InboxManager>.Instance.GetItem(j));
				}
				else if (!list[j].gameObject.Equals(m_inboxBanner))
				{
					list[j].SetParent(null, false);
					UnityEngine.Object.Destroy(list[j].gameObject);
				}
				else
				{
					list[j].gameObject.SetActive(false);
				}
			}
			for (int k = list.Count; k < num; k++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_inboxBanner);
				RectTransform rectTransform2 = (RectTransform)gameObject.transform;
				rectTransform2.SetParent(rectTransform, false);
				InboxBanner componentInChildren2 = rectTransform2.gameObject.GetComponentInChildren<InboxBanner>();
				componentInChildren2.Setup(MonoSingleton<InboxManager>.Instance.GetItem(k));
			}
			m_raycasters = GetComponentsInChildren<GraphicRaycaster>(true);
		}

		public void ShowInboxIcon()
		{
			OverlayPage guiPageIfLoaded = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(48440092);
			if (guiPageIfLoaded != null)
			{
				MenuHud component = guiPageIfLoaded.gameObject.GetComponent<MenuHud>();
				if (component != null)
				{
					component.EnableInbox();
				}
			}
		}

		public void HideInboxIcon()
		{
			OverlayPage guiPageIfLoaded = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(48440092);
			if (guiPageIfLoaded != null)
			{
				MenuHud component = guiPageIfLoaded.gameObject.GetComponent<MenuHud>();
				if (component != null)
				{
					component.DisableInbox();
				}
			}
		}
	}
}
