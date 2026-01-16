using UnityEngine;
using UnityEngine.UI;

public class UIScrollRectFocus : MonoBehaviour
{
	public enum Mode
	{
		CentreSelected = 0,
		ContainSelected = 1
	}

	public float m_lerpSpeed = 5f;

	public bool m_vertical;

	public Mode m_mode = Mode.ContainSelected;

	protected ScrollRect m_scrollRect;

	private RectTransform m_rectTransform;

	private RectTransform m_contentRectTransform;

	private RectTransform m_selectedRectTransform;

	private Vector2 m_prevNormalizedPosition;

	private int m_instant;

	private bool m_initialised;

	protected virtual void Awake()
	{
		Initialise();
	}

	private void Initialise()
	{
		if (!m_initialised)
		{
			m_scrollRect = GetComponent<ScrollRect>();
			m_rectTransform = GetComponent<RectTransform>();
			m_contentRectTransform = m_scrollRect.content;
			m_selectedRectTransform = null;
			m_initialised = true;
		}
	}

	public void SetSelectedItem(GameObject obj, bool instant = false)
	{
		if (!m_initialised)
		{
			Initialise();
		}
		if (obj != null)
		{
			m_selectedRectTransform = obj.GetComponent<RectTransform>();
		}
		else
		{
			m_selectedRectTransform = null;
		}
		m_prevNormalizedPosition = m_scrollRect.normalizedPosition;
		if (instant)
		{
			m_instant = 2;
			UpdateScrolling(true);
		}
	}

	protected virtual void Update()
	{
		UpdateScrolling(m_instant > 0);
		if (m_instant > 0)
		{
			m_instant--;
		}
	}

	private void UpdateScrolling(bool instant)
	{
		if (!(m_selectedRectTransform != null))
		{
			return;
		}
		if (m_instant <= 0 && (m_scrollRect.normalizedPosition - m_prevNormalizedPosition).magnitude > 0.001f)
		{
			m_selectedRectTransform = null;
		}
		if (m_selectedRectTransform != null)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			if (!m_vertical)
			{
				num = m_selectedRectTransform.localPosition.x - m_contentRectTransform.rect.xMin;
				num2 = m_contentRectTransform.rect.width - m_rectTransform.rect.width;
				num3 = m_scrollRect.normalizedPosition.x * num2;
				num6 = m_rectTransform.rect.width * 0.5f;
				num7 = m_selectedRectTransform.rect.width * 0.5f;
			}
			else
			{
				num = m_selectedRectTransform.localPosition.y - m_contentRectTransform.rect.yMin;
				num2 = m_contentRectTransform.rect.height - m_rectTransform.rect.height;
				num3 = m_scrollRect.normalizedPosition.y * num2;
				num6 = m_rectTransform.rect.height * 0.5f;
				num7 = m_selectedRectTransform.rect.height * 0.5f;
			}
			if (m_mode == Mode.CentreSelected)
			{
				num4 = num3 + num6 + num7;
				num5 = num3 + num6 + num7;
			}
			else
			{
				num4 = num3 - num7 + 2f * num6;
				num5 = num3 + num7;
			}
			if (num > num4)
			{
				UpdateLerp(num4, num, num3, num2, instant);
			}
			else if (num < num5)
			{
				UpdateLerp(num5, num, num3, num2, instant);
			}
		}
	}

	private void UpdateLerp(float comparePos, float selectedItemPos, float currentPos, float contentDifference, bool instant)
	{
		float num = selectedItemPos - comparePos;
		float num2 = currentPos + num;
		float num3 = num2 / contentDifference;
		if (m_mode == Mode.CentreSelected)
		{
			num3 = Mathf.Clamp01(num3);
		}
		if (!m_vertical)
		{
			if (instant)
			{
				m_scrollRect.horizontalNormalizedPosition = num3;
			}
			else
			{
				m_scrollRect.horizontalNormalizedPosition += (num3 - m_scrollRect.horizontalNormalizedPosition) * m_lerpSpeed * Time.deltaTime;
			}
		}
		else if (instant)
		{
			m_scrollRect.verticalNormalizedPosition = num3;
		}
		else
		{
			m_scrollRect.verticalNormalizedPosition += (num3 - m_scrollRect.verticalNormalizedPosition) * m_lerpSpeed * Time.deltaTime;
		}
		m_prevNormalizedPosition = m_scrollRect.normalizedPosition;
	}
}
