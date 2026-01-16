using SonicDash.Sprites;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class SpriteImageSelector : MonoBehaviour
	{
		public enum SpriteImage
		{
			DisplayImage = 0,
			DisplayImageEvolved = 1,
			ButtonImage = 2
		}

		[SerializeField]
		private SpriteImage m_spriteImage;

		[SerializeField]
		private GameObject m_noneContent;

		[SerializeField]
		private GameObject m_spriteContent;

		[SerializeField]
		private GameObject m_lockedContent;

		private SpriteInstance m_spriteInstance;

		public SpriteImageSelector()
		{
			Reset();
		}

		public SpriteInstance GetSprite()
		{
			return m_spriteInstance;
		}

		public void SetSprite(SpriteInstance spriteInstance, bool slotUnlocked = true)
		{
			m_spriteInstance = spriteInstance;
			RefreshContent(slotUnlocked);
		}

		public void Reset(bool slotUnlocked = true)
		{
			m_spriteInstance = null;
			RefreshContent(slotUnlocked);
		}

		public virtual void RefreshContent(bool slotUnlocked = true)
		{
			bool flag = !object.ReferenceEquals(m_noneContent, null) && !m_noneContent.Equals(null);
			bool flag2 = !object.ReferenceEquals(m_spriteContent, null) && !m_spriteContent.Equals(null);
			if (!object.ReferenceEquals(m_lockedContent, null) && !m_lockedContent.Equals(null))
			{
				m_lockedContent.SetActive(!slotUnlocked);
			}
			if (slotUnlocked)
			{
				if (m_spriteInstance == null)
				{
					if (flag)
					{
						m_noneContent.SetActive(true);
					}
					if (flag2)
					{
						m_spriteContent.SetActive(false);
					}
					return;
				}
				if (flag)
				{
					m_noneContent.SetActive(false);
				}
				if (flag2 && (bool)m_spriteContent)
				{
					m_spriteContent.SetActive(true);
					Image component = m_spriteContent.GetComponent<Image>();
					if (m_spriteImage == SpriteImage.DisplayImage)
					{
						component.sprite = m_spriteInstance.DisplayImage;
					}
					else if (m_spriteImage == SpriteImage.DisplayImageEvolved)
					{
						component.sprite = m_spriteInstance.DisplayImageEvolved;
					}
					else if (m_spriteImage == SpriteImage.ButtonImage)
					{
						component.sprite = m_spriteInstance.ButtonImage;
					}
				}
			}
			else
			{
				if (flag)
				{
					m_noneContent.SetActive(false);
				}
				if (flag2)
				{
					m_spriteContent.SetActive(false);
				}
			}
		}
	}
}
