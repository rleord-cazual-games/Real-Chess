using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CanvasGroupFader : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup target;

	[SerializeField]
	private float delay;

	[SerializeField]
	private float fadeSpeed;

	[SerializeField]
	private float targetValue;

	[SerializeField]
	private bool triggerOnEnable = true;

	[SerializeField]
	private UnityEvent OnFadeStart;

	[SerializeField]
	private UnityEvent OnFadeComplete;

	private bool fading;

	private void OnEnable()
	{
		if (triggerOnEnable && !fading)
		{
			StartCoroutine(Fade());
		}
	}

	private void OnDisable()
	{
		if (fading)
		{
			OnFadeComplete.Invoke();
		}
		StopAllCoroutines();
		fading = false;
	}

	public void Trigger_Fade()
	{
		if (!fading)
		{
			StartCoroutine(Fade());
		}
	}

	private IEnumerator Fade()
	{
		OnFadeStart.Invoke();
		fading = true;
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		float start = target.alpha;
		float d = 0f;
		while (d < fadeSpeed)
		{
			target.alpha = Mathf.Lerp(start, targetValue, d / fadeSpeed);
			d += Time.deltaTime;
			yield return null;
		}
		target.alpha = targetValue;
		fading = false;
		OnFadeComplete.Invoke();
	}
}
