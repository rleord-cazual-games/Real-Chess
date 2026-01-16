using UnityEngine;

namespace SonicDash.UI.Content
{
	internal class SpriteSlotLock : MonoBehaviour
	{
		[SerializeField]
		private GameObject[] m_spriteSlotButtons = new GameObject[3];

		[SerializeField]
		private GameObject[] m_spriteSlotPurchaseButtons = new GameObject[3];

		protected void OnEnable()
		{
			ReassessSlotButtons();
		}

		public void ReassessSlotButtons()
		{
			for (int i = 0; i < m_spriteSlotButtons.Length; i++)
			{
				if (m_spriteSlotButtons[i] != null)
				{
					m_spriteSlotButtons[i].SetActive(SpriteSlotImageSelector.IsThisSlotUnlocked(i));
				}
			}
			for (int j = 0; j < m_spriteSlotPurchaseButtons.Length; j++)
			{
				if (m_spriteSlotPurchaseButtons[j] != null)
				{
					m_spriteSlotPurchaseButtons[j].SetActive(!SpriteSlotImageSelector.IsThisSlotUnlocked(j));
				}
			}
		}
	}
}
