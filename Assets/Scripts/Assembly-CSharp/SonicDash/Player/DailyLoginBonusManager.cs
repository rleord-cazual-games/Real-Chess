using System;
using System.Collections;
using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.FTUE;
using SonicDash.Inventory;
using SonicDash.UI;
using UnityEngine;

namespace SonicDash.Player
{
	public class DailyLoginBonusManager : MonoSingleton<DailyLoginBonusManager>
	{
		public enum ClaimStatus
		{
			claimed = 0,
			unlocked_claim = 1,
			locked_claim = 2
		}

		private HLTime.HLDateTime m_bootTime;

		private bool m_bootTimeValid;

		private bool m_playerStateValid;

		private List<DailyLoginBonus> m_dailyLoginBonuses;

		private bool m_bonusClaimedToday;

		public bool TryShowDailyLoginBonusScreen()
		{
			if (m_bonusClaimedToday || !MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(FTUEManager.Phase.FTUE_Run_With_Second_Character))
			{
				return false;
			}
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.daily_login_bonus);
			return true;
		}

		public void WarnAboutUntrustedTime()
		{
			DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
			displayProperties.m_confirmationCallback = null;
			displayProperties.m_titleID = LanguageStringIdentifier.TRUSTED_TIME_TITLE;
			displayProperties.m_informationLabelID = LanguageStringIdentifier.TRUSTED_TIME_INFO;
			displayProperties.m_confirmationLabelID = LanguageStringIdentifier.None;
			displayProperties.m_negativeButtonLabelID = LanguageStringIdentifier.None;
			displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
			displayProperties.m_negativeButtonEnabled = false;
			displayProperties.m_closeButtonEnabled = false;
			DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties, true);
		}

		public void ClaimBonuses()
		{
			if (PlayerState.Instance.LastClaimedDay >= 0 && PlayerState.Instance.LastClaimedDay < m_dailyLoginBonuses.Count)
			{
				Reward[] rewards = m_dailyLoginBonuses[PlayerState.Instance.LastClaimedDay].Rewards;
				for (int i = 0; i < rewards.Length; i++)
				{
					MonoSingleton<InboxManager>.Instance.AddItem(LanguageStringIdentifier.INBOX_DAILY_PRIZE, LanguageStringIdentifier.INBOX_DAILY_LOGIN, rewards[i].ProductID, rewards[i].RewardInteger);
				}
			}
			m_bonusClaimedToday = true;
			int num = PlayerState.Instance.LastClaimedDay + 1;
			if (num >= m_dailyLoginBonuses.Count)
			{
				num = 0;
			}
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("DailyLoginBonusClaimBonus"))
			{
				HLTime.HLDateTime currentTime = HLTime.GetCurrentTime();
				playerStateWriter.PlayerState.SetLastClaimDetails(num, currentTime);
			}
		}

		public void Add(DailyLoginBonus dailyLoginBonus)
		{
			m_dailyLoginBonuses.Add(dailyLoginBonus);
			Sort();
		}

		public ClaimStatus GetClaimStatus(GameObject gameObject, int claimDay)
		{
			if (claimDay <= PlayerState.Instance.LastClaimedDay)
			{
				return ClaimStatus.claimed;
			}
			if (claimDay - PlayerState.Instance.LastClaimedDay == 1)
			{
				return ClaimStatus.unlocked_claim;
			}
			return ClaimStatus.locked_claim;
		}

		public string[] GetRewardProductIdsForDay(int claimDay)
		{
			int num = claimDay - 1;
			if (num < 0 || num >= m_dailyLoginBonuses.Count)
			{
				return null;
			}
			int num2 = m_dailyLoginBonuses[num].Rewards.Length;
			string[] array = new string[num2];
			for (int i = 0; i < num2; i++)
			{
				array[i] = m_dailyLoginBonuses[num].Rewards[i].ProductID;
			}
			return array;
		}

		public int[] GetDailyPrizeTotals()
		{
			int[] array = new int[m_dailyLoginBonuses.Count];
			for (int i = 0; i < m_dailyLoginBonuses.Count; i++)
			{
				if (m_dailyLoginBonuses[i].Rewards.Length > 0)
				{
					array[i] = m_dailyLoginBonuses[i].Rewards[0].RewardInteger;
				}
			}
			return array;
		}

		public void Debug_FakeLoginYesterday()
		{
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("DailyLoginBonusFakeLogin"))
			{
				HLTime.HLDateTime bootTime = m_bootTime;
				bootTime.CurrentTime.Subtract(TimeSpan.FromDays(1.0));
				playerStateWriter.PlayerState.SetLastClaimDetails(PlayerState.Instance.LastClaimedDay, bootTime);
			}
			m_bonusClaimedToday = false;
		}

		protected virtual void Start()
		{
			m_dailyLoginBonuses = new List<DailyLoginBonus>(16);
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
			m_bootTimeValid = false;
			m_playerStateValid = false;
			StartCoroutine(WaitOnHLTime());
		}

		public static IEnumerator WaitOnHLTime()
		{
			while (!HLTime.ServerContacted)
			{
				yield return null;
			}
			MonoSingleton<DailyLoginBonusManager>.Instance.HLTimeInitialised();
		}

		private void Sort()
		{
			m_dailyLoginBonuses.Sort((DailyLoginBonus bonus1, DailyLoginBonus bonus2) => bonus1.Order.CompareTo(bonus2.Order));
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			m_bootTime = HLTime.GetCurrentTime();
			HLTime.HLDateTime bootTime = m_bootTime;
			bootTime.CurrentTime.Subtract(TimeSpan.FromDays(1.0));
			writer.PlayerState.SetLastClaimDetails(0, bootTime);
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			m_playerStateValid = true;
			UpdateTrustedClaimDay();
		}

		private void HLTimeInitialised()
		{
			m_bootTime = HLTime.GetCurrentTime();
			m_bootTimeValid = true;
			UpdateTrustedClaimDay();
		}

		private void UpdateTrustedClaimDay()
		{
			m_bonusClaimedToday = true;
			if (m_bootTimeValid && m_playerStateValid && PlayerState.Instance != null)
			{
				PlayerState instance = PlayerState.Instance;
				HLTime.HLDateTime bootTime = m_bootTime;
				DateTime currentTime = instance.LastClaimDate.CurrentTime;
				if (!bootTime.IsTrustedTime && !instance.LastClaimDate.IsTrustedTime)
				{
					ServerDispatch.EnsureConnectionNotifyUser(null);
				}
				else if (bootTime.CurrentTime.Year != currentTime.Year || bootTime.CurrentTime.DayOfYear != currentTime.DayOfYear)
				{
					m_bonusClaimedToday = false;
				}
			}
		}
	}
}
