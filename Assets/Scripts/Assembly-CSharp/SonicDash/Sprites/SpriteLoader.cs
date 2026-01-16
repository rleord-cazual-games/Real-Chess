using System.Collections;
using SonicDash.Analytics;
using SonicDash.Constants;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.SpriteBehaviour;
using UnityEngine;

namespace SonicDash.Sprites
{
	public class SpriteLoader : MonoSingleton<SpriteLoader>
	{
		private struct LoadedSpriteData
		{
			public SpriteInstance m_spriteInstance;

			public GameObject m_gameObject;
		}

		private LoadedSpriteData[] m_currentSprites = new LoadedSpriteData[3];

		protected override void Awake()
		{
			base.Awake();
			for (int i = 0; i < 3; i++)
			{
				m_currentSprites[i].m_spriteInstance = null;
				m_currentSprites[i].m_gameObject = null;
			}
		}

		public IEnumerator PerformSpriteLoading()
		{
			for (int slot = 0; slot < 3; slot++)
			{
				int inventoryIndex = PlayerState.Instance.GetSpriteInventoryIndexInSlot(slot);
				if (inventoryIndex >= 0)
				{
					SpriteInstance instance = MonoSingleton<SpriteInventory>.Instance.GetSprite(inventoryIndex);
					if (instance != null)
					{
						yield return StartCoroutine(LoadSprite(slot, instance));
					}
				}
			}
			for (int i = 0; i < 3; i++)
			{
				SpriteInstance spriteInstance = m_currentSprites[i].m_spriteInstance;
				if (spriteInstance != null)
				{
					SpriteColourModifier[] componentsInChildren = m_currentSprites[i].m_gameObject.GetComponentsInChildren<SpriteColourModifier>(true);
					SpriteColourModifier[] array = componentsInChildren;
					foreach (SpriteColourModifier spriteColourModifier in array)
					{
						spriteColourModifier.SetColours(spriteInstance.Parent.PrimaryColour, spriteInstance.Parent.SecondaryColour);
					}
				}
			}
		}

		public IEnumerator PerformSpriteUnloading()
		{
			for (int slot = 0; slot < 3; slot++)
			{
				yield return StartCoroutine(UnloadSprite(slot));
			}
		}

		private IEnumerator LoadSprite(int slot, SpriteInstance spriteInstance)
		{
			if (spriteInstance != null && (bool)spriteInstance.Parent.EffectPrefab)
			{
				GameObject instance = Object.Instantiate(spriteInstance.Parent.EffectPrefab);
				yield return null;
				m_currentSprites[slot].m_spriteInstance = spriteInstance;
				instance.transform.parent = base.transform;
				m_currentSprites[slot].m_gameObject = instance;
				SpriteEffects effects = instance.GetComponent<SpriteEffects>();
				effects.DisableAllEffects();
				ParticleSystem activeEffect = null;
				if (spriteInstance.Parent.Type == SpriteDefines.SpriteType.Consumable)
				{
					effects.GetConsumableEffect().gameObject.SetActive(true);
					activeEffect = effects.GetConsumableActiveEffect();
				}
				else if (spriteInstance.Parent.Type == SpriteDefines.SpriteType.Durable)
				{
					DurableSpriteInstance durableSpriteInstance = (DurableSpriteInstance)spriteInstance;
					effects.GetDurableEffect(durableSpriteInstance.GetLevel()).gameObject.SetActive(true);
					activeEffect = effects.GetDurableActiveEffect(durableSpriteInstance.GetLevel());
				}
				spriteInstance.OnSpriteInstanceLoad(instance, activeEffect);
				SpriteFollow follow = instance.GetComponent<SpriteFollow>();
				int target;
				switch (slot)
				{
				case 0:
					target = 2;
					break;
				case 1:
					target = 1;
					break;
				default:
					target = 0;
					break;
				}
				follow.SetTarget((SpriteFollow.Target)target);
			}
		}

		private IEnumerator UnloadSprite(int slot)
		{
			GameObject spriteObject = m_currentSprites[slot].m_gameObject;
			SpriteInstance spriteInstance = m_currentSprites[slot].m_spriteInstance;
			if (spriteInstance != null)
			{
				spriteInstance.OnSpriteInstanceUnload();
			}
			if (spriteObject != null)
			{
				Object.Destroy(spriteObject);
			}
			m_currentSprites[slot].m_spriteInstance = null;
			m_currentSprites[slot].m_gameObject = null;
			yield return null;
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("OnDashEnded", this);
			HLEventDispatch.RegisterInterest("CutsceneFinished", this);
		}

		private void Event_StartRunning()
		{
			SpriteInstance instance;
			RingMultiplierBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<RingMultiplierBehaviour>(out instance);
			if (equippedBehaviour != null && instance != null)
			{
				instance.SetEffectActive(true);
			}
			FreeReviveBehaviour equippedBehaviour2 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<FreeReviveBehaviour>(out instance);
			if (equippedBehaviour2 != null && instance != null)
			{
				instance.SetEffectActive(true);
			}
			for (int i = 0; i < m_currentSprites.Length; i++)
			{
				if (m_currentSprites[i].m_spriteInstance == null)
				{
					continue;
				}
				Telemetry.A10_SpriteUsed(m_currentSprites[i].m_spriteInstance, Telemetry.A10_SpriteUsedType.Run);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.UsedSprite, 1L);
				if (m_currentSprites[i].m_spriteInstance.Parent.Type == SpriteDefines.SpriteType.Consumable)
				{
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.UsedConsumableSprite, 1L);
					continue;
				}
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.UsedDurableSprite, 1L);
				DurableSpriteInstance durableSpriteInstance = m_currentSprites[i].m_spriteInstance as DurableSpriteInstance;
				if (durableSpriteInstance != null && durableSpriteInstance.HasEvolved())
				{
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.UsedEvolvedSprite, 1L);
				}
			}
		}

		private void Event_CutsceneFinished()
		{
			SpriteInstance instance;
			HeadStartBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<HeadStartBehaviour>(out instance);
			if (equippedBehaviour != null)
			{
				MonoSingleton<Dashing>.Instance.RequestHeadStart();
			}
		}

		private void Event_OnDashEnded()
		{
			SpriteInstance instance;
			HeadStartBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<HeadStartBehaviour>(out instance);
			if (equippedBehaviour != null && instance != null)
			{
				instance.SetEffectActive(false);
			}
		}
	}
}
