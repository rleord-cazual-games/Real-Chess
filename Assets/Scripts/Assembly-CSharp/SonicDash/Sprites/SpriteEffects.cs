using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Sprites
{
	public class SpriteEffects : MonoBehaviour
	{
		[SerializeField]
		private ParticleSystem[] m_durableEffects = new ParticleSystem[EnumUtilities.GetCount<DurableSprite.Level>() - 1];

		[SerializeField]
		private ParticleSystem[] m_durableActiveEffects = new ParticleSystem[EnumUtilities.GetCount<DurableSprite.Level>() - 1];

		[SerializeField]
		private ParticleSystem m_consumableEffect;

		[SerializeField]
		private ParticleSystem m_consumableActiveEffect;

		public void DisableAllEffects()
		{
			ParticleSystem[] durableEffects = m_durableEffects;
			foreach (ParticleSystem particleSystem in durableEffects)
			{
				particleSystem.gameObject.SetActive(false);
			}
			ParticleSystem[] durableActiveEffects = m_durableActiveEffects;
			foreach (ParticleSystem particleSystem2 in durableActiveEffects)
			{
				particleSystem2.gameObject.SetActive(false);
			}
			m_consumableEffect.gameObject.SetActive(false);
			m_consumableActiveEffect.gameObject.SetActive(false);
		}

		public ParticleSystem GetDurableEffect(DurableSprite.Level level)
		{
			return m_durableEffects[(int)level];
		}

		public ParticleSystem GetDurableActiveEffect(DurableSprite.Level level)
		{
			return m_durableActiveEffects[(int)level];
		}

		public ParticleSystem GetConsumableEffect()
		{
			return m_consumableEffect;
		}

		public ParticleSystem GetConsumableActiveEffect()
		{
			return m_consumableActiveEffect;
		}
	}
}
