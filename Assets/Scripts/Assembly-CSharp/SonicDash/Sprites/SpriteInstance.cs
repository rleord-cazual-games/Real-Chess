using SonicDash.Constants;
using SonicDash.SpriteBehaviour;
using UnityEngine;

namespace SonicDash.Sprites
{
	public abstract class SpriteInstance
	{
		private Sprite m_parent;

		private SonicDash.SpriteBehaviour.SpriteBehaviour m_parentBehaviour;

		private GameObject m_inGameInstance;

		private ParticleSystem m_inGameActiveEffect;

		private bool m_behaviourActive;

		public Sprite Parent
		{
			get
			{
				return m_parent;
			}
		}

		public SpriteDefines.SpriteType Type
		{
			get
			{
				return m_parent.Type;
			}
		}

		public SonicDash.SpriteBehaviour.SpriteBehaviour Behaviour
		{
			get
			{
				return m_parentBehaviour;
			}
		}

		public abstract int RingBreakdownValue { get; }

		public abstract UnityEngine.Sprite DisplayImage { get; }

		public abstract UnityEngine.Sprite DisplayImageEvolved { get; }

		public abstract UnityEngine.Sprite ButtonImage { get; }

		public SpriteInstanceChangedFunc OnChangedFunc { protected get; set; }

		public SpriteInstance(Sprite parent, SonicDash.SpriteBehaviour.SpriteBehaviour parentBehaviour)
		{
			m_parent = parent;
			m_parentBehaviour = parentBehaviour;
			OnChangedFunc = null;
		}

		public virtual void Reset(PlayerStateWriter writer)
		{
		}

		public virtual int PackData()
		{
			return 0;
		}

		public virtual int GetAbstractLevel()
		{
			return 0;
		}

		public void OnSpriteInstanceLoad(GameObject inGameInstance, ParticleSystem inGameActiveEffect)
		{
			m_inGameInstance = inGameInstance;
			m_inGameActiveEffect = inGameActiveEffect;
		}

		public void OnSpriteInstanceUnload()
		{
			m_inGameInstance = null;
			m_inGameActiveEffect = null;
		}

		public bool IsActive()
		{
			return m_behaviourActive;
		}

		public void SetEffectActive(bool active)
		{
			if (m_behaviourActive != active)
			{
				m_behaviourActive = active;
				if ((bool)m_inGameInstance && (bool)m_inGameActiveEffect)
				{
					m_inGameActiveEffect.gameObject.SetActive(active);
				}
			}
		}
	}
}
