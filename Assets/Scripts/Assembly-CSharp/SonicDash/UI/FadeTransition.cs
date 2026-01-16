using System.Collections;
using UnityEngine;

namespace SonicDash.UI
{
	public class FadeTransition : GuiPageTransition
	{
		private const float TransitionInTime = 0.3333f;

		private const float TransitionInTimeDialog = 0.2f;

		private const float TransitionInTimeOverlay = 0.1f;

		private const float TransitionOutTime = 0.3333f;

		private const float TransitionOutTimeDialog = 0.2f;

		private const float TransitionOutTimeOverlay = 0.1f;

		public static FadeTransition Instance { get; private set; }

		protected void Awake()
		{
			Instance = this;
		}

		private float GetTransitionInTime(GuiGroup page)
		{
			if (page.ShowDuration < 0f)
			{
				if (page as DialogPage != null)
				{
					return 0.2f;
				}
				if (page as OverlayPage != null)
				{
					return 0.1f;
				}
				return 0.3333f;
			}
			return page.ShowDuration;
		}

		private float GetTransitionOutTime(GuiGroup page)
		{
			if (page.HideDuration < 0f)
			{
				if (page as DialogPage != null)
				{
					return 0.2f;
				}
				if (page as OverlayPage != null)
				{
					return 0.1f;
				}
				return 0.3333f;
			}
			return page.HideDuration;
		}

		protected override IEnumerator ProcessTransitionOut(GuiGroup page)
		{
			if (!(page.PageCanvasGroup != null))
			{
				yield break;
			}
			float transitionTime = 0f;
			float transitionOutTime = GetTransitionOutTime(page);
			float transitionOutTimeRecip = 1f / transitionOutTime;
			while (transitionTime < 1f)
			{
				if (page == null || page.PageCanvasGroup == null)
				{
					yield break;
				}
				transitionTime += TimeDelta.Independent * transitionOutTimeRecip;
				page.PageCanvasGroup.alpha = Mathf.Pow(1f - Mathf.Clamp01(transitionTime), 1f);
				yield return null;
			}
			page.PageCanvasGroup.alpha = 0f;
		}

		protected override IEnumerator ProcessTransitionIn(GuiGroup page)
		{
			if (!(page.PageCanvasGroup != null))
			{
				yield break;
			}
			float transitionTime = 0f;
			float transitionInTime = GetTransitionInTime(page);
			float transitionInTimeRecip = 1f / transitionInTime;
			page.PageCanvasGroup.alpha = 0f;
			yield return null;
			while (transitionTime < 1f)
			{
				if (page == null || page.PageCanvasGroup == null)
				{
					yield break;
				}
				transitionTime += TimeDelta.Independent * transitionInTimeRecip;
				page.PageCanvasGroup.alpha = Mathf.Pow(Mathf.Clamp01(transitionTime), 1f);
				yield return null;
			}
			page.PageCanvasGroup.alpha = 1f;
		}
	}
}
