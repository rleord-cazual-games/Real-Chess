using SonicDash.SpriteBehaviour;
using UnityEngine;

namespace SonicDash.Sprites
{
	public class ConsumableSpriteInstance : SpriteInstance
	{
		private ConsumableSprite m_parent;

		public new ConsumableSprite Parent
		{
			get
			{
				return m_parent;
			}
		}

		public override int RingBreakdownValue
		{
			get
			{
				SpriteSellPrices component = Parent.gameObject.GetComponent<SpriteSellPrices>();
				if (component != null)
				{
					return component.GetConsumableSellPrice(Parent.Rank);
				}
				return MonoSingleton<SpriteDatabase>.Instance.GetDefaultConsumeableSpritePrice(Parent.Rank);
			}
		}

		public override UnityEngine.Sprite DisplayImage
		{
			get
			{
				return m_parent.DisplayImage;
			}
		}

		public override UnityEngine.Sprite DisplayImageEvolved
		{
			get
			{
				return m_parent.DisplayImage;
			}
		}

		public override UnityEngine.Sprite ButtonImage
		{
			get
			{
				return m_parent.ButtonImage;
			}
		}

		public ConsumableSpriteInstance(ConsumableSprite parent, SonicDash.SpriteBehaviour.SpriteBehaviour parentBehaviour)
			: base(parent, parentBehaviour)
		{
			m_parent = parent;
		}

		public override int GetAbstractLevel()
		{
			if (Parent != null)
			{
				return Parent.Rank;
			}
			return 0;
		}
	}
}
