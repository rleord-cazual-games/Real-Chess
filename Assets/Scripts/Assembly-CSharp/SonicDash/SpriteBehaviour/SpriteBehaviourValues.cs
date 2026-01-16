using System;
using SonicDash.Sprites;
using UnityEngine;

namespace SonicDash.SpriteBehaviour
{
	[Serializable]
	public class SpriteBehaviourValues<T>
	{
		[SerializeField]
		private T[] m_durableLevelFactors;

		[SerializeField]
		private T m_consumableFactor = default(T);

		public T GetDurableLevelFactor(DurableSprite.Level level)
		{
			return m_durableLevelFactors[(int)level];
		}

		public T GetConsumableFactor()
		{
			return m_consumableFactor;
		}
	}
}
