using System;
using System.Collections;
using Hardlight.Localisation;
using SonicDash.FTUE;
using SonicDash.Inventory;
using SonicDash.Sprites;
using SonicDash.UI;
using SonicDash.Vip;
using UnityEngine;

namespace SonicDash
{
	public class SpriteDropManager : MonoSingleton<SpriteDropManager>
	{
		[SerializeField]
		private float m_spriteDropRefreshTimeInSeconds = 420f;

		[SerializeField]
		private float m_vipSpriteDropRefreshTimeInSeconds = 240f;

		[SerializeField]
		private int[] m_priceThresholdsInMinutes;

		private SpriteInstance m_awardedSprite;

		private bool m_sentInboxMessage;

		private bool m_shouldRemoveInboxMessage;

		public SpriteInstance AwardedSprite
		{
			get
			{
				return m_awardedSprite;
			}
		}

		public float CurrentRefreshTime
		{
			get
			{
				if (MonoSingleton<VipManager>.Instance != null && MonoSingleton<VipManager>.Instance.IsVip)
				{
					return m_vipSpriteDropRefreshTimeInSeconds;
				}
				return m_spriteDropRefreshTimeInSeconds;
			}
		}

		public float VipRefreshTime
		{
			get
			{
				return m_vipSpriteDropRefreshTimeInSeconds;
			}
		}

		public TimeSpan VipTimeReduction
		{
			get
			{
				return TimeSpan.FromSeconds(m_spriteDropRefreshTimeInSeconds) - TimeSpan.FromSeconds(m_vipSpriteDropRefreshTimeInSeconds);
			}
		}

		public bool IsTimeTrusted()
		{
			return HLTime.GetCurrentTime().IsTrustedTime || PlayerState.Instance.LastSpriteDropRefresh.IsTrustedTime;
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
		}

		public TimeSpan GetTimeUntilNextSpriteDrop()
		{
			DateTime currentTime = PlayerState.Instance.LastSpriteDropRefresh.CurrentTime;
			if (currentTime.CompareTo(DateTime.MinValue) != 0)
			{
				return currentTime.AddSeconds(CurrentRefreshTime).Subtract(HLTime.GetCurrentTime().CurrentTime);
			}
			return new TimeSpan(0L);
		}

		public void DecreaseSpriteDropTime(TimeSpan decreaseBy)
		{
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("DecreaseSpriteDropTime"))
			{
				HLTime.HLDateTime lastSpriteDropRefresh = PlayerState.Instance.LastSpriteDropRefresh;
				lastSpriteDropRefresh.CurrentTime -= decreaseBy;
				playerStateWriter.PlayerState.SetLastSpriteDropRefresh(lastSpriteDropRefresh);
			}
		}

		private void RestartSpriteDropTimer(HLTime.HLDateTime lastUpdate, PlayerStateWriter currentWriter)
		{
			if (currentWriter != null)
			{
				currentWriter.PlayerState.SetLastSpriteDropRefresh(lastUpdate);
			}
			else
			{
				using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("RefreshSpriteDrop"))
				{
					playerStateWriter.PlayerState.SetLastSpriteDropRefresh(lastUpdate);
				}
			}
			HLEventDispatch.GenerateEvent("OnSpriteDropRefresh");
		}

		protected void Update()
		{
			if (PlayerState.Instance == null)
			{
				return;
			}
			if (PlayerState.Instance.LastSpriteDropRefresh.CurrentTime.CompareTo(DateTime.MinValue) == 0)
			{
				using (PlayerStateWriter writer = new PlayerStateWriter("SpriteDropManagerUpdate"))
				{
					SetupNewSpriteDrop(writer);
				}
			}
			if (m_shouldRemoveInboxMessage)
			{
				m_shouldRemoveInboxMessage = false;
				if (MonoSingleton<InboxManager>.Instance != null)
				{
					int num = MonoSingleton<InboxManager>.Instance.FindItemLinkedToMenuPage(MenuPageIdentifier.sprite_drop);
					if (num >= 0)
					{
						MonoSingleton<InboxManager>.Instance.ClaimPrize(MonoSingleton<InboxManager>.Instance.GetItem(num));
					}
				}
			}
			if (!m_sentInboxMessage && IsSpriteDropReady() && !MonoSingleton<FTUEManager>.Instance.IsFTUEActive())
			{
				m_sentInboxMessage = true;
				if (MonoSingleton<InboxManager>.Instance != null && MonoSingleton<InboxManager>.Instance.FindItemLinkedToMenuPage(MenuPageIdentifier.sprite_drop) < 0)
				{
					MonoSingleton<InboxManager>.Instance.AddItem(LanguageStringIdentifier.INBOX_SPRITE_DROP_TITLE, LanguageStringIdentifier.INBOX_SPRITE_DROP_DESC, MenuPageIdentifier.sprite_drop);
				}
			}
		}

		public bool IsSpriteDropReady()
		{
			DateTime currentTime = PlayerState.Instance.LastSpriteDropRefresh.CurrentTime;
			if (currentTime.CompareTo(DateTime.MinValue) != 0)
			{
				float num = (float)HLTime.GetCurrentTime().CurrentTime.Subtract(currentTime).TotalSeconds;
				return num > CurrentRefreshTime;
			}
			return false;
		}

		private void PickRandomSpriteReward()
		{
			m_awardedSprite = MonoSingleton<SpriteInventory>.Instance.CreateRandomSpriteInstance();
			m_sentInboxMessage = false;
			m_shouldRemoveInboxMessage = true;
		}

		public void SetupFTUESpriteDrop(bool durable)
		{
			SpriteDefinition spriteDefinition = ((!durable) ? MonoSingleton<SpriteDatabase>.Instance.GetCosumeableFTUESprite() : MonoSingleton<SpriteDatabase>.Instance.GetDurableFTUESprite());
			m_awardedSprite = MonoSingleton<SpriteInventory>.Instance.CreateSpriteInstance(spriteDefinition);
		}

		public void SetupNewSpriteDrop(PlayerStateWriter writer)
		{
			PickRandomSpriteReward();
			RestartSpriteDropTimer(HLTime.GetCurrentTime(), writer);
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			writer.PlayerState.SetLastSpriteDropRefresh(HLTime.GetCurrentTime());
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			StartCoroutine(PickRandomSpriteRewardCoroutine());
		}

		private IEnumerator PickRandomSpriteRewardCoroutine()
		{
			while (!MonoSingleton<SpriteDatabase>.Instance.IsLoaded)
			{
				yield return null;
			}
			PickRandomSpriteReward();
		}

		public int GetCurrentPurchaseIndex()
		{
			for (int num = m_priceThresholdsInMinutes.Length - 1; num >= 0; num--)
			{
				if (GetTimeUntilNextSpriteDrop().TotalMinutes >= (double)m_priceThresholdsInMinutes[num])
				{
					return num;
				}
			}
			return 0;
		}
	}
}
