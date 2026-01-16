using UnityEngine;

namespace SonicDash.UI
{
	public class MenuPage : GuiPage
	{
		[SerializeField]
		[Tooltip("Whether this page should trigger a fade-to-white effect on hide")]
		protected bool m_fadeTransition = true;

		public override void Close()
		{
			if (MenuSystem.Instance.CanMoveBack)
			{
				MenuSystem.Instance.MoveToPreviousPage();
			}
			else
			{
				MenuSystem.Instance.CloseAllPages();
			}
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (m_immediatelyInteractable && !DialogSystem.Instance.Empty)
			{
				SetInteractable(false);
			}
		}

		[HideInInspector]
		public override void Hide()
		{
			base.Hide();
			DialogSystem.Instance.OnSystemOpened -= DialogSystemOpenedHandler;
			DialogSystem.Instance.OnSystemClosed -= DialogSystemClosedHandler;
			if (m_fadeTransition)
			{
				MonoSingleton<MenuBloomTransition>.Instance.StartTransition(m_pageTransitionDelay);
			}
		}

		[HideInInspector]
		protected override void ShowComplete()
		{
			DialogSystem.Instance.OnSystemOpened += DialogSystemOpenedHandler;
			DialogSystem.Instance.OnSystemClosed += DialogSystemClosedHandler;
			base.ShowComplete();
			if (!m_immediatelyInteractable)
			{
				SetInteractable(DialogSystem.Instance.Empty);
			}
		}

		protected override string CameraTagForCanvas()
		{
			return "Menu Camera";
		}

		protected override GuiPageTransition GetTransition()
		{
			return FadeTransition.Instance;
		}

		private void DialogSystemOpenedHandler()
		{
			SetInteractable(false);
		}

		private void DialogSystemClosedHandler()
		{
			SetInteractable(true);
		}
	}
}
