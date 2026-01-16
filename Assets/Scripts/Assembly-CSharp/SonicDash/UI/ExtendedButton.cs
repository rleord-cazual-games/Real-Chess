using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class ExtendedButton : Button
	{
		[SerializeField]
		public UnityEvent m_pointerDown = new UnityEvent();

		public override void OnPointerDown(PointerEventData eventData)
		{
			base.OnPointerDown(eventData);
			if (m_pointerDown != null)
			{
				m_pointerDown.Invoke();
			}
		}
	}
}
