using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class ScrollList : MonoBehaviour
	{
		public float m_movementScale = 0.05f;

		public GameObject m_inactive;

		public GameObject m_scroller;

		public GameObject[] m_buttons;

		private ExtendedButton m_button;

		private Text m_inactiveText;

		private Text[] m_activeText;

		private int m_currentValue;

		private int m_touchedValue;

		private Vector2 m_touchedPosition;

		private int m_minValue = 1;

		private int m_maxValue = 10;

		private bool m_valueSet;

		private bool IsClicked { get; set; }

		public bool ValueSet
		{
			get
			{
				return m_valueSet;
			}
		}

		public int CurrentValue
		{
			get
			{
				return m_currentValue;
			}
			set
			{
				m_currentValue = Mathf.Clamp(value, m_minValue, m_maxValue);
			}
		}

		protected void OnEnable()
		{
			m_valueSet = false;
			m_button = GetComponent<ExtendedButton>();
			if (m_inactive != null)
			{
				m_inactiveText = m_inactive.GetComponentInChildren<Text>();
				m_inactiveText.text = "--";
			}
			m_activeText = new Text[m_buttons.Length];
			for (int i = 0; i < m_buttons.Length; i++)
			{
				GameObject gameObject = m_buttons[i];
				if (gameObject != null)
				{
					Text component = gameObject.GetComponent<Text>();
					m_activeText.SetValue(component, i);
					component.text = "--";
				}
			}
			m_button.m_pointerDown.AddListener(OnPointerDown);
		}

		protected void OnDisable()
		{
			m_button.m_pointerDown.RemoveListener(OnPointerDown);
		}

		public void SetDataLimits(int min, int max)
		{
			m_minValue = min;
			m_maxValue = max;
			ClampValue();
		}

		public void ClampValue()
		{
			CurrentValue = Mathf.Clamp(m_currentValue, m_minValue, m_maxValue);
			UpdateText();
		}

		private void UpdateText()
		{
			if (ValueSet && m_inactiveText != null)
			{
				m_inactiveText.text = string.Format("{00}", m_currentValue);
			}
			int num = m_currentValue - m_activeText.Length / 2;
			for (int i = 0; i < m_activeText.Length; i++)
			{
				Text text = m_activeText[i];
				if (text != null)
				{
					if (num >= m_minValue && num <= m_maxValue)
					{
						text.text = string.Format("{00}", num);
					}
					else
					{
						text.text = string.Empty;
					}
					num++;
				}
			}
		}

		private void Update()
		{
			if (SimpleGestureMonitor.Instance.NumRawTouches == 0f)
			{
				IsClicked = false;
			}
			else if (IsClicked)
			{
				Vector2 vector = m_touchedPosition - SimpleGestureMonitor.Instance.TouchPosition;
				if (vector.y != 0f)
				{
					int num = (int)(vector.y * m_movementScale);
					CurrentValue = m_touchedValue - num;
					UpdateText();
				}
			}
			if (m_inactive != null && m_inactive.activeSelf != !IsClicked)
			{
				m_inactive.SetActive(!IsClicked);
			}
			if (m_scroller != null && m_scroller.activeSelf != IsClicked)
			{
				m_scroller.SetActive(IsClicked);
			}
		}

		private void OnPointerDown()
		{
			m_valueSet = true;
			IsClicked = true;
			m_touchedValue = CurrentValue;
			m_touchedPosition = SimpleGestureMonitor.Instance.TouchPosition;
			UpdateText();
		}
	}
}
