using System.Collections;
using UnityEngine;

namespace SonicDash.UI
{
	[RequireComponent(typeof(Canvas))]
	[RequireComponent(typeof(CanvasGroup))]
	public class MenuBloomTransition : MonoSingleton<MenuBloomTransition>
	{
		[SerializeField]
		private float m_maxAlpha = 1f;

		private CanvasGroup m_canvasGroup;

		private bool m_enabled;

		private bool m_stalled;

		public void StartTransition(float halfDuration, bool stopAtWhite = false)
		{
			if (!m_enabled)
			{
				StartCoroutine(DoTransition(halfDuration, stopAtWhite));
			}
		}

		public void FinishTransition()
		{
			m_stalled = false;
		}

		protected override void Awake()
		{
			base.Awake();
			m_canvasGroup = GetComponent<CanvasGroup>();
		}

		private IEnumerator DoTransition(float halfDuration, bool stopAtWhite)
		{
			m_enabled = true;
			float transitionTime = 0f;
			m_stalled = stopAtWhite;
			while (transitionTime < halfDuration)
			{
				m_canvasGroup.alpha = Mathf.Lerp(0f, m_maxAlpha, transitionTime / halfDuration);
				transitionTime += TimeDelta.Independent;
				yield return null;
			}
			while (m_stalled)
			{
				yield return null;
			}
			while (transitionTime > 0f)
			{
				m_canvasGroup.alpha = Mathf.Lerp(0f, m_maxAlpha, transitionTime / halfDuration);
				transitionTime -= TimeDelta.Independent;
				yield return null;
			}
			m_canvasGroup.alpha = 0f;
			m_enabled = false;
		}
	}
}
