using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class SpriteSlotController : MonoBehaviour
	{
		public enum Event
		{
			OnSelectedNoSprite = 0,
			OnSelectedConsumableSprite = 1,
			OnSelectedDurableSprite = 2,
			OnDeselectedNoSprite = 3,
			OnDeselectedConsumableSprite = 4,
			OnDeselectedDurableSprite = 5,
			OnEvolveStarted = 6,
			OnEvolveEnded = 7
		}

		[SerializeField]
		private UnityEvent m_onSelected;

		[SerializeField]
		private UnityEvent m_onDeselected;

		[SerializeField]
		private UnityEvent m_onSelectedNoSprite;

		[SerializeField]
		private UnityEvent m_onSelectedConsumableSprite;

		[SerializeField]
		private UnityEvent m_onSelectedDurableSprite;

		[SerializeField]
		private UnityEvent m_onDeselectedNoSprite;

		[SerializeField]
		private UnityEvent m_onDeselectedConsumableSprite;

		[SerializeField]
		private UnityEvent m_onDeselectedDurableSprite;

		[SerializeField]
		private UnityEvent m_onEvolveStarted;

		[SerializeField]
		private UnityEvent m_onEvolveEnded;

		public void TriggerEvent(Event triggerEvent)
		{
			switch (triggerEvent)
			{
			case Event.OnSelectedNoSprite:
				m_onSelected.Invoke();
				m_onSelectedNoSprite.Invoke();
				break;
			case Event.OnSelectedConsumableSprite:
				m_onSelected.Invoke();
				m_onSelectedConsumableSprite.Invoke();
				break;
			case Event.OnSelectedDurableSprite:
				m_onSelected.Invoke();
				m_onSelectedDurableSprite.Invoke();
				break;
			case Event.OnDeselectedNoSprite:
				m_onDeselected.Invoke();
				m_onDeselectedNoSprite.Invoke();
				break;
			case Event.OnDeselectedConsumableSprite:
				m_onDeselected.Invoke();
				m_onDeselectedConsumableSprite.Invoke();
				break;
			case Event.OnDeselectedDurableSprite:
				m_onDeselected.Invoke();
				m_onDeselectedDurableSprite.Invoke();
				break;
			case Event.OnEvolveStarted:
				m_onEvolveStarted.Invoke();
				break;
			case Event.OnEvolveEnded:
				m_onEvolveEnded.Invoke();
				break;
			}
		}
	}
}
