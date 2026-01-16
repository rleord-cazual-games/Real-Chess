using System.Collections.Generic;
using SonicDash.Constants;

namespace SonicDash.Sprites
{
	public class SpriteDatabase : MonoSingleton<SpriteDatabase>
	{
		private Dictionary<SpriteDefinition, DurableSprite> m_durableSprites;

		private Dictionary<SpriteDefinition, ConsumableSprite> m_consumableSprites;

		public bool IsLoaded { get; private set; }

		protected override void Awake()
		{
			base.Awake();
			DurableSprite[] componentsInChildren = base.gameObject.GetComponentsInChildren<DurableSprite>(true);
			ConsumableSprite[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<ConsumableSprite>(true);
			m_durableSprites = new Dictionary<SpriteDefinition, DurableSprite>(componentsInChildren.Length);
			DurableSprite[] array = componentsInChildren;
			foreach (DurableSprite durableSprite in array)
			{
				SpriteDefinition spriteDefinition = SpriteDefinition.Create(SpriteDefines.SpriteType.Durable, durableSprite.name);
				durableSprite.Initialise(spriteDefinition);
				m_durableSprites.Add(spriteDefinition, durableSprite);
			}
			m_consumableSprites = new Dictionary<SpriteDefinition, ConsumableSprite>(componentsInChildren2.Length);
			ConsumableSprite[] array2 = componentsInChildren2;
			foreach (ConsumableSprite consumableSprite in array2)
			{
				SpriteDefinition spriteDefinition2 = SpriteDefinition.Create(SpriteDefines.SpriteType.Consumable, consumableSprite.name);
				consumableSprite.Initialise(spriteDefinition2);
				m_consumableSprites.Add(spriteDefinition2, consumableSprite);
			}
			IsLoaded = true;
		}

		private void IntegrityCheck(Sprite sprite, DurableSprite[] durableSprites, ConsumableSprite[] consumableSprites)
		{
			if (sprite.GetIsEnabledInGame())
			{
			}
			if (!sprite.GetIsEnabledInGame() || sprite.UniqueId < 0)
			{
				return;
			}
			for (int i = 0; i < durableSprites.Length; i++)
			{
				if (sprite != durableSprites[i])
				{
				}
			}
			for (int j = 0; j < consumableSprites.Length; j++)
			{
				if (sprite != consumableSprites[j])
				{
				}
			}
		}

		private void IntegrityCheckAll(DurableSprite[] durableSprites, ConsumableSprite[] consumableSprites)
		{
			for (int i = 0; i < durableSprites.Length; i++)
			{
				IntegrityCheck(durableSprites[i], durableSprites, consumableSprites);
			}
			for (int j = 0; j < consumableSprites.Length; j++)
			{
				IntegrityCheck(consumableSprites[j], durableSprites, consumableSprites);
			}
		}

		public DurableSprite GetDurableSprite(SpriteDefinition spriteDefinition)
		{
			if (spriteDefinition.Type == SpriteDefines.SpriteType.Durable)
			{
				return (DurableSprite)GetSprite(spriteDefinition);
			}
			return null;
		}

		public ConsumableSprite GetConsumableSprite(SpriteDefinition spriteDefinition)
		{
			if (spriteDefinition.Type == SpriteDefines.SpriteType.Consumable)
			{
				return (ConsumableSprite)GetSprite(spriteDefinition);
			}
			return null;
		}

		public Sprite GetSprite(SpriteDefinition spriteDefinition)
		{
			if (spriteDefinition.IsValid())
			{
				if (spriteDefinition.Type == SpriteDefines.SpriteType.Durable)
				{
					return m_durableSprites[spriteDefinition];
				}
				if (spriteDefinition.Type == SpriteDefines.SpriteType.Consumable)
				{
					return m_consumableSprites[spriteDefinition];
				}
			}
			return null;
		}

		public Sprite GetSpriteByUniqueId(int id)
		{
			foreach (KeyValuePair<SpriteDefinition, DurableSprite> durableSprite in m_durableSprites)
			{
				if (durableSprite.Value.UniqueId == id)
				{
					return durableSprite.Value;
				}
			}
			foreach (KeyValuePair<SpriteDefinition, ConsumableSprite> consumableSprite in m_consumableSprites)
			{
				if (consumableSprite.Value.UniqueId == id)
				{
					return consumableSprite.Value;
				}
			}
			return null;
		}

		public bool IsSpriteEnabledInGame(SpriteDefinition sprite)
		{
			return GetSprite(sprite).GetIsEnabledInGame();
		}

		public bool IsFTUESprite(SpriteDefinition sprite)
		{
			return GetSprite(sprite).GetIsFTUESprite();
		}

		public SpriteDefinition GetCosumeableFTUESprite()
		{
			Dictionary<SpriteDefinition, ConsumableSprite>.KeyCollection.Enumerator enumerator = m_consumableSprites.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SpriteDefinition current = enumerator.Current;
				if (current.IsValid() && IsFTUESprite(current))
				{
					return current;
				}
			}
			return SpriteDefinition.CreateEmpty();
		}

		public SpriteDefinition GetDurableFTUESprite()
		{
			Dictionary<SpriteDefinition, DurableSprite>.KeyCollection.Enumerator enumerator = m_durableSprites.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SpriteDefinition current = enumerator.Current;
				if (current.IsValid() && IsFTUESprite(current))
				{
					return current;
				}
			}
			return SpriteDefinition.CreateEmpty();
		}

		public SpriteDefinition[] GetAllEnabledSprites()
		{
			List<SpriteDefinition> list = new List<SpriteDefinition>();
			Dictionary<SpriteDefinition, DurableSprite>.KeyCollection.Enumerator enumerator = m_durableSprites.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SpriteDefinition current = enumerator.Current;
				if (current.IsValid() && IsSpriteEnabledInGame(current))
				{
					list.Add(current);
				}
			}
			Dictionary<SpriteDefinition, ConsumableSprite>.KeyCollection.Enumerator enumerator2 = m_consumableSprites.Keys.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				SpriteDefinition current2 = enumerator2.Current;
				if (current2.IsValid() && IsSpriteEnabledInGame(current2))
				{
					list.Add(current2);
				}
			}
			return list.ToArray();
		}

		public SpriteDefinition[] GetAllEnabledDurableSprites()
		{
			List<SpriteDefinition> list = new List<SpriteDefinition>();
			Dictionary<SpriteDefinition, DurableSprite>.KeyCollection.Enumerator enumerator = m_durableSprites.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SpriteDefinition current = enumerator.Current;
				if (current.IsValid() && IsSpriteEnabledInGame(current))
				{
					list.Add(current);
				}
			}
			return list.ToArray();
		}

		public SpriteDefinition[] GetEnabledDurableSpritesInDatabase()
		{
			List<SpriteDefinition> list = new List<SpriteDefinition>();
			Dictionary<SpriteDefinition, DurableSprite>.KeyCollection.Enumerator enumerator = m_durableSprites.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SpriteDefinition current = enumerator.Current;
				if (current.IsValid() && IsSpriteEnabledInGame(current))
				{
					list.Add(current);
				}
			}
			return list.ToArray();
		}

		public SpriteDefinition[] GetEnabledConsumeableSpritesInDatabase(int RankFilter = -1)
		{
			List<SpriteDefinition> list = new List<SpriteDefinition>();
			Dictionary<SpriteDefinition, ConsumableSprite>.KeyCollection.Enumerator enumerator = m_consumableSprites.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SpriteDefinition current = enumerator.Current;
				int rank = m_consumableSprites[current].Rank;
				if ((RankFilter < 0 || rank == RankFilter) && current.IsValid() && IsSpriteEnabledInGame(current))
				{
					list.Add(current);
				}
			}
			return list.ToArray();
		}

		public int GetDefaultConsumeableSpritePrice(int rank)
		{
			SpriteSellPrices component = base.gameObject.GetComponent<SpriteSellPrices>();
			if (component != null)
			{
				return component.GetConsumableSellPrice(rank);
			}
			return 0;
		}

		public int GetDefaultDurableSpritePrice(int level)
		{
			SpriteSellPrices component = base.gameObject.GetComponent<SpriteSellPrices>();
			if (component != null)
			{
				return component.GetDurableSellPrice(level);
			}
			return 0;
		}
	}
}
