using System;
using System.Collections.Generic;
using SonicDash.SpriteBehaviour;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Sprites
{
	public class DurableSpriteInstance : SpriteInstance
	{
		private DurableSprite.Level m_level;

		private DurableSprite m_parent;

		public new DurableSprite Parent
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
					return component.GetDurableSellPrice((int)m_level);
				}
				return MonoSingleton<SpriteDatabase>.Instance.GetDefaultDurableSpritePrice((int)m_level);
			}
		}

		public override UnityEngine.Sprite DisplayImage
		{
			get
			{
				return m_parent.DisplayImage((int)m_level);
			}
		}

		public override UnityEngine.Sprite DisplayImageEvolved
		{
			get
			{
				if (m_level < m_parent.TeenLevelStart)
				{
					return m_parent.DisplayImageTeen;
				}
				return m_parent.DisplayImageAdult;
			}
		}

		public override UnityEngine.Sprite ButtonImage
		{
			get
			{
				return m_parent.ButtonImage((int)m_level);
			}
		}

		public DurableSpriteInstance(DurableSprite parent, SonicDash.SpriteBehaviour.SpriteBehaviour parentBehaviour, DurableSpriteData initData)
			: base(parent, parentBehaviour)
		{
			m_parent = parent;
			m_level = initData.m_level;
		}

		public override void Reset(PlayerStateWriter writer)
		{
			m_level = DurableSprite.Level.Level1;
			if (base.OnChangedFunc != null)
			{
				base.OnChangedFunc(writer);
			}
		}

		public override int PackData()
		{
			return (int)m_level;
		}

		public override int GetAbstractLevel()
		{
			return (int)GetLevel();
		}

		public DurableSprite.Level GetLevel()
		{
			return m_level;
		}

		public DurableSprite.Level GetNextLevel()
		{
			if (m_level < DurableSprite.Level.Level15)
			{
				return m_level + 1;
			}
			return DurableSprite.Level.Level15;
		}

		public int NumLevelsThisPhase()
		{
			if (IsAdult())
			{
				return (int)(15 - m_parent.AdultLevelStart);
			}
			if (IsTeen())
			{
				return m_parent.AdultLevelStart - m_parent.TeenLevelStart;
			}
			return (int)m_parent.TeenLevelStart;
		}

		public int PositionInPhase()
		{
			if (IsAdult())
			{
				return GetLevel() - m_parent.AdultLevelStart;
			}
			if (IsTeen())
			{
				return GetLevel() - m_parent.TeenLevelStart;
			}
			return (int)GetLevel();
		}

		public bool IsAtMaxLevel()
		{
			if (m_level == DurableSprite.Level.Level15)
			{
				return true;
			}
			return false;
		}

		public bool IsInEvolveLevel()
		{
			if (m_level == m_parent.EvolveToTeenLevel || m_level == m_parent.EvolveToAdultLevel)
			{
				return true;
			}
			return false;
		}

		public bool EvolvedLastLevel()
		{
			if (m_level == m_parent.TeenLevelStart || m_level == m_parent.AdultLevelStart)
			{
				return true;
			}
			return false;
		}

		public bool HasEvolved()
		{
			return m_level >= m_parent.TeenLevelStart;
		}

		public bool IsChild(bool orOlder = false)
		{
			return m_level < m_parent.TeenLevelStart || orOlder;
		}

		public bool IsTeen(bool orOlder = false)
		{
			return m_level >= m_parent.TeenLevelStart && (orOlder || m_level < m_parent.AdultLevelStart);
		}

		public bool IsAdult(bool orOlder = false)
		{
			return m_level >= m_parent.AdultLevelStart;
		}

		public List<SpriteEvolveIngredient> GetEvolveRecipe()
		{
			if (IsChild())
			{
				return m_parent.TeenEvolveRecipe;
			}
			if (IsTeen())
			{
				return m_parent.AdultEvolveRecipe;
			}
			return null;
		}

		public bool CompleteUpgrade(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success)
			{
				DurableSprite.Level level = m_level;
				m_level = (DurableSprite.Level)Math.Min((int)(m_level + 1), EnumUtilities.GetCount<DurableSprite.Level>() - 1);
				if (base.OnChangedFunc != null)
				{
					base.OnChangedFunc(writer);
				}
				int awardedXPForCurrentLevel = GetAwardedXPForCurrentLevel();
				if (awardedXPForCurrentLevel > 0)
				{
					writer.PlayerState.AddXP(awardedXPForCurrentLevel);
				}
				if (EvolvedLastLevel())
				{
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.SpritesEvolved, 1L);
				}
				else if (level != m_level && IsAtMaxLevel())
				{
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.SpritesFullyEvolved, 1L);
				}
				HLEventDispatch.GenerateEvent("OnEvolveSprite");
			}
			return true;
		}

		public void Upgrade()
		{
			Upgrade(CompleteUpgrade);
		}

		public void EvolvePayInRings(Vendor.OnPurchaseComplete callback)
		{
			if (IsInEvolveLevel())
			{
				Upgrade(callback);
			}
		}

		public void Upgrade(Vendor.OnPurchaseComplete callback)
		{
			MonoSingleton<Vendor>.Instance.AttemptPurchase("SpriteUpgrade", (int)m_level, true, callback);
		}

		public int GetAwardedXPForCurrentLevel()
		{
			if (m_level == m_parent.TeenLevelStart)
			{
				return m_parent.FirstEvolveAwardedXP;
			}
			if (m_level == m_parent.AdultLevelStart)
			{
				return m_parent.SecondEvolveAwardedXP;
			}
			if (IsAtMaxLevel())
			{
				return m_parent.MaxLevelAwardedXP;
			}
			return 0;
		}
	}
}
