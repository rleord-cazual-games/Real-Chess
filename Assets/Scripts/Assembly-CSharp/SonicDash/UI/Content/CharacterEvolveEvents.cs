using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class CharacterEvolveEvents : MonoBehaviour
	{
		[SerializeField]
		private UnityEvent m_OnEvolve1 = new UnityEvent();

		[SerializeField]
		private UnityEvent m_OnEvolve2 = new UnityEvent();

		[SerializeField]
		private UnityEvent m_OnDisable = new UnityEvent();

		protected void OnEnable()
		{
			int evolvePoint = 0;
			CharacterSelectPage.Instance.GetEvolvePoint(ref evolvePoint);
			if (evolvePoint == 1)
			{
				m_OnEvolve1.Invoke();
			}
			if (evolvePoint == 2)
			{
				m_OnEvolve2.Invoke();
			}
		}

		protected void OnDisable()
		{
			m_OnDisable.Invoke();
		}
	}
}
