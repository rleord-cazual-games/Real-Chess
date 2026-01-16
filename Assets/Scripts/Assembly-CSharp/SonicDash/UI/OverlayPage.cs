using UnityEngine;

namespace SonicDash.UI
{
	public class OverlayPage : GuiPage
	{
		public enum OverlayTarget
		{
			Background = 0,
			Menu = 1,
			Dialog = 2
		}

		public static readonly string[] LayersForTargets = new string[3] { "Background UI", "Menu UI", "Dialog UI" };

		[SerializeField]
		protected OverlayTarget m_overlayTarget;

		[SerializeField]
		private bool m_useFadeTransition = true;

		public OverlayTarget Target
		{
			get
			{
				return m_overlayTarget;
			}
			set
			{
				if (value != m_overlayTarget)
				{
					m_overlayTarget = value;
					Utilities.SetLayerRecursively(base.gameObject, LayersForTargets[(int)m_overlayTarget]);
					if (Application.isPlaying)
					{
						StartCoroutine(FindUICameraForCanvas());
					}
				}
			}
		}

		[HideInInspector]
		public override void Hide()
		{
			base.Hide();
		}

		public override void Close()
		{
			OverlaySystem.Instance.HidePage(this);
		}

		[HideInInspector]
		protected override void ShowComplete()
		{
			base.ShowComplete();
		}

		protected override string CameraTagForCanvas()
		{
			if (Target == OverlayTarget.Background)
			{
				return "Background Camera";
			}
			if (Target == OverlayTarget.Menu)
			{
				return "Menu Camera";
			}
			if (Target == OverlayTarget.Dialog)
			{
				return "Dialog Camera";
			}
			return null;
		}

		private void DialogSystemOpenedHandler()
		{
			SetInteractable(false);
		}

		private void DialogSystemClosedHandler()
		{
			SetInteractable(true);
		}

		protected override GuiPageTransition GetTransition()
		{
			return (!m_useFadeTransition) ? null : FadeTransition.Instance;
		}
	}
}
