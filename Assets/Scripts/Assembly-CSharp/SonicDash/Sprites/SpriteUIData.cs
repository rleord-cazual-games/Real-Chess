using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Sprites
{
	public class SpriteUIData : MonoBehaviour
	{
		[SerializeField]
		private string[] m_durableEffectStrings = new string[EnumUtilities.GetCount<DurableSprite.Level>() - 1];

		[SerializeField]
		private string m_consumableEffectString;

		public string GetDurableEffectString(DurableSprite.Level level)
		{
			if ((int)level < m_durableEffectStrings.Length)
			{
				return m_durableEffectStrings[(int)level];
			}
			return string.Empty;
		}

		public string GetConsumableEffectString()
		{
			return m_consumableEffectString;
		}
	}
}
