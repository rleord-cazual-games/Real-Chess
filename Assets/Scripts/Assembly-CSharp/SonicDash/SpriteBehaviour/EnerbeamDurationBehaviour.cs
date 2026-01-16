using SonicDash.Constants;
using SonicDash.Sprites;
using UnityEngine;

namespace SonicDash.SpriteBehaviour
{
	public class EnerbeamDurationBehaviour : SpriteBehaviour
	{
		[SerializeField]
		private SpriteBehaviourValuesInt m_behaviourValues;

		public int GetExtraDuration(SpriteInstance instance, bool nextLevel = false)
		{
			if (instance != null)
			{
				if (instance.Parent.Type == SpriteDefines.SpriteType.Durable)
				{
					if (nextLevel)
					{
						return m_behaviourValues.GetDurableLevelFactor(((DurableSpriteInstance)instance).GetNextLevel());
					}
					return m_behaviourValues.GetDurableLevelFactor(((DurableSpriteInstance)instance).GetLevel());
				}
				if (instance.Parent.Type == SpriteDefines.SpriteType.Consumable)
				{
					return m_behaviourValues.GetConsumableFactor();
				}
			}
			return 0;
		}
	}
}
