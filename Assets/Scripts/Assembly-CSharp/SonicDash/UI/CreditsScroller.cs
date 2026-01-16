using UnityEngine;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Navigation/Credits Scroller")]
	public class CreditsScroller : MonoBehaviour
	{
		private bool m_bActivated;

		public float m_scrollSpeed = 1f;

		private Vector3 m_originalPos;

		private float m_originalEndY;

		private float m_endY;

		public bool Activated
		{
			get
			{
				return m_bActivated;
			}
			set
			{
				m_bActivated = value;
			}
		}

		public void OnScreenActivated()
		{
			Activated = true;
			m_originalPos = base.transform.position;
			Transform transform = base.transform.Find("End");
			m_originalEndY = (m_endY = transform.position.y);
		}

		public void OnScreenDeactivated()
		{
			Activated = false;
			Reset();
		}

		private void Update()
		{
			if (Activated)
			{
				float num = m_scrollSpeed * Time.deltaTime;
				Vector3 position = base.transform.position;
				position.y += num;
				base.transform.position = position;
				m_endY += num;
				if (m_endY >= 8f)
				{
					Reset();
				}
			}
		}

		private void Reset()
		{
			base.transform.position = m_originalPos;
			m_endY = m_originalEndY;
		}
	}
}
