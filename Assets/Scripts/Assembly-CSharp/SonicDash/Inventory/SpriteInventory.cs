using System.Collections.Generic;
using SonicDash.Constants;
using SonicDash.FTUE;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using UnityEngine;

namespace SonicDash.Inventory
{
	public class SpriteInventory : MonoSingleton<SpriteInventory>
	{
		[SerializeField]
		private int m_numInitialUnlockedSlots = 8;

		[SerializeField]
		private float[] m_ConsumeableSpriteRankProbabilities = new float[3] { 70f, 25f, 5f };

		[SerializeField]
		private float m_ConsumeableSpriteProbability = 60f;

		[SerializeField]
		private float m_DurableSpriteProbability = 40f;

		[SerializeField]
		private float[] m_DurableSpriteLevelProbabilities = new float[15];

		private List<SpriteInstance> m_sprites = new List<SpriteInstance>();

		private List<SpriteInstance> m_runningSprites = new List<SpriteInstance>();

		public int NumInitialUnlockedSlots
		{
			get
			{
				return m_numInitialUnlockedSlots;
			}
		}

		public int NumUnlockedSlots
		{
			get
			{
				return PlayerState.Instance.NumUnlockedSpriteInventorySlots;
			}
		}

		public bool Add(SpriteInstance spriteInstance, PlayerStateWriter writer)
		{
			if (spriteInstance != null)
			{
				spriteInstance.OnChangedFunc = OnSpriteInstanceChanged;
				m_sprites.Add(spriteInstance);
				writer.PlayerState.SetSpriteInventory(m_sprites, PlayerState.Instance.SpriteSlots);
				return true;
			}
			return false;
		}

		public SpriteInstance CreateSpriteInstance(SpriteDefinition spriteDefinition)
		{
			if (spriteDefinition.Type == SpriteDefines.SpriteType.Durable)
			{
				return CreateSpriteInstance(spriteData: new DurableSpriteData
				{
					m_level = DurableSprite.Level.Level1
				}, spriteDefinition: spriteDefinition);
			}
			if (spriteDefinition.Type == SpriteDefines.SpriteType.Consumable)
			{
				ConsumableSprite consumableSprite = MonoSingleton<SpriteDatabase>.Instance.GetConsumableSprite(spriteDefinition);
				SonicDash.SpriteBehaviour.SpriteBehaviour component = consumableSprite.GetComponent<SonicDash.SpriteBehaviour.SpriteBehaviour>();
				if ((bool)consumableSprite)
				{
					return new ConsumableSpriteInstance(consumableSprite, component);
				}
			}
			return null;
		}

		public SpriteInstance CreateSpriteInstance(SpriteDefinition spriteDefinition, DurableSpriteData spriteData)
		{
			if (spriteDefinition.Type == SpriteDefines.SpriteType.Durable)
			{
				DurableSprite durableSprite = MonoSingleton<SpriteDatabase>.Instance.GetDurableSprite(spriteDefinition);
				SonicDash.SpriteBehaviour.SpriteBehaviour component = durableSprite.GetComponent<SonicDash.SpriteBehaviour.SpriteBehaviour>();
				if ((bool)durableSprite)
				{
					return new DurableSpriteInstance(durableSprite, component, spriteData);
				}
			}
			return null;
		}

		private SpriteDefinition SelectRandomSpriteFromList(ref SpriteDefinition[] sprites)
		{
			if (sprites == null || sprites.Length < 1)
			{
				return SpriteDefinition.CreateEmpty();
			}
			float[] array = new float[sprites.Length];
			float num = 0f;
			for (int i = 0; i < sprites.Length; i++)
			{
				num += MonoSingleton<SpriteDatabase>.Instance.GetSprite(sprites[i]).DropRate;
				array[i] = MonoSingleton<SpriteDatabase>.Instance.GetSprite(sprites[i]).DropRate;
			}
			float num2 = Random.Range(0f, num);
			int num3 = 0;
			num3 = 0;
			while (num2 > 0f)
			{
				num2 -= array[num3];
				num3++;
			}
			num3--;
			if (num3 < 0)
			{
				num3 = 0;
			}
			return sprites[num3];
		}

		public ConsumableSpriteInstance CreateRandomConsumableSpriteInstance()
		{
			int num = 0;
			float[] array = new float[m_ConsumeableSpriteRankProbabilities.Length];
			float num2 = 0f;
			for (int i = 0; i < m_ConsumeableSpriteRankProbabilities.Length; i++)
			{
				num2 += m_ConsumeableSpriteRankProbabilities[i];
				array[i] = m_ConsumeableSpriteRankProbabilities[i];
			}
			float num3 = Random.Range(0f, num2);
			num = 0;
			while (num3 > 0f)
			{
				num3 -= array[num];
				num++;
			}
			num--;
			if (num < 0)
			{
				num = 0;
			}
			return CreateRandomConsumableSpriteInstance(num);
		}

		public ConsumableSpriteInstance CreateRandomConsumableSpriteInstance(int rankFilter)
		{
			SpriteDefinition[] sprites = MonoSingleton<SpriteDatabase>.Instance.GetEnabledConsumeableSpritesInDatabase(rankFilter);
			SpriteDefinition spriteDefinition = SelectRandomSpriteFromList(ref sprites);
			return (ConsumableSpriteInstance)CreateSpriteInstance(spriteDefinition);
		}

		public DurableSpriteInstance CreateRandomDurableSpriteInstance(DurableSprite.Level initLevel)
		{
			SpriteDefinition[] sprites = MonoSingleton<SpriteDatabase>.Instance.GetEnabledDurableSpritesInDatabase();
			SpriteDefinition spriteDefinition = SelectRandomSpriteFromList(ref sprites);
			return (DurableSpriteInstance)CreateSpriteInstance(spriteDefinition, new DurableSpriteData
			{
				m_level = initLevel
			});
		}

		public DurableSpriteInstance CreateRandomDurableSpriteInstance()
		{
			int num = 0;
			float[] array = new float[m_DurableSpriteLevelProbabilities.Length];
			float num2 = 0f;
			for (int i = 0; i < m_DurableSpriteLevelProbabilities.Length; i++)
			{
				num2 += m_DurableSpriteLevelProbabilities[i];
				array[i] = m_DurableSpriteLevelProbabilities[i];
			}
			float num3 = Random.Range(0f, num2);
			num = 0;
			while (num3 > 0f)
			{
				num3 -= array[num];
				num++;
			}
			num--;
			if (num < 0)
			{
				num = 0;
			}
			return CreateRandomDurableSpriteInstance((DurableSprite.Level)num);
		}

		public SpriteInstance CreateRandomSpriteInstance()
		{
			float num = Random.Range(0f, m_ConsumeableSpriteProbability + m_DurableSpriteProbability);
			SpriteInstance spriteInstance = null;
			if (num <= m_ConsumeableSpriteProbability)
			{
				return CreateRandomConsumableSpriteInstance();
			}
			return CreateRandomDurableSpriteInstance();
		}

		public void Remove(SpriteInstance instance, PlayerStateWriter writer)
		{
			for (int i = 0; i < 3; i++)
			{
				int index = PlayerState.Instance.SpriteSlots[i];
				SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(index);
				if (sprite != null && sprite.Equals(instance))
				{
					Remove(index, writer);
				}
			}
		}

		public void Remove(int index, PlayerStateWriter writer)
		{
			int[] spriteSlots = PlayerState.Instance.SpriteSlots;
			for (int i = 0; i < spriteSlots.Length; i++)
			{
				if (spriteSlots[i] > index)
				{
					spriteSlots[i]--;
				}
				else if (spriteSlots[i] == index)
				{
					spriteSlots[i] = -1;
				}
			}
			m_sprites[index].OnChangedFunc = null;
			m_sprites.RemoveAt(index);
			writer.PlayerState.SetSpriteInventory(m_sprites, spriteSlots);
		}

		public int FindFirstIndexOf(SpriteDefinition definition)
		{
			for (int i = 0; i < m_sprites.Count; i++)
			{
				if (m_sprites[i].Parent.Definition == definition)
				{
					return i;
				}
			}
			return -1;
		}

		public int FindSprite(SpriteInstance instance)
		{
			for (int i = 0; i < m_sprites.Count; i++)
			{
				if (m_sprites[i] == instance)
				{
					return i;
				}
			}
			return -1;
		}

		public int GetNumSprites()
		{
			return m_sprites.Count;
		}

		public SpriteInstance GetSprite(int index)
		{
			if (index >= 0 && index < m_sprites.Count)
			{
				return m_sprites[index];
			}
			return null;
		}

		public DurableSpriteInstance GetSpriteAsDurable(int index)
		{
			if (index >= 0 && index < m_sprites.Count && m_sprites[index].Parent.Type == SpriteDefines.SpriteType.Durable)
			{
				return (DurableSpriteInstance)m_sprites[index];
			}
			return null;
		}

		public ConsumableSpriteInstance GetSpriteAsConsumable(int index)
		{
			if (index >= 0 && index < m_sprites.Count && m_sprites[index].Parent.Type == SpriteDefines.SpriteType.Consumable)
			{
				return (ConsumableSpriteInstance)m_sprites[index];
			}
			return null;
		}

		public bool Contains(SpriteDefinition spriteDefinition)
		{
			for (int i = 0; i < m_sprites.Count; i++)
			{
				if (m_sprites[i].Parent.Definition == spriteDefinition)
				{
					return true;
				}
			}
			return false;
		}

		public void ClearInventory(PlayerStateWriter writer)
		{
			m_sprites.Clear();
			int[] spriteSlots = PlayerState.Instance.SpriteSlots;
			for (int i = 0; i < spriteSlots.Length; i++)
			{
				spriteSlots[i] = -1;
			}
			writer.PlayerState.SetSpriteInventory(m_sprites, spriteSlots);
		}

		public void UnlockSlots(int numSlots, PlayerStateWriter writer)
		{
			writer.PlayerState.UnlockSpriteInventorySlots(numSlots);
		}

		public T GetEquippedBehaviour<T>(out SpriteInstance instance) where T : Component
		{
			T result = (T)null;
			instance = null;
			for (int i = 0; i < m_runningSprites.Count; i++)
			{
				SpriteInstance spriteInstance = m_runningSprites[i];
				if (spriteInstance.Behaviour.GetType() == typeof(T))
				{
					instance = spriteInstance;
					result = spriteInstance.Behaviour as T;
					break;
				}
			}
			return result;
		}

		public SpriteInstance GetSpriteInSlot(int slot)
		{
			if (slot >= 0 && slot < 3)
			{
				int spriteInventoryIndexInSlot = PlayerState.Instance.GetSpriteInventoryIndexInSlot(slot);
				if (spriteInventoryIndexInSlot >= 0)
				{
					return m_sprites[spriteInventoryIndexInSlot];
				}
			}
			return null;
		}

		public SpriteInstance GetRunningSpriteInSlot(int slot)
		{
			if (slot >= 0 && slot < 3)
			{
				int spriteInventoryIndexInSlot = PlayerState.Instance.GetSpriteInventoryIndexInSlot(slot);
				if (spriteInventoryIndexInSlot >= 0)
				{
					return m_runningSprites[spriteInventoryIndexInSlot];
				}
			}
			return null;
		}

		public void SetSpriteSlots(int[] spriteSlots, PlayerStateWriter writer)
		{
			writer.PlayerState.SetSpriteInventory(m_sprites, spriteSlots);
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
			HLEventDispatch.RegisterInterest("StartRunning", this, HLEventDispatch.Priority.Lowest);
		}

		private SpriteInstance CreateSpriteInstance(SpriteDefinition definition, int packedState)
		{
			if (definition.Type == SpriteDefines.SpriteType.Durable)
			{
				DurableSpriteData spriteData = default(DurableSpriteData);
				spriteData.UnpackData(packedState);
				return CreateSpriteInstance(definition, spriteData);
			}
			if (definition.Type == SpriteDefines.SpriteType.Consumable)
			{
				return CreateSpriteInstance(definition);
			}
			return null;
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			writer.PlayerState.SetNumUnlockedSpriteInventorySlots(m_numInitialUnlockedSlots);
			ClearInventory(writer);
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			m_sprites.Clear();
			foreach (PackedSpriteState item in state.SpriteInventoryState)
			{
				SpriteInstance spriteInstance = CreateSpriteInstance(item.Sprite, item.PackedData);
				if (spriteInstance != null)
				{
					spriteInstance.OnChangedFunc = OnSpriteInstanceChanged;
					m_sprites.Add(spriteInstance);
				}
			}
		}

		private void Event_StartRunning()
		{
			m_runningSprites.Clear();
			using (PlayerStateWriter writer = new PlayerStateWriter("Removing Consumable Sprites"))
			{
				if (MonoSingleton<FTUEManager>.Instance.IsPhaseActive(FTUEManager.Phase.FTUE_Run_With_Sprite))
				{
					MonoSingleton<FTUEManager>.Instance.CompletePhaseImmediately(FTUEManager.Phase.FTUE_Run_With_Sprite, writer);
				}
				for (int i = 0; i < 3; i++)
				{
					int index = PlayerState.Instance.SpriteSlots[i];
					SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(index);
					if (sprite != null)
					{
						m_runningSprites.Add(sprite);
						if (sprite.Parent.Type == SpriteDefines.SpriteType.Consumable)
						{
							MonoSingleton<SpriteInventory>.Instance.Remove(index, writer);
							MonoSingleton<FTUEManager>.Instance.ActivatePhase(writer, FTUEManager.Phase.FTUE_Sprite_Get_Second_Drop);
						}
					}
				}
			}
		}

		private void OnSpriteInstanceChanged(PlayerStateWriter writer)
		{
			writer.PlayerState.SetSpriteInventory(m_sprites, PlayerState.Instance.SpriteSlots);
		}
	}
}
