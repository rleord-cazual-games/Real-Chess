using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class ScrollRectRendererOptimiser : MonoBehaviour
{
	private ScrollRect m_scrollRect;

	private RectTransform m_clipRect;

	private RectTransform m_target;

	private int m_numChildren = -1;

	private bool m_dirty;

	private bool m_dirtySkipAFrame;

	protected void Start()
	{
		m_scrollRect = GetComponent<ScrollRect>();
		m_clipRect = m_scrollRect.GetComponent<RectTransform>();
		m_target = m_scrollRect.content.GetComponent<RectTransform>();
		m_scrollRect.onValueChanged.AddListener(ScrollRectChanged);
		m_dirty = true;
	}

	protected void ScrollRectChanged(Vector2 pos)
	{
		m_dirty = true;
	}

	protected void OnEnable()
	{
		m_dirty = true;
	}

	protected void LateUpdate()
	{
		DetectIfOptimisationRequired();
		if (m_dirty)
		{
			OptimiseElementVisibility();
			m_dirty = false;
		}
		if (m_dirtySkipAFrame)
		{
			m_dirty = true;
			m_dirtySkipAFrame = false;
		}
	}

	public void SetDirty()
	{
		m_dirty = true;
	}

	public void SetDirtySkipAFrame()
	{
		m_dirtySkipAFrame = true;
	}

	protected void DetectIfOptimisationRequired()
	{
		int childCount = m_target.childCount;
		if (childCount != m_numChildren)
		{
			m_dirty = true;
			m_numChildren = childCount;
		}
	}

	protected void OptimiseElementVisibility()
	{
		Vector3[] array = new Vector3[4];
		Vector3[] array2 = new Vector3[4];
		m_clipRect.GetWorldCorners(array);
		float y = array[0].y;
		float y2 = array[1].y;
		for (int i = 0; i < m_target.childCount; i++)
		{
			GameObject gameObject = m_target.GetChild(i).gameObject;
			ScrollRectRendererOptimiserHelper component = gameObject.GetComponent<ScrollRectRendererOptimiserHelper>();
			if (!(component != null))
			{
				continue;
			}
			RectTransform component2 = gameObject.GetComponent<RectTransform>();
			if (component2 != null)
			{
				component2.GetWorldCorners(array2);
				float y3 = array2[0].y;
				float y4 = array2[1].y;
				bool flag = !(y3 > y2) && !(y4 < y);
				if (flag != component.enabled)
				{
					component.SetEnabled(flag);
					component.enabled = flag;
				}
			}
		}
	}
}
