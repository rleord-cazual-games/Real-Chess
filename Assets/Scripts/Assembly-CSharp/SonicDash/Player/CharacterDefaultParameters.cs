using SonicDash.Player.Components;
using UnityEngine;

namespace SonicDash.Player
{
	public class CharacterDefaultParameters : MonoSingleton<CharacterDefaultParameters>
	{
		[SerializeField]
		public CharacterParameters m_characterParameters;

		[SerializeField]
		public MainTrackMovementControllerParameters m_mainTrackMovementControllerParameters;

		[SerializeField]
		public AnimationControllerParameters m_animationControllerParameters;

		[SerializeField]
		public CharacterSwapControllerParameters m_characterSwapControllerParameters;

		[SerializeField]
		public EnerbeamControllerParameters m_enerbeamControllerParameters;

		[SerializeField]
		public InvincibilityParameters m_invincibilityParameters;

		[SerializeField]
		public GameObject m_characterCollidables;
	}
}
