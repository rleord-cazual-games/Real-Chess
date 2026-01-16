using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class SpriteGridItemEvents : MonoBehaviour
	{
		public enum Event
		{
			None = 0,
			OnRemoved = 1,
			OnEnabled = 2,
			OnDisabledSlotsFull = 3,
			OnDisabledDuplicateBehaviour = 4,
			OnDeselect = 5,
			OnSelect = 6,
			OnEmpty = 7,
			OnEquipped = 8,
			OnIsDurable = 9,
			OnIsConsumable = 10,
			OnAddSlot = 11,
			OnNewlyCreatedSlot = 12,
			OnRecipeFilterOn = 13,
			OnRecipeFilterOff = 14
		}

		[SerializeField]
		private UnityEvent m_OnRemoved;

		[SerializeField]
		private UnityEvent m_OnEnabled;

		[SerializeField]
		private UnityEvent m_OnDisabledSlotsFull;

		[SerializeField]
		private UnityEvent m_OnDisabledDuplicateBehaviour;

		[SerializeField]
		private UnityEvent m_OnDeselect;

		[SerializeField]
		private UnityEvent m_OnSelect;

		[SerializeField]
		private UnityEvent m_OnEmpty;

		[SerializeField]
		private UnityEvent m_OnEquipped;

		[SerializeField]
		private UnityEvent m_OnIsDurable;

		[SerializeField]
		private UnityEvent m_OnIsConsumable;

		[SerializeField]
		private UnityEvent m_OnAddSlot;

		[SerializeField]
		private UnityEvent m_OnNewlyCreatedSlot;

		[SerializeField]
		private UnityEvent m_OnRecipeFilterOn;

		[SerializeField]
		private UnityEvent m_OnRecipeFilterOff;

		public void TriggerEvent(Event triggerEvent)
		{
			switch (triggerEvent)
			{
			case Event.OnEnabled:
				m_OnEnabled.Invoke();
				break;
			case Event.OnDisabledSlotsFull:
				m_OnDisabledSlotsFull.Invoke();
				break;
			case Event.OnDisabledDuplicateBehaviour:
				m_OnDisabledDuplicateBehaviour.Invoke();
				break;
			case Event.OnRemoved:
				m_OnRemoved.Invoke();
				break;
			case Event.OnSelect:
				m_OnSelect.Invoke();
				break;
			case Event.OnDeselect:
				m_OnDeselect.Invoke();
				break;
			case Event.OnEmpty:
				m_OnEmpty.Invoke();
				break;
			case Event.OnEquipped:
				m_OnEquipped.Invoke();
				break;
			case Event.OnIsDurable:
				m_OnIsDurable.Invoke();
				break;
			case Event.OnIsConsumable:
				m_OnIsConsumable.Invoke();
				break;
			case Event.OnAddSlot:
				m_OnAddSlot.Invoke();
				break;
			case Event.OnNewlyCreatedSlot:
				m_OnNewlyCreatedSlot.Invoke();
				break;
			case Event.OnRecipeFilterOn:
				m_OnRecipeFilterOn.Invoke();
				break;
			case Event.OnRecipeFilterOff:
				m_OnRecipeFilterOff.Invoke();
				break;
			}
		}
	}
}
