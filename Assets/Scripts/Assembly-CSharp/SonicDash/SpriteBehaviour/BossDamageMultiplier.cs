using SonicDash.Sprites;
using UnityEngine;

namespace SonicDash.SpriteBehaviour
{
	public class BossDamageMultiplier : SpriteBehaviour
	{
		[SerializeField]
		private SpriteBehaviourValuesFloat m_behaviourValues;

		public int GetMultiplier(SpriteInstance instance, bool nextLevel = false)
		{
			if (instance != null)
			{
				return (int)m_behaviourValues.GetConsumableFactor();
			}
			return 0;
		}
	}
}
