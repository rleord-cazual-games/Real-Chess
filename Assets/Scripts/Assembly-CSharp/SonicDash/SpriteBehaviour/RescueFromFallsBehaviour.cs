using SonicDash.Player;
using SonicDash.Player.Components;
using UnityEngine;

namespace SonicDash.SpriteBehaviour
{
	public class RescueFromFallsBehaviour : SpriteBehaviour
	{
		[SerializeField]
		private int m_numRescues;

		public void UseRescue()
		{
			m_numRescues--;
		}

		public bool CanRescue()
		{
			bool flag = MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.CauseOfDeathValue == MainTrackMovementController.CauseOfDeath.DeathFall;
			return m_numRescues > 0 && flag;
		}
	}
}
