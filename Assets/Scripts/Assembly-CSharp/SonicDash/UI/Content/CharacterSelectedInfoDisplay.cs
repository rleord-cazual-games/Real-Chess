using SonicDash.Constants;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class CharacterSelectedInfoDisplay : MonoBehaviour
	{
		[SerializeField]
		private GameObject[] m_characterBackgrounds;

		[SerializeField]
		private GameObject m_purchaseCharacterButton;

		[SerializeField]
		private GameObject m_abilityUpgradeButton;

		[SerializeField]
		private GameObject m_nextLevelInfo;

		[SerializeField]
		private GameObject m_rsrBalanceInfo;

		[SerializeField]
		private Text m_rsrBalanceAmount;

		[SerializeField]
		private ScrollRect m_scroll;

		public string NameString
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.NameString;
			}
			set
			{
			}
		}

		public string AbilityShortDescription
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.AbilityShortDescription;
			}
			set
			{
			}
		}

		public string ScoreBonusShortDescription
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.ScoreBonusShortDescription;
			}
			set
			{
			}
		}

		public string[] ScoreBonusValueLevels
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.ScoreBonusValueLevels;
			}
			set
			{
			}
		}

		public string PurchaseCharacterCost
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.PurchaseCharacterCost;
			}
			set
			{
			}
		}

		public string UpgradeAbilityCost
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.UpgradeAbilityCost;
			}
			set
			{
			}
		}

		public string NextLevelScoreBonusValue
		{
			get
			{
				return MonoSingleton<CharacterSelectedInfo>.Instance.NextLevelScoreBonusValue;
			}
			set
			{
			}
		}

		public int SelectedCharacterLevel
		{
			get
			{
				return MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableLevel(MonoSingleton<CharacterSelectedInfo>.Instance.Type);
			}
			private set
			{
			}
		}

		public void DialogShutdown()
		{
			CharacterSelectPage.Instance.UpdateCharacterSelected();
		}

		public void OnEnable()
		{
			CharacterDefines.Type type = MonoSingleton<CharacterSelectedInfo>.Instance.Type;
			int characterID = CharacterDefines.GetCharacterID(type);
			int upgradableLevel = MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableLevel(type);
			int num = MonoSingleton<CharacterAbilityLevels>.Instance.GetNumUpgradeLevels(type) - 1;
			m_scroll.verticalNormalizedPosition = 1f - (float)upgradableLevel / (float)num;
			for (int i = 0; i < m_characterBackgrounds.Length; i++)
			{
				m_characterBackgrounds[i].SetActive(i == characterID);
			}
			UpdateBannerGradients();
			RefreshUpgradeAbilityButton();
			m_rsrBalanceAmount.text = PlayerState.Instance.RedStarRings.ToString();
			bool flag = !string.IsNullOrEmpty(MonoSingleton<CharacterSelectedInfo>.Instance.NextLevelScoreBonusValue);
			if (m_purchaseCharacterButton != null && m_purchaseCharacterButton.activeSelf)
			{
				flag = false;
			}
			if (m_nextLevelInfo != null)
			{
				m_nextLevelInfo.SetActive(flag && !MonoSingleton<CharacterSelectedInfo>.Instance.NextLevelSpecial);
			}
			if (m_rsrBalanceInfo != null)
			{
				m_rsrBalanceInfo.SetActive(flag && MonoSingleton<CharacterSelectedInfo>.Instance.NextLevelSpecial);
			}
		}

		public void PurchaseCharacter()
		{
			MonoSingleton<CharacterUnLocks>.Instance.PurchaseCharacter(MonoSingleton<CharacterSelectedInfo>.Instance.Type, false);
		}

		public void UpgradeAbilityLevel()
		{
			CharacterSelectPage.Instance.UpgradeAbilityLevel();
		}

		private void UpdateBannerGradients()
		{
			if (!(this == null))
			{
				TeamColouriserGradient[] componentsInChildren = GetComponentsInChildren<TeamColouriserGradient>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].Colourise(MonoSingleton<CharacterSelectedInfo>.Instance.Type);
				}
			}
		}

		private void RefreshUpgradeAbilityButton()
		{
			if (!MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(MonoSingleton<CharacterSelectedInfo>.Instance.Type))
			{
				m_purchaseCharacterButton.SetActive(true);
				m_abilityUpgradeButton.SetActive(false);
				return;
			}
			m_purchaseCharacterButton.SetActive(false);
			if (MonoSingleton<CharacterAbilityLevels>.Instance.CanUpgrade(MonoSingleton<CharacterSelectedInfo>.Instance.Type))
			{
				m_abilityUpgradeButton.SetActive(true);
			}
			else
			{
				m_abilityUpgradeButton.SetActive(false);
			}
		}
	}
}
