using System.Collections;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class TeamXpPage : MenuPage
	{
		[SerializeField]
		private float m_closePageDelay = 1f;

		private int m_iReadyToClose;

		public void SkipDelay()
		{
			StopAllCoroutines();
			MenuSystem.Instance.MoveToPage(MenuPageIdentifier.mission_prize, true);
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			m_iReadyToClose = 0;
		}

		public void ExperienceLevelReached(int iSlot)
		{
			m_iReadyToClose |= 1 << iSlot;
			if (m_iReadyToClose == 7)
			{
				m_iReadyToClose |= 32768;
				StartCoroutine(DelayThenClose());
			}
		}

		protected override void Awake()
		{
			base.Awake();
			m_iReadyToClose = 0;
		}

		private IEnumerator DelayThenClose()
		{
			yield return new WaitForSeconds(m_closePageDelay);
			MenuSystem.Instance.MoveToPage(MenuPageIdentifier.mission_prize, true);
		}
	}
}
