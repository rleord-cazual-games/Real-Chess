using UnityEngine;

namespace SonicDash.Player
{
	public class SMBCharacterHelper : StateMachineBehaviour
	{
		private enum Operation
		{
			None = 0,
			SwitchToBall = 1,
			SwitchToSkeleton = 2
		}

		[SerializeField]
		private Operation m_onEnterOperation;

		[SerializeField]
		private Operation m_onExitOperation;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			switch (m_onEnterOperation)
			{
			case Operation.SwitchToBall:
				MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.AnimationEvents.ForceSwitchToBall();
				break;
			case Operation.SwitchToSkeleton:
				MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.AnimationEvents.ForceSwitchToSkeleton();
				break;
			}
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			switch (m_onExitOperation)
			{
			case Operation.SwitchToBall:
				MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.AnimationEvents.ForceSwitchToBall();
				break;
			case Operation.SwitchToSkeleton:
				MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.AnimationEvents.ForceSwitchToSkeleton();
				break;
			}
		}
	}
}
