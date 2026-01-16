using UnityEngine;
using UnityEngine.Events;

namespace SonicDash
{
	public class SpriteDropAvailabilityHelper : MonoBehaviour
	{
		[SerializeField]
		private UnityEvent m_onSpriteDropReady;

		[SerializeField]
		private UnityEvent m_onSpriteDropNotReady;

		[SerializeField]
		private bool m_spriteDropReadyPreviously;

		private void OnEnable()
		{
			m_spriteDropReadyPreviously = MonoSingleton<SpriteDropManager>.Instance.IsSpriteDropReady();
			if (m_spriteDropReadyPreviously)
			{
				m_onSpriteDropReady.Invoke();
			}
			else
			{
				m_onSpriteDropNotReady.Invoke();
			}
		}

		private void Update()
		{
			bool flag = MonoSingleton<SpriteDropManager>.Instance.IsSpriteDropReady();
			if (flag != m_spriteDropReadyPreviously)
			{
				if (flag)
				{
					m_onSpriteDropReady.Invoke();
				}
				else
				{
					m_onSpriteDropNotReady.Invoke();
				}
			}
			m_spriteDropReadyPreviously = flag;
		}
	}
}
