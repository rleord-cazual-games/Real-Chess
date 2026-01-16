using UnityEngine;

namespace SonicDash.SpriteBehaviour
{
	public class FreeReviveBehaviour : SpriteBehaviour
	{
		[SerializeField]
		private int m_numRevives;

		private int m_revivesRemaining;

		public int RevivesRemaining
		{
			get
			{
				return m_revivesRemaining;
			}
		}

		public int InitialNumRevives
		{
			get
			{
				return m_numRevives;
			}
		}

		public void Awake()
		{
			HLEventDispatch.RegisterInterest("StartRunning", this);
		}

		public bool HasFreeRevive()
		{
			return m_revivesRemaining > 0;
		}

		public void UseFreeRevive()
		{
			m_revivesRemaining--;
		}

		private void Event_StartRunning()
		{
			m_revivesRemaining = m_numRevives;
		}
	}
}
