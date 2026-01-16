using System;
using UnityEngine;

namespace SonicDash.Boss
{
	public class BossEggmanEffectsController : MonoBehaviour
	{
		[Serializable]
		private class EffectsReferences
		{
			[SerializeField]
			public AudioSource m_soundEffect;

			[SerializeField]
			public ParticleSystem m_particleEffect;
		}

		[SerializeField]
		private EffectsReferences m_mineFiringEffects;

		[SerializeField]
		private EffectsReferences m_bossTakesHitEffects;

		[SerializeField]
		private EffectsReferences m_playerTakesHitEffects;

		[SerializeField]
		private EffectsReferences m_onIntroStartEffects;

		[SerializeField]
		private EffectsReferences m_introEffects;

		[SerializeField]
		private EffectsReferences m_outroEffects;

		[SerializeField]
		private AudioSource m_animationDriveSFXSource;

		public void TriggerFiringEffects()
		{
			TriggerEffects(m_mineFiringEffects);
		}

		public void TriggerTakeHit()
		{
			TriggerEffects(m_bossTakesHitEffects);
		}

		public void TriggerPlayerTakesHit()
		{
			TriggerEffects(m_playerTakesHitEffects);
		}

		public void TriggerIntroStartEffects()
		{
			TriggerEffects(m_onIntroStartEffects);
		}

		public void TriggerIntroEffects()
		{
			TriggerEffects(m_introEffects);
		}

		public void TriggerOutroEffects()
		{
			TriggerEffects(m_outroEffects);
		}

		private void TriggerEffects(EffectsReferences effects)
		{
			if (effects != null)
			{
				if (effects.m_soundEffect != null)
				{
					effects.m_soundEffect.Play();
				}
				if (effects.m_particleEffect != null)
				{
					effects.m_particleEffect.Play();
				}
			}
		}

		public void PlayAudioFromAnimationStateMachine(AudioClip audioClip)
		{
			if (audioClip != null && m_animationDriveSFXSource != null)
			{
				m_animationDriveSFXSource.PlayOneShot(audioClip);
			}
		}
	}
}
