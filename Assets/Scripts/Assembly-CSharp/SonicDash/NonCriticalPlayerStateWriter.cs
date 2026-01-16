using System;

namespace SonicDash
{
	public class NonCriticalPlayerStateWriter : IDisposable
	{
		private int m_intialFreeRedStarRingCount;

		private int m_initialPurchasedRedStarRingCount;

		private int m_initialGoldRingCount;

		public PlayerState.EditablePlayerState PlayerState { get; private set; }

		public NonCriticalPlayerStateWriter()
		{
			PlayerStateWriter.TransationActive = true;
			PlayerState = new PlayerState.EditablePlayerState(SonicDash.PlayerState.Instance);
			m_intialFreeRedStarRingCount = PlayerState.RedStarRingsFree;
			m_initialPurchasedRedStarRingCount = PlayerState.RedStarRingsPurchased;
			m_initialGoldRingCount = PlayerState.GoldRings;
		}

		public void Dispose()
		{
			PlayerStateWriter.TransationActive = false;
		}
	}
}
