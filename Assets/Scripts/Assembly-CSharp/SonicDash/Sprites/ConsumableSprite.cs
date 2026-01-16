using UnityEngine;

namespace SonicDash.Sprites
{
	public class ConsumableSprite : Sprite
	{
		[SerializeField]
		private UnityEngine.Sprite m_displayImage;

		[SerializeField]
		private UnityEngine.Sprite m_buttonImage;

		[SerializeField]
		private int m_SpriteRank;

		public UnityEngine.Sprite DisplayImage
		{
			get
			{
				return m_displayImage;
			}
		}

		public UnityEngine.Sprite ButtonImage
		{
			get
			{
				return m_buttonImage;
			}
		}

		public int Rank
		{
			get
			{
				return m_SpriteRank;
			}
		}
	}
}
