using SonicDash.Boss;
using UnityEngine;

public class SMBPlayBossAudio : StateMachineBehaviour
{
	[SerializeField]
	private AudioClip m_playOnEnterAudioClip;

	[SerializeField]
	private AudioClip m_playOnExitAudioClip;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (m_playOnEnterAudioClip != null)
		{
			MonoSingleton<BossLoader>.Instance.CurrentBoss.EffectsController.PlayAudioFromAnimationStateMachine(m_playOnEnterAudioClip);
		}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (m_playOnExitAudioClip != null)
		{
			MonoSingleton<BossLoader>.Instance.CurrentBoss.EffectsController.PlayAudioFromAnimationStateMachine(m_playOnExitAudioClip);
		}
	}
}
