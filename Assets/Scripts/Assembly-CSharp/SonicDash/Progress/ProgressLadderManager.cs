using System;
using System.Collections.Generic;
using HLPlugin;
using Hardlight;
using Hardlight.Localisation;
using SonicDash.Analytics;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Player;
using SonicDash.Player.Components;
using SonicDash.UI;
using SonicDash.UI.Content;
using UnityEngine;

namespace SonicDash.Progress
{
	[ExecuteInEditMode]
	public class ProgressLadderManager : MonoSingleton<ProgressLadderManager>
	{
		public enum RewardType
		{
			None = 0,
			MultiplierUpgrade = 1,
			PrizeBox = 2,
			Feature = 3,
			CharacterAvailability = 4
		}

		private int m_xpTotal;

		[SerializeField]
		private int m_characterFirstEvolveXP = 1000;

		[SerializeField]
		private int m_characterSecondEvolveXP = 2000;

		[SerializeField]
		private int m_characterFinalEvolveXP = 4000;

		[SerializeField]
		private List<ProgressLadderItem> m_progressLadderItemList;

		private LevelUpInterstitialDialog.InterstitialListInfo interstitialList = new LevelUpInterstitialDialog.InterstitialListInfo();

		[SerializeField]
		private ProgressLadderMasterColours m_masterColours;

		public List<ProgressLadderItem> ProgressLadderItemList
		{
			get
			{
				return m_progressLadderItemList;
			}
		}

		public int CharacterFirstEvolveXP
		{
			get
			{
				return m_characterFirstEvolveXP;
			}
		}

		public int CharacterSecondEvolveXP
		{
			get
			{
				return m_characterSecondEvolveXP;
			}
		}

		public int CharacterFinalEvolveXP
		{
			get
			{
				return m_characterFinalEvolveXP;
			}
		}

		public ProgressLadderMasterColours GetMasterColours()
		{
			return m_masterColours;
		}

		protected override void Awake()
		{
			base.Awake();
			UpdateXpLevelThresholds();
			UpdateMultiplierLevelValues();
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this, HLEventDispatch.Priority.High);
			HLEventDispatch.RegisterInterest("PlayerStateMigrated", this);
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			ResetProgressLadderList();
			UpdateProgressionData(state.GetXPLevel);
		}

		private void Event_PlayerStateMigrated(PlayerStateWriter writer, PlayerState migrationState, int newVersion)
		{
			if (newVersion == 4 && migrationState.ProfileAPIVersion == 3)
			{
				writer.PlayerState.SetProgressLadderFirstXPAmount(PlayerState.Instance.XP);
				writer.PlayerState.SetProgressLadderAnimatedXPAmount(PlayerState.Instance.XP);
			}
		}

		private void UpdateXpLevelThresholds()
		{
			int num = 0;
			int num2 = 0;
			if (m_progressLadderItemList != null)
			{
				for (int i = 0; i < m_progressLadderItemList.Count; i++)
				{
					num2 = m_progressLadderItemList[i].m_xpThreshold;
					m_progressLadderItemList[i].m_levelXpMin = num2 + num;
					m_progressLadderItemList[Math.Max(i - 1, 0)].m_levelXpMax = num2 + num;
					num += num2;
				}
				m_progressLadderItemList[m_progressLadderItemList.Count - 1].m_levelXpMax = m_progressLadderItemList[m_progressLadderItemList.Count - 1].m_levelXpMin;
			}
			m_xpTotal = num;
		}

		private void UpdateMultiplierLevelValues()
		{
			float levelMultiplier = 1f;
			for (int i = 0; i < m_progressLadderItemList.Count; i++)
			{
				if (m_progressLadderItemList[i].m_levelRewardList != null)
				{
					for (int j = 0; j < m_progressLadderItemList[i].m_levelRewardList.Count; j++)
					{
						if (m_progressLadderItemList[i].m_levelRewardList[j].m_rewardType == RewardType.MultiplierUpgrade)
						{
							levelMultiplier = m_progressLadderItemList[i].m_levelRewardList[j].m_rewardQuantity;
						}
					}
				}
				m_progressLadderItemList[i].m_levelMultiplier = levelMultiplier;
			}
		}

		public void ProgressLevelAchieved(int lastProgressAmountAnimated, int previousLevel, int newLevel)
		{
			interstitialList.Clear();
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Progress Ladder Level Up"))
			{
				playerStateWriter.PlayerState.SetProgressLadderAnimatedXPAmount(lastProgressAmountAnimated);
				if (newLevel >= 0 && newLevel < m_progressLadderItemList.Count)
				{
					ProgressLadderItem progressLadderItem = m_progressLadderItemList[newLevel];
					string[] array = new string[progressLadderItem.m_levelRewardList.Count];
					float[] array2 = new float[progressLadderItem.m_levelRewardList.Count];
					bool[] array3 = new bool[progressLadderItem.m_levelRewardList.Count];
					if (progressLadderItem != null)
					{
						for (int i = 0; i < progressLadderItem.m_levelRewardList.Count; i++)
						{
							ProgressLadderReward progressLadderReward = progressLadderItem.m_levelRewardList[i];
							array[i] = progressLadderReward.m_rewardIdentifier;
							array2[i] = progressLadderReward.m_rewardQuantity;
							array3[i] = progressLadderReward.m_rewardType != RewardType.MultiplierUpgrade && progressLadderReward.m_rewardType != RewardType.None;
							RewardItem(playerStateWriter, progressLadderReward, newLevel, array3[i]);
						}
					}
					Telemetry.A27_PlayerLevelUp(previousLevel, newLevel, array, array2, array3);
					string value = (newLevel + 1).ToString();
					TrackingEvent.Send("af_level_achieved", new Dictionary<string, string>
					{
						{ "af_level", value },
						{
							"af_score",
							PlayerState.Instance.XP.ToString()
						}
					});
					HLEventDispatch.GenerateEvent("OnIncreaseXPLevel");
				}
				float globalMultiplier = PlayerState.Instance.GlobalMultiplier;
				float globalMultiplierForLevel = MonoSingleton<ProgressLadderManager>.Instance.GetGlobalMultiplierForLevel(PlayerState.Instance.GetXPLevel);
				float globalMultiplier2 = Mathf.Max(globalMultiplier, globalMultiplierForLevel);
				if (globalMultiplierForLevel > globalMultiplier)
				{
					playerStateWriter.PlayerState.SetGlobalMultiplier(globalMultiplier2);
				}
				HLEventDispatch.GenerateEvent("OnIncreaseXPLevel");
			}
			ShowRewardInterstitials();
		}

		public void UpdateLastProgressSeen(int lastXpAnimated)
		{
			if (lastXpAnimated != PlayerState.Instance.ProgressLadderAnimatedXPAmount)
			{
				using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Progress Ladder Level Up"))
				{
					playerStateWriter.PlayerState.SetProgressLadderAnimatedXPAmount(lastXpAnimated);
				}
			}
		}

		private void RewardItem(PlayerStateWriter writer, ProgressLadderReward reward, int level, bool notify)
		{
			if (reward.m_disabledByMigration)
			{
				return;
			}
			switch (reward.m_rewardType)
			{
			case RewardType.PrizeBox:
			{
				MonoSingleton<InboxManager>.Instance.AddItem(LanguageStringIdentifier.INBOX_PROGRESS_TITLE, LanguageStringIdentifier.INBOX_PROGRESS_PRIZE, reward.m_rewardIdentifier, (int)reward.m_rewardQuantity, writer);
				int num = interstitialList.IndexOf(LevelUpInterstitialDialog.InterstitialRewardType.MultiplierUpgrade);
				if (num != -1 && interstitialList[num].level == level)
				{
					LevelUpInterstitialDialog.IntersititialRewardDisplayInfo intersititialRewardDisplayInfo = interstitialList[num];
					interstitialList.RemoveAt(num);
					LevelUpInterstitialDialog.InterstitialRewardType type = LevelUpInterstitialDialog.InterstitialRewardType.Combo;
					interstitialList.Add(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(type, level, intersititialRewardDisplayInfo.multiplierText, reward.m_text, string.Empty, string.Empty, string.Empty, CharacterDefines.Type.None, MenuPageIdentifier.None, reward.m_rewardImage));
				}
				else
				{
					LevelUpInterstitialDialog.InterstitialRewardType type = LevelUpInterstitialDialog.InterstitialRewardType.PrizeBox;
					interstitialList.Add(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(type, level, string.Empty, reward.m_text, string.Empty, string.Empty, string.Empty, CharacterDefines.Type.None, MenuPageIdentifier.None, reward.m_rewardImage));
				}
				break;
			}
			case RewardType.MultiplierUpgrade:
			{
				int num = interstitialList.IndexOf(LevelUpInterstitialDialog.InterstitialRewardType.PrizeBox);
				if (num != -1 && interstitialList[num].level == level)
				{
					LevelUpInterstitialDialog.IntersititialRewardDisplayInfo intersititialRewardDisplayInfo = interstitialList[num];
					interstitialList.RemoveAt(num);
					LevelUpInterstitialDialog.InterstitialRewardType type = LevelUpInterstitialDialog.InterstitialRewardType.Combo;
					interstitialList.Add(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(type, level, reward.m_text, intersititialRewardDisplayInfo.prizeboxText, string.Empty, string.Empty, string.Empty, CharacterDefines.Type.None, MenuPageIdentifier.None, intersititialRewardDisplayInfo.characterPrizeboxImage));
				}
				else
				{
					LevelUpInterstitialDialog.InterstitialRewardType type = LevelUpInterstitialDialog.InterstitialRewardType.MultiplierUpgrade;
					interstitialList.Add(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(type, level, reward.m_text, string.Empty, string.Empty, string.Empty, string.Empty, CharacterDefines.Type.None, MenuPageIdentifier.None, null));
				}
				break;
			}
			case RewardType.Feature:
				if (MonoSingleton<FeatureUnlockManager>.Instance.TriggerUnlockForLevel(writer, level))
				{
					interstitialList.Add(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(LevelUpInterstitialDialog.InterstitialRewardType.Feature, level, string.Empty, string.Empty, reward.m_featureInfo.m_name, string.Empty, string.Empty, CharacterDefines.Type.None, reward.m_featureInfo.m_showMeTargetPage, null));
				}
				break;
			case RewardType.CharacterAvailability:
				interstitialList.Add(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(LevelUpInterstitialDialog.InterstitialRewardType.Character, level, string.Empty, string.Empty, HLLanguage.Strings.GetString(reward.m_characterInfo.Name), HLLanguage.Strings.GetString(reward.m_characterInfo.AbilityDescription), HLLanguage.Strings.GetString(reward.m_characterInfo.AbilityShortDescription), reward.m_characterInfo.Character, MenuPageIdentifier.None, reward.m_characterInfo.m_characterImage));
				break;
			}
			if (notify)
			{
				VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(reward.m_rewardIdentifier);
				if (product != null)
				{
					Telemetry.A2_BenefitGranted(product, (int)reward.m_rewardQuantity, null, ProvideContentSource.Reward, "LevelUpReward");
				}
			}
		}

		public void ShowRewardInterstitials()
		{
			PageStackSystem<DialogPage>.State currentState = DialogSystem.Instance.CurrentState;
			int count = interstitialList.Count;
			for (int i = 0; i < count; i++)
			{
				if (currentState != PageStackSystem<DialogPage>.State.ClosingPage && currentState != PageStackSystem<DialogPage>.State.OpeningPage)
				{
					DialogSystem.Instance.EnqueuePageAfterCurrent(DialogPageIdentifier.level_up_interstitial);
				}
			}
		}

		public LevelUpInterstitialDialog.IntersititialRewardDisplayInfo DeQueueInterstitialInfo()
		{
			LevelUpInterstitialDialog.IntersititialRewardDisplayInfo result = null;
			foreach (LevelUpInterstitialDialog.IntersititialRewardDisplayInfo interstitial in interstitialList)
			{
				if (interstitial.type == LevelUpInterstitialDialog.InterstitialRewardType.PrizeBox || interstitial.type == LevelUpInterstitialDialog.InterstitialRewardType.MultiplierUpgrade || interstitial.type == LevelUpInterstitialDialog.InterstitialRewardType.Combo)
				{
					interstitialList.Remove(interstitial);
					return interstitial;
				}
			}
			if (interstitialList.Count > 0)
			{
				result = interstitialList[0];
				interstitialList.RemoveAt(0);
			}
			return result;
		}

		public void AddInterstitialListDebug(LevelUpInterstitialDialog.IntersititialRewardDisplayInfo info)
		{
			interstitialList.Add(info);
		}

		private void ResetProgressLadderList()
		{
			for (int i = 0; i < m_progressLadderItemList.Count; i++)
			{
				for (int j = 0; j < m_progressLadderItemList[i].m_levelRewardList.Count; j++)
				{
					m_progressLadderItemList[i].m_levelRewardList[j].m_disabledByMigration = false;
				}
			}
		}

		private void UpdateProgressionData(int playerLevel)
		{
			UpdateMultipliers();
			UpdatePrizeBoxes();
			UpdateCharacterUnlockLevels(playerLevel);
			UpdateFeatureUnlockLevels(playerLevel);
		}

		private void UpdateMultipliers()
		{
			Migration_RemoveGlobalMultiplierPrizes();
			float num = 0f;
			for (int i = 0; i < m_progressLadderItemList.Count; i++)
			{
				for (int j = 0; j < m_progressLadderItemList[i].m_levelRewardList.Count; j++)
				{
					if (m_progressLadderItemList[i].m_levelRewardList[j].m_rewardType == RewardType.MultiplierUpgrade)
					{
						num = m_progressLadderItemList[i].m_levelRewardList[j].m_rewardQuantity;
						m_progressLadderItemList[i].m_levelRewardList[j].m_text = MonoSingleton<XPProgressManager>.Instance.LevelMultiplierAsMultiplierString(num);
						m_progressLadderItemList[i].m_levelRewardList[j].m_rewardImage = null;
					}
				}
			}
		}

		private void Migration_RemoveGlobalMultiplierPrizes()
		{
			int progressLadderFirstXPAmount = PlayerState.Instance.ProgressLadderFirstXPAmount;
			float globalMultiplier = PlayerState.Instance.GlobalMultiplier;
			for (int i = 0; i < m_progressLadderItemList.Count; i++)
			{
				if (m_progressLadderItemList[i].m_levelRewardList == null)
				{
					continue;
				}
				for (int j = 0; j < m_progressLadderItemList[i].m_levelRewardList.Count; j++)
				{
					if (m_progressLadderItemList[i].m_levelRewardList[j].m_rewardType == RewardType.MultiplierUpgrade && (globalMultiplier > m_progressLadderItemList[i].m_levelRewardList[j].m_rewardQuantity || progressLadderFirstXPAmount > m_progressLadderItemList[i].m_levelXpMin))
					{
						m_progressLadderItemList[i].m_levelRewardList[j].m_disabledByMigration = true;
					}
				}
			}
		}

		private void UpdatePrizeBoxes()
		{
			Migration_RemovePrizeBoxes();
			for (int i = 0; i < m_progressLadderItemList.Count; i++)
			{
				for (int j = 0; j < m_progressLadderItemList[i].m_levelRewardList.Count; j++)
				{
					if (m_progressLadderItemList[i].m_levelRewardList[j].m_rewardType == RewardType.PrizeBox)
					{
						m_progressLadderItemList[i].m_levelRewardList[j].m_text = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeText(m_progressLadderItemList[i].m_levelRewardList[j].m_rewardIdentifier);
					}
				}
			}
		}

		public void UpdatePrizeBoxImages()
		{
			for (int i = 0; i < m_progressLadderItemList.Count; i++)
			{
				for (int j = 0; j < m_progressLadderItemList[i].m_levelRewardList.Count; j++)
				{
					if (m_progressLadderItemList[i].m_levelRewardList[j].m_rewardType == RewardType.PrizeBox)
					{
						m_progressLadderItemList[i].m_levelRewardList[j].m_rewardImage = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeImage(m_progressLadderItemList[i].m_levelRewardList[j].m_rewardIdentifier);
					}
				}
			}
		}

		private void Migration_RemovePrizeBoxes()
		{
			int progressLadderFirstXPAmount = PlayerState.Instance.ProgressLadderFirstXPAmount;
			for (int i = 0; i < m_progressLadderItemList.Count; i++)
			{
				if (progressLadderFirstXPAmount <= m_progressLadderItemList[i].m_levelXpMin)
				{
					continue;
				}
				for (int j = 0; j < m_progressLadderItemList[i].m_levelRewardList.Count; j++)
				{
					if (m_progressLadderItemList[i].m_levelRewardList[j].m_rewardType == RewardType.PrizeBox)
					{
						m_progressLadderItemList[i].m_levelRewardList[j].m_disabledByMigration = true;
					}
				}
			}
		}

		private void UpdateCharacterUnlockLevels(int playerLevel)
		{
			if (m_progressLadderItemList == null)
			{
				return;
			}
			foreach (CharacterDefines.Type value in Enum.GetValues(typeof(CharacterDefines.Type)))
			{
				if (value == CharacterDefines.Type.None)
				{
					continue;
				}
				TeamSwapCharacterInformation teamSwapCharacterInformation = MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(value);
				if (teamSwapCharacterInformation.m_unlocksAtLevel <= 0 || (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(teamSwapCharacterInformation.Character) && playerLevel < teamSwapCharacterInformation.m_unlocksAtLevel))
				{
					continue;
				}
				ProgressLadderReward progressLadderReward = new ProgressLadderReward();
				progressLadderReward.m_rewardType = RewardType.CharacterAvailability;
				progressLadderReward.m_rewardIdentifier = Enum.GetName(typeof(CharacterDefines.Type), value);
				progressLadderReward.m_rewardImage = teamSwapCharacterInformation.m_junctionImage;
				progressLadderReward.m_text = progressLadderReward.m_rewardIdentifier;
				progressLadderReward.m_characterInfo = teamSwapCharacterInformation;
				progressLadderReward.m_featureInfo = null;
				int unlocksAtLevel = teamSwapCharacterInformation.m_unlocksAtLevel;
				if (unlocksAtLevel >= m_progressLadderItemList.Count)
				{
					continue;
				}
				bool flag = false;
				for (int i = 0; i < m_progressLadderItemList[unlocksAtLevel].m_levelRewardList.Count; i++)
				{
					if (m_progressLadderItemList[unlocksAtLevel].m_levelRewardList[i].m_rewardType == RewardType.CharacterAvailability)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					m_progressLadderItemList[unlocksAtLevel].m_levelRewardList.Insert(0, progressLadderReward);
				}
			}
		}

		private void UpdateFeatureUnlockLevels(int playerLevel)
		{
			if (m_progressLadderItemList == null)
			{
				return;
			}
			for (int i = 0; i < m_progressLadderItemList.Count; i++)
			{
				UnlockableFeature featureData;
				if (!MonoSingleton<FeatureUnlockManager>.Instance.GetFeatureUnlockForLevel(i, out featureData))
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < m_progressLadderItemList[i].m_levelRewardList.Count; j++)
				{
					if (m_progressLadderItemList[i].m_levelRewardList[j].m_rewardType == RewardType.Feature)
					{
						flag = true;
					}
				}
				if (!flag && (i <= playerLevel || !MonoSingleton<FeatureUnlockManager>.Instance.CheckFeatureUnlockStatus(featureData)))
				{
					ProgressLadderReward progressLadderReward = new ProgressLadderReward();
					progressLadderReward.m_rewardType = RewardType.Feature;
					progressLadderReward.m_rewardIdentifier = featureData.m_name;
					progressLadderReward.m_rewardImage = featureData.m_image;
					progressLadderReward.m_text = HLLanguage.Strings.GetString(featureData.m_localisationId);
					progressLadderReward.m_characterInfo = null;
					progressLadderReward.m_featureInfo = featureData;
					m_progressLadderItemList[i].m_levelRewardList.Insert(0, progressLadderReward);
				}
			}
		}

		public int GetXpForLevel(int level)
		{
			level = Mathf.Min(level, m_progressLadderItemList.Count - 1);
			return m_progressLadderItemList[level].m_levelXpMax;
		}

		public int GetLevelForXp(int xp)
		{
			for (int i = 0; i < m_progressLadderItemList.Count; i++)
			{
				if (xp >= m_progressLadderItemList[i].m_levelXpMin && xp < m_progressLadderItemList[i].m_levelXpMax)
				{
					return i;
				}
			}
			return m_progressLadderItemList.Count - 1;
		}

		public float GetGlobalMultiplierForLevel(int level)
		{
			float result = 1f;
			if (m_progressLadderItemList != null && level > 0 && level < m_progressLadderItemList.Count)
			{
				result = m_progressLadderItemList[level].m_levelMultiplier;
			}
			return result;
		}

		public int GetMaxXP()
		{
			return m_xpTotal;
		}

		public int GetMaxXpLevel()
		{
			return m_progressLadderItemList.Count - 1;
		}
	}
}
