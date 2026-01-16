using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class PullDownRefresh : MonoBehaviour, IDragHandler, IEndDragHandler, IEventSystemHandler
{
	[SerializeField]
	private float m_refreshTime = 0.2f;

	[SerializeField]
	private float m_dragDistance = 100f;

	[SerializeField]
	private UnityEvent m_onRefresh;

	[SerializeField]
	private float m_dragMargin = 0.2f;

	private ScrollRect m_scrollRect;

	private RectTransform m_target;

	private float m_timer;

	private bool m_dragging;

	public bool StartedScrolledForRefresh { get; private set; }

	public float ProgressScrolledForRefresh { get; private set; }

	public bool EnoughScrolledForRefresh { get; private set; }

	private void Start()
	{
		m_scrollRect = GetComponent<ScrollRect>();
		m_target = m_scrollRect.content.GetComponent<RectTransform>();
		m_timer = 0f;
		m_dragging = false;
	}

	private void Update()
	{
		ProgressScrolledForRefresh = m_target.anchoredPosition.y / (0f - m_dragDistance);
		if (ProgressScrolledForRefresh > m_dragMargin && ProgressScrolledForRefresh < 1f)
		{
			StartedScrolledForRefresh = true;
		}
		else
		{
			StartedScrolledForRefresh = false;
		}
		if (!m_dragging)
		{
			return;
		}
		if (m_target != null && ProgressScrolledForRefresh >= 1f)
		{
			m_timer += Time.deltaTime;
			if (m_timer > m_refreshTime)
			{
				EnoughScrolledForRefresh = true;
				StartedScrolledForRefresh = false;
			}
		}
		else if (m_target != null)
		{
			EnoughScrolledForRefresh = false;
			m_timer = 0f;
		}
	}

	public void OnDrag(PointerEventData data)
	{
		m_dragging = true;
		m_timer = 0f;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		m_dragging = false;
		if (EnoughScrolledForRefresh)
		{
			m_onRefresh.Invoke();
			StartedScrolledForRefresh = false;
			ProgressScrolledForRefresh = 0f;
			EnoughScrolledForRefresh = false;
			m_timer = 0f;
		}
	}
}
