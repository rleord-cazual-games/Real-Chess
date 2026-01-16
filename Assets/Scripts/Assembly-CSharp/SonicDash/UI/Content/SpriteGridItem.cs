using SonicDash.Analytics;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class SpriteGridItem : MonoBehaviour
	{
		public enum Type
		{
			None = 0,
			Empty = 1,
			Consumable = 2,
			Durable = 3,
			AddSlot = 4
		}

		private bool m_locked;

		private bool m_isInRoster;

		private Type m_itemType;

		public Type ItemType
		{
			get
			{
				return m_itemType;
			}
			set
			{
				m_itemType = value;
			}
		}

		public bool IsInRoster
		{
			get
			{
				return m_isInRoster;
			}
			set
			{
				m_isInRoster = value;
			}
		}

		public bool Locked
		{
			get
			{
				return m_locked;
			}
			set
			{
				m_locked = value;
			}
		}

		public GameObject AddRowButtonChild { get; set; }

		public int ItemLevel { get; set; }

		public void OnEquip()
		{
			if (DoInteract())
			{
				if (m_itemType == Type.Durable)
				{
					Telemetry.A1_LogDurableSpriteEquippedFTUEEvent();
				}
				SpriteSelectPage.Instance.OnEquipButton();
			}
		}

		public void OnInteract()
		{
			DoInteract();
		}

		private bool DoInteract()
		{
			int siblingIndex = base.transform.parent.GetSiblingIndex();
			return SpriteSelectPage.Instance.OnInteractionButton(siblingIndex);
		}

		public void OnAddSlot()
		{
			SpriteSelectPage.Instance.OnAddSlotButton();
		}
	}
}
