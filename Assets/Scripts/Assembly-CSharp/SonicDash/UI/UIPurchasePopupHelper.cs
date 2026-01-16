using UnityEngine;

namespace SonicDash.UI
{
	public class UIPurchasePopupHelper : MonoBehaviour
	{
		[SerializeField]
		private GameObject[] m_purchaseText;

		[SerializeField]
		private GameObject[] m_restoreText;

		private void OnShow(object parameter)
		{
			bool flag = (bool)parameter;
			if (m_purchaseText != null)
			{
				for (int i = 0; i < m_purchaseText.Length; i++)
				{
					if (m_purchaseText[i] != null)
					{
						m_purchaseText[i].SetActive(!flag);
					}
				}
			}
			if (m_restoreText == null)
			{
				return;
			}
			for (int j = 0; j < m_restoreText.Length; j++)
			{
				if (m_restoreText[j] != null)
				{
					m_restoreText[j].SetActive(flag);
				}
			}
		}
	}
}
