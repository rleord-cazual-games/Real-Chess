using System;
using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.Analytics;
using SonicDash.Constants;
using SonicDash.Gameplay;
using SonicDash.Player.Components;
using SonicDash.Progress;
using SonicDash.UI;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Inventory
{
	public class CharacterAbilityLevels : MonoSingleton<CharacterAbilityLevels>
	{
		public delegate void ConfirmOperation();

		public class CharacterAbilityLevelData
		{
			public List<ScoreMultiplier> m_scoreMultipliers;

			private List<BonusAbilityObject> m_bonusAbilityObjects;

			private CharacterDefines.Type m_characterType;

			public CharacterAbilityLevelData(CharacterDefines.Type characterType, List<ScoreMultiplier> scoreMultipliers, List<BonusAbilityObject> bonusAbilityObjects)
			{
				m_scoreMultipliers = scoreMultipliers;
				m_bonusAbilityObjects = bonusAbilityObjects;
				m_characterType = characterType;
			}

			public int GetNumScoreMultipliers()
			{
				return m_scoreMultipliers[0].GetNumMultipliers();
			}

			public string GetUpgradableName()
			{
				if (m_scoreMultipliers.Count > 0)
				{
					return HLLanguage.Strings.GetString(m_scoreMultipliers[0].AbilityNameStringID);
				}
				return string.Empty;
			}

			public string GetUpgradableNameShort()
			{
				if (m_scoreMultipliers.Count > 0)
				{
					return HLLanguage.Strings.GetString(m_scoreMultipliers[0].AbilityNameShortStringID);
				}
				return string.Empty;
			}

			public LanguageStringIdentifier GetUpgradableNameShortStringId()
			{
				if (m_scoreMultipliers.Count > 0)
				{
					return (LanguageStringIdentifier)Enum.Parse(typeof(LanguageStringIdentifier), m_scoreMultipliers[0].AbilityNameShortStringID);
				}
				return LanguageStringIdentifier.None;
			}

			public string GetScoreMulitplierPercentage()
			{
				string format = HLLanguage.Strings.GetString(m_scoreMultipliers[0].AbilityMultiplierStringID);
				float num = 100f * (m_scoreMultipliers[0].GetMultiplier() - 1f);
				return string.Format(format, (int)(num + 0.5f));
			}

			public string GetUpgradableValue()
			{
				if (m_scoreMultipliers.Count > 0)
				{
					return m_scoreMultipliers[0].GetMultiplier().ToString();
				}
				return string.Empty;
			}

			public float GetUpgradableValueRaw()
			{
				if (m_scoreMultipliers.Count > 0)
				{
					return m_scoreMultipliers[0].GetMultiplier();
				}
				return -1f;
			}

			public string GetNextUpgradableValue()
			{
				if (m_scoreMultipliers.Count > 0)
				{
					return m_scoreMultipliers[0].GetNextMultiplier().ToString();
				}
				return string.Empty;
			}

			public float GetNextUpgradableValueRaw()
			{
				if (m_scoreMultipliers.Count > 0)
				{
					return m_scoreMultipliers[0].GetNextMultiplier();
				}
				return -1f;
			}

			public string GetUpgradableValuePrefix()
			{
				if (m_scoreMultipliers.Count > 0)
				{
					return m_scoreMultipliers[0].AbilityValuePrefix;
				}
				return string.Empty;
			}

			public void UpgradableLevelIncrease(PlayerStateWriter writer)
			{
				CharacterState characterState = PlayerState.Instance.GetCharacterState(m_characterType);
				characterState.IncreaseUpgradeLevel();
				writer.PlayerState.SetCharacterState(m_characterType, characterState);
				EvaluateBonusLockStatus();
			}

			public void UpgradableLevelDecrease(PlayerStateWriter writer)
			{
				CharacterState characterState = PlayerState.Instance.GetCharacterState(m_characterType);
				characterState.DecreaseUpgradeLevel();
				writer.PlayerState.SetCharacterState(m_characterType, characterState);
				EvaluateBonusLockStatus();
			}

			public int GetUpgradableLevel()
			{
				return PlayerState.Instance.GetCharacterState(m_characterType).UpgradableLevel;
			}

			public bool ThisCriteriaAffectsScore(Scoring.ScoreCriteria criteria)
			{
				for (int i = 0; i < m_scoreMultipliers.Count; i++)
				{
					if (m_scoreMultipliers[i].AffectsScoreModifier == criteria)
					{
						return true;
					}
				}
				return false;
			}

			public float GetScoreMultiplier(Scoring.ScoreCriteria criteria)
			{
				float num = 0f;
				for (int i = 0; i < m_scoreMultipliers.Count; i++)
				{
					if (m_scoreMultipliers[i].AffectsScoreModifier != criteria)
					{
						continue;
					}
					if (m_scoreMultipliers[i].OnlyActiveDuringDash)
					{
						if (MonoSingleton<Dashing>.Instance.IsDashing)
						{
							num += m_scoreMultipliers[i].GetMultiplier();
						}
					}
					else
					{
						num += m_scoreMultipliers[i].GetMultiplier();
					}
				}
				return (num != 0f) ? num : 1f;
			}

			public float GetScoreMultiplierAtLevel(int level)
			{
				return m_scoreMultipliers[0].GetMultiplierAtLevel(level);
			}

			public int GetComboCountMultiplier(Scoring.ScoreCriteria criteria)
			{
				int num = 0;
				for (int i = 0; i < m_bonusAbilityObjects.Count; i++)
				{
					if (m_bonusAbilityObjects[i].enabled && m_bonusAbilityObjects[i].Unlocked && m_bonusAbilityObjects[i].GetType() == typeof(ComboCountMultiplier))
					{
						ComboCountMultiplier comboCountMultiplier = (ComboCountMultiplier)m_bonusAbilityObjects[i];
						if (comboCountMultiplier.AffectsScoreModifier == criteria)
						{
							num += comboCountMultiplier.Multiplier;
						}
					}
				}
				return (num == 0) ? 1 : num;
			}

			public bool GetProtectedAgainst(ProtectionAbility.ThreatType protectedAgainst)
			{
				for (int i = 0; i < m_bonusAbilityObjects.Count; i++)
				{
					if (m_bonusAbilityObjects[i].enabled && m_bonusAbilityObjects[i].Unlocked && m_bonusAbilityObjects[i].GetType() == typeof(ProtectionAbility))
					{
						ProtectionAbility protectionAbility = (ProtectionAbility)m_bonusAbilityObjects[i];
						if (protectionAbility.ProtectsAgainst == protectedAgainst)
						{
							return true;
						}
					}
				}
				return false;
			}

			public void EvaluateBonusLockStatus()
			{
			}
		}

		[SerializeField]
		public int firstAbilityLockedLevel = 4;

		[SerializeField]
		public int secondAbilityLockedLevel = 9;

		[SerializeField]
		private string m_characterUpgradeProductIDs = string.Empty;

		private ConfirmOperation m_upgradeConfirmedCallback;

		public List<CharacterAbilityLevelData> m_CharacterAbilityLevelsAmounts { get; private set; }

		public event Action<CharacterDefines.Type, CharacterAbilityLevelData> OnCharacterAbilityLevelsChange = delegate
		{
		};

		private List<ScoreMultiplier> GetCharacterScoreMultipliers(int characterID, ScoreMultiplier[] scoreMultipliers)
		{
			List<ScoreMultiplier> list = new List<ScoreMultiplier>();
			for (int i = 0; i < scoreMultipliers.Length; i++)
			{
				int characterID2 = CharacterDefines.GetCharacterID(scoreMultipliers[i].AffectsCharacterType);
				if (characterID2 == characterID)
				{
					list.Add(scoreMultipliers[i]);
				}
			}
			return list;
		}

		private List<BonusAbilityObject> GetCharacterBonusAbilities(int characterID, BonusAbilityObject[] comboMultipliers)
		{
			List<BonusAbilityObject> list = new List<BonusAbilityObject>();
			for (int i = 0; i < comboMultipliers.Length; i++)
			{
				int characterID2 = CharacterDefines.GetCharacterID(comboMultipliers[i].AffectsCharacterType);
				if (characterID2 == characterID)
				{
					list.Add(comboMultipliers[i]);
				}
			}
			return list;
		}

		public bool IsPrimaryAbilityAvailable(CharacterDefines.Type character)
		{
			return true;
		}

		public bool IsNextLevelLocked(CharacterDefines.Type character)
		{
			int num = GetUpgradableLevel(character) + 1;
			if (num == firstAbilityLockedLevel || num == secondAbilityLockedLevel)
			{
				return true;
			}
			return false;
		}

		public bool CanUpgrade(CharacterDefines.Type character)
		{
			if (character == CharacterDefines.Type.None)
			{
				return false;
			}
			int num = GetUpgradableLevel(character) + 1;
			if (num < GetNumUpgradeLevels(character))
			{
				return true;
			}
			return false;
		}

		public bool CompleteLevelUpgrade(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (!success)
			{
				return false;
			}
			CharacterDefines.Type type = (CharacterDefines.Type)context.Metadata;
			if (type != CharacterDefines.Type.None)
			{
				DoUpgradeLevel(writer, type);
				Telemetry.A9_CharacterUpgrade(context);
				if (!MonoSingleton<CharacterAbilityLevels>.Instance.CanUpgrade(type))
				{
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.CharactersFullyUpgraded, 1L);
				}
				HLEventDispatch.GenerateEvent("OnUpgradeCharacter");
			}
			DialogConfirmedPurchase.DisplayProperties props = new DialogConfirmedPurchase.DisplayProperties();
			if (type != CharacterDefines.Type.None)
			{
				props.m_character = type;
				props.m_characterSpriteLabelID = CharacterDefines.GetLocalisedName(type);
				int upgradableLevel = GetUpgradableLevel(type);
				bool flag = upgradableLevel == firstAbilityLockedLevel;
				bool flag2 = upgradableLevel == secondAbilityLockedLevel;
				bool flag3 = upgradableLevel == GetNumUpgradeLevels(type) - 1;
				if (flag || flag2 || flag3)
				{
					props.m_subTitleID = LanguageStringIdentifier.LABEL_EVOLVE_INFO;
					Vendor.RewardContext rewardContext = new Vendor.RewardContext("XP");
					int quantity = MonoSingleton<ProgressLadderManager>.Instance.CharacterFirstEvolveXP;
					if (flag2)
					{
						quantity = MonoSingleton<ProgressLadderManager>.Instance.CharacterSecondEvolveXP;
					}
					else if (flag3)
					{
						quantity = MonoSingleton<ProgressLadderManager>.Instance.CharacterFinalEvolveXP;
					}
					rewardContext.Quantity = quantity;
					MonoSingleton<Vendor>.Instance.RewardContent(rewardContext, writer, null, "CharacterEvolvedReward");
				}
				GetCharacterUpgradeAbilityString(type, ref props);
				float number = -1f;
				GetUpgradableMultiplierValue(type, ref number);
				props.m_upgradeNumber = number;
				if (upgradableLevel == 1 || flag || flag2 || flag3)
				{
					DialogConfirmedPurchaseHelper.OpenDialogConfirmedPurchase(props);
				}
			}
			if (m_upgradeConfirmedCallback != null)
			{
				m_upgradeConfirmedCallback();
			}
			return true;
		}

		private void GetCharacterUpgradeAbilityString(CharacterDefines.Type character, ref DialogConfirmedPurchase.DisplayProperties props)
		{
			props.m_Ability1DescID = CharacterDefines.GetLocalisedUpgradeAbility(character);
			props.m_Ability1NameID = CharacterDefines.GetLocalisedScoreBonusDescription(character, false, false);
		}

		public void UpgradeAbility(CharacterDefines.Type character, CharacterDefines.Type characterContent, ConfirmOperation confirmCallback)
		{
			string productID;
			int index;
			CalcNextAbilityProductID(character, out productID, out index);
			if (CanUpgrade(character))
			{
				Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext(productID);
				purchaseContext.Quantity = 1;
				purchaseContext.PromptWhenShortOfFunds = true;
				purchaseContext.Metadata = characterContent;
				purchaseContext.PurchaseIndex = index;
				m_upgradeConfirmedCallback = confirmCallback;
				MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, CompleteLevelUpgrade);
			}
		}

		public void DoUpgradeLevel(PlayerStateWriter writer, CharacterDefines.Type character)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			UpgradableLevel_Increase(writer, character);
			this.OnCharacterAbilityLevelsChange(character, m_CharacterAbilityLevelsAmounts[characterID]);
		}

		protected virtual void Start()
		{
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
		}

		private void Initialise()
		{
			int num = EnumUtilities.GetCount<CharacterDefines.Type>() - 1;
			m_CharacterAbilityLevelsAmounts = new List<CharacterAbilityLevelData>(num);
			ScoreMultiplier[] components = GetComponents<ScoreMultiplier>();
			BonusAbilityObject[] components2 = GetComponents<BonusAbilityObject>();
			for (int i = 0; i < num; i++)
			{
				List<ScoreMultiplier> characterScoreMultipliers = GetCharacterScoreMultipliers(i, components);
				List<BonusAbilityObject> characterBonusAbilities = GetCharacterBonusAbilities(i, components2);
				CharacterAbilityLevelData item = new CharacterAbilityLevelData(CharacterDefines.GetCharacterTypeFromID(i), characterScoreMultipliers, characterBonusAbilities);
				m_CharacterAbilityLevelsAmounts.Add(item);
			}
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			Initialise();
			for (int i = 0; i < m_CharacterAbilityLevelsAmounts.Count; i++)
			{
				m_CharacterAbilityLevelsAmounts[i].EvaluateBonusLockStatus();
			}
		}

		private bool GetProperty(HLPropertyList propertyList, ref int intProperty, string charName, string propertyNameTag)
		{
			if (propertyList.PropertyValid(charName + propertyNameTag))
			{
				intProperty = propertyList.AsInt(propertyNameTag);
				return true;
			}
			return false;
		}

		private void CalcNextAbilityProductID(CharacterDefines.Type character, out string productID, out int index)
		{
			index = GetUpgradableLevel(character);
			productID = m_characterUpgradeProductIDs;
		}

		public int CalcNextAbilityLevelCost(CharacterDefines.Type character)
		{
			string productID;
			int index;
			CalcNextAbilityProductID(character, out productID, out index);
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(productID);
			if ((bool)product && product.GetSupportsProductCostIndex(index))
			{
				int cost;
				VendorProduct.ProductCost.Type type;
				product.CalculateCost(index, out cost, out type);
				return cost;
			}
			return -1;
		}

		public bool GetSignatureAbilityName(CharacterDefines.Type charType, ref string name)
		{
			name = HLLanguage.Strings.GetString(CharacterDefines.GetLocalisedSignatureAbility(charType, false, false));
			return true;
		}

		public int GetNumUpgradeLevels(CharacterDefines.Type charType)
		{
			int characterID = CharacterDefines.GetCharacterID(charType);
			if (characterID >= 0)
			{
				return m_CharacterAbilityLevelsAmounts[characterID].GetNumScoreMultipliers();
			}
			return 0;
		}

		public void UpgradableLevel_Increase(PlayerStateWriter writer, CharacterDefines.Type charType)
		{
			int characterID = CharacterDefines.GetCharacterID(charType);
			if (characterID >= 0)
			{
				m_CharacterAbilityLevelsAmounts[characterID].UpgradableLevelIncrease(writer);
			}
		}

		public void UpgradableLevel_Decrease(PlayerStateWriter writer, CharacterDefines.Type charType)
		{
			int characterID = CharacterDefines.GetCharacterID(charType);
			if (characterID >= 0)
			{
				m_CharacterAbilityLevelsAmounts[characterID].UpgradableLevelDecrease(writer);
			}
		}

		public int GetUpgradableLevel(CharacterDefines.Type charType)
		{
			int characterID = CharacterDefines.GetCharacterID(charType);
			if (characterID >= 0)
			{
				return m_CharacterAbilityLevelsAmounts[characterID].GetUpgradableLevel();
			}
			return 0;
		}

		public bool ThisCriteriaAffectsScore(CharacterDefines.Type character, Scoring.ScoreCriteria criteria)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				return m_CharacterAbilityLevelsAmounts[characterID].ThisCriteriaAffectsScore(criteria);
			}
			return false;
		}

		public float GetUpgradableMultiplier(CharacterDefines.Type character, Scoring.ScoreCriteria criteria)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				return m_CharacterAbilityLevelsAmounts[characterID].GetScoreMultiplier(criteria);
			}
			return 1f;
		}

		public void GetScoreMultiplierPercentage(CharacterDefines.Type character, ref string percentage)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				percentage = m_CharacterAbilityLevelsAmounts[characterID].GetScoreMulitplierPercentage();
			}
			else
			{
				percentage = string.Empty;
			}
		}

		public void GetUpgradableMultiplierName(CharacterDefines.Type character, ref string name)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				name = m_CharacterAbilityLevelsAmounts[characterID].GetUpgradableName();
			}
		}

		public void GetUpgradableMultiplierNameShort(CharacterDefines.Type character, ref string name)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				name = m_CharacterAbilityLevelsAmounts[characterID].GetUpgradableNameShort();
			}
		}

		public LanguageStringIdentifier GetUpgradableMultiplierNameShortStringId(CharacterDefines.Type character)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				return m_CharacterAbilityLevelsAmounts[characterID].GetUpgradableNameShortStringId();
			}
			return LanguageStringIdentifier.None;
		}

		public void GetUpgradableMultiplierValue(CharacterDefines.Type character, ref string name)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				name = m_CharacterAbilityLevelsAmounts[characterID].GetUpgradableValue();
			}
		}

		public void GetUpgradableMultiplierValue(CharacterDefines.Type character, ref float number)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				number = m_CharacterAbilityLevelsAmounts[characterID].GetUpgradableValueRaw();
			}
		}

		public void GetNextUpgradableMultiplierValue(CharacterDefines.Type character, ref string name)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				name = m_CharacterAbilityLevelsAmounts[characterID].GetNextUpgradableValue();
			}
		}

		public void GetNextUpgradableMultiplierValue(CharacterDefines.Type character, ref float number)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				number = m_CharacterAbilityLevelsAmounts[characterID].GetNextUpgradableValueRaw();
			}
		}

		public void GetUpgradableMultiplierValuePrefix(CharacterDefines.Type character, ref string name)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				name = m_CharacterAbilityLevelsAmounts[characterID].GetUpgradableValuePrefix();
			}
		}

		public int GetBonusAbilityMultiplier(Scoring.ScoreCriteria criteria, CharacterDefines.Type charType)
		{
			int characterID = CharacterDefines.GetCharacterID(charType);
			if (characterID >= 0)
			{
				return m_CharacterAbilityLevelsAmounts[characterID].GetComboCountMultiplier(criteria);
			}
			return 1;
		}

		public bool GetBonusAbilityProtectedAgainst(ProtectionAbility.ThreatType protectedAgainst, CharacterDefines.Type charType)
		{
			int characterID = CharacterDefines.GetCharacterID(charType);
			if (characterID >= 0)
			{
				return m_CharacterAbilityLevelsAmounts[characterID].GetProtectedAgainst(protectedAgainst);
			}
			return false;
		}

		public void CheckAbilityStatus(AnimationController animController, CharacterDefines.Type charType)
		{
			int characterID = CharacterDefines.GetCharacterID(charType);
			if (characterID >= 0)
			{
				animController.UpgradableAbilityLevel(m_CharacterAbilityLevelsAmounts[characterID].GetUpgradableLevel());
			}
		}
	}
}
