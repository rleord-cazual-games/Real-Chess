using SonicDash.Boss;
using UnityEngine;

public class SMBMineFiring : StateMachineBehaviour
{
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		MonoSingleton<BossLoader>.Instance.CurrentBoss.EggmanWeaponController.FirePrimedMine();
	}
}
