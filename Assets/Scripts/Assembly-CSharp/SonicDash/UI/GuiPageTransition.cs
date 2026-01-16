using System.Collections;
using UnityEngine;

namespace SonicDash.UI
{
	public abstract class GuiPageTransition : MonoBehaviour
	{
		public delegate void OnTranstionOutFinished();

		public void StartTransitionOut(GuiGroup page, OnTranstionOutFinished callback)
		{
			StartCoroutine(StartTransitionOutCoroutine(page, callback));
		}

		public void StartTransitionIn(GuiGroup page, OnTranstionOutFinished callback)
		{
			StartCoroutine(StartTransitionInCoroutine(page, callback));
		}

		private IEnumerator StartTransitionOutCoroutine(GuiGroup page, OnTranstionOutFinished callback)
		{
			yield return StartCoroutine(ProcessTransitionOut(page));
			if (callback != null)
			{
				callback();
			}
		}

		private IEnumerator StartTransitionInCoroutine(GuiGroup page, OnTranstionOutFinished callback)
		{
			yield return StartCoroutine(ProcessTransitionIn(page));
			if (callback != null)
			{
				callback();
			}
		}

		protected abstract IEnumerator ProcessTransitionOut(GuiGroup page);

		protected abstract IEnumerator ProcessTransitionIn(GuiGroup page);
	}
}
