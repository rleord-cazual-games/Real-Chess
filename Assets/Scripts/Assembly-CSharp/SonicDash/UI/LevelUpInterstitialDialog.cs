using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Progress;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class LevelUpInterstitialDialog : MonoSingleton<LevelUpInterstitialDialog>
	{
		public enum InterstitialRewardType
		{
			Feature = 0,
			Character = 1,
			PrizeBox = 2,
			MultiplierUpgrade = 3,
			Combo = 4
		}

		public class IntersititialRewardDisplayInfo
		{
			public InterstitialRewardType type;

			public int level;

			public string multiplierText;

			public string prizeboxText;

			public string characterName;

			public string characterShortAbility;

			public string characterLongAbility;

			public Sprite characterPrizeboxImage;

			public CharacterDefines.Type characterType;

			public MenuPageIdentifier showMeTargetPage;

			public IntersititialRewardDisplayInfo(InterstitialRewardType type, int level, string multiplierText, string prizeboxText, string characterName, string characterShortAbility, string characterLongAbility, CharacterDefines.Type characterType, MenuPageIdentifier showMeTargetPage, Sprite characterPrizeboxImage)
			{
				this.type = type;
				this.level = level;
				this.multiplierText = multiplierText;
				this.prizeboxText = prizeboxText;
				this.characterName = characterName;
				this.characterShortAbility = characterShortAbility;
				this.characterLongAbility = characterLongAbility;
				this.characterPrizeboxImage = characterPrizeboxImage;
				this.characterType = characterType;
				this.showMeTargetPage = showMeTargetPage;
			}
		}

		public class InterstitialListInfo : List<IntersititialRewardDisplayInfo>
		{
			public int IndexOf(object value)
			{
				InterstitialRewardType interstitialRewardType = (InterstitialRewardType)value;
				for (int i = 0; i < base.Count; i++)
				{
					if (base[i].type == interstitialRewardType)
					{
						return i;
					}
				}
				return -1;
			}
		}

		[SerializeField]
		private GameObject characterTemplate;

		[SerializeField]
		private GameObject spriteTemplate;

		[SerializeField]
		private GameObject eventTemplate;

		[SerializeField]
		private GameObject prizeboxTemplate;

		[SerializeField]
		private GameObject multiplierTemplate;

		[SerializeField]
		private GameObject comboTemplate;

		[SerializeField]
		private Button okButton;

		[SerializeField]
		private Text levelText;

		[SerializeField]
		private Text characterName;

		[SerializeField]
		private Image imageForCharacters;

		[SerializeField]
		private Text mainTextForCharacters;

		[SerializeField]
		private Text secondTextForCharacters;

		[SerializeField]
		private Text prizeTypeText;

		[SerializeField]
		private Image prizeTypeImage;

		[SerializeField]
		private Text multiplierText;

		[SerializeField]
		private Text prizeTypeComboText;

		[SerializeField]
		private Image prizeTypeComboImage;

		[SerializeField]
		private Text multiplierComboText;

		private CharacterDefines.Type characterToSelect;

		private MenuPageIdentifier showMeTargetPage;

		private IntersititialRewardDisplayInfo m_currentInfo;

		public LevelUpInterstitialDialogLinker interstitialActionTrigger;

		private void SetInterstitialData(IntersititialRewardDisplayInfo info)
		{
			if (info == null)
			{
				return;
			}
			levelText.text = (info.level + 1).ToString();
			m_currentInfo = info;
			switch (m_currentInfo.type)
			{
			case InterstitialRewardType.Character:
				EnableOnlyCharacterTemplate();
				if (characterName != null)
				{
					characterName.text = m_currentInfo.characterName;
				}
				if (imageForCharacters != null && m_currentInfo.characterPrizeboxImage != null)
				{
					imageForCharacters.sprite = m_currentInfo.characterPrizeboxImage;
				}
				if (mainTextForCharacters != null)
				{
					mainTextForCharacters.text = m_currentInfo.characterShortAbility;
				}
				if (secondTextForCharacters != null)
				{
					secondTextForCharacters.text = m_currentInfo.characterLongAbility;
				}
				characterToSelect = m_currentInfo.characterType;
				break;
			case InterstitialRewardType.Feature:
				EnableOnlyFeatureTemplate(m_currentInfo.characterName);
				showMeTargetPage = m_currentInfo.showMeTargetPage;
				break;
			case InterstitialRewardType.MultiplierUpgrade:
				EnableOnlyMultipliersTemplate();
				if (multiplierText != null)
				{
					multiplierText.text = m_currentInfo.multiplierText;
				}
				break;
			case InterstitialRewardType.PrizeBox:
				EnableOnlyPrizeBoxTemplate();
				if (prizeTypeText != null)
				{
					prizeTypeText.text = m_currentInfo.prizeboxText;
				}
				if (prizeTypeImage != null && (bool)m_currentInfo.characterPrizeboxImage)
				{
					prizeTypeImage.sprite = m_currentInfo.characterPrizeboxImage;
				}
				break;
			case InterstitialRewardType.Combo:
				EnableOnlyComboTemplate();
				if (prizeTypeComboText != null)
				{
					prizeTypeComboText.text = m_currentInfo.prizeboxText;
				}
				if (prizeTypeComboImage != null && m_currentInfo.characterPrizeboxImage != null)
				{
					prizeTypeComboImage.sprite = m_currentInfo.characterPrizeboxImage;
				}
				if (multiplierComboText != null)
				{
					multiplierComboText.text = m_currentInfo.multiplierText;
				}
				break;
			}
		}

		private void OnCharacterShowMe()
		{
			okButton.onClick.RemoveListener(OnCharacterShowMe);
			interstitialActionTrigger.OnCharacterShowMe(characterToSelect);
		}

		private void OnFeatureShowMe()
		{
			okButton.onClick.RemoveListener(OnFeatureShowMe);
			interstitialActionTrigger.OnFeatureShowMe(showMeTargetPage);
		}

		private void EnableOnlyCharacterTemplate()
		{
			if (characterTemplate != null)
			{
				characterTemplate.SetActive(true);
			}
			if (spriteTemplate != null)
			{
				spriteTemplate.SetActive(false);
			}
			if (eventTemplate != null)
			{
				eventTemplate.SetActive(false);
			}
			if (prizeboxTemplate != null)
			{
				prizeboxTemplate.SetActive(false);
			}
			if (multiplierTemplate != null)
			{
				multiplierTemplate.SetActive(false);
			}
			if (comboTemplate != null)
			{
				comboTemplate.SetActive(false);
			}
			okButton.gameObject.GetComponentsInChildren<HLLocalisedString>(true)[0].StringID = LanguageStringIdentifier.ACTION_SHOW_ME;
			okButton.onClick.AddListener(OnCharacterShowMe);
		}

		private void EnableOnlyFeatureTemplate(string featureName)
		{
			if (characterTemplate != null)
			{
				characterTemplate.SetActive(false);
			}
			if (featureName == "Sprites")
			{
				if (spriteTemplate != null)
				{
					spriteTemplate.SetActive(true);
				}
				if (eventTemplate != null)
				{
					eventTemplate.SetActive(false);
				}
			}
			else if (featureName == "Events")
			{
				if (spriteTemplate != null)
				{
					spriteTemplate.SetActive(false);
				}
				if (eventTemplate != null)
				{
					eventTemplate.SetActive(true);
				}
			}
			if (prizeboxTemplate != null)
			{
				prizeboxTemplate.SetActive(false);
			}
			if (multiplierTemplate != null)
			{
				multiplierTemplate.SetActive(false);
			}
			if (comboTemplate != null)
			{
				comboTemplate.SetActive(false);
			}
			okButton.gameObject.GetComponentsInChildren<HLLocalisedString>(true)[0].StringID = LanguageStringIdentifier.ACTION_SHOW_ME;
			okButton.onClick.AddListener(OnFeatureShowMe);
		}

		private void EnableOnlyPrizeBoxTemplate()
		{
			if (characterTemplate != null)
			{
				characterTemplate.SetActive(false);
			}
			if (spriteTemplate != null)
			{
				spriteTemplate.SetActive(false);
			}
			if (eventTemplate != null)
			{
				eventTemplate.SetActive(false);
			}
			if (prizeboxTemplate != null)
			{
				prizeboxTemplate.SetActive(true);
			}
			if (multiplierTemplate != null)
			{
				multiplierTemplate.SetActive(false);
			}
			if (comboTemplate != null)
			{
				comboTemplate.SetActive(false);
			}
			okButton.gameObject.GetComponentsInChildren<HLLocalisedString>(true)[0].StringID = LanguageStringIdentifier.ACTION_OK;
		}

		private void EnableOnlyMultipliersTemplate()
		{
			if (characterTemplate != null)
			{
				characterTemplate.SetActive(false);
			}
			if (spriteTemplate != null)
			{
				spriteTemplate.SetActive(false);
			}
			if (eventTemplate != null)
			{
				eventTemplate.SetActive(false);
			}
			if (prizeboxTemplate != null)
			{
				prizeboxTemplate.SetActive(false);
			}
			if (multiplierTemplate != null)
			{
				multiplierTemplate.SetActive(true);
			}
			if (comboTemplate != null)
			{
				comboTemplate.SetActive(false);
			}
			okButton.gameObject.GetComponentsInChildren<HLLocalisedString>(true)[0].StringID = LanguageStringIdentifier.ACTION_OK;
		}

		private void EnableOnlyComboTemplate()
		{
			if (characterTemplate != null)
			{
				characterTemplate.SetActive(false);
			}
			if (spriteTemplate != null)
			{
				spriteTemplate.SetActive(false);
			}
			if (eventTemplate != null)
			{
				eventTemplate.SetActive(false);
			}
			if (prizeboxTemplate != null)
			{
				prizeboxTemplate.SetActive(false);
			}
			if (multiplierTemplate != null)
			{
				multiplierTemplate.SetActive(false);
			}
			if (comboTemplate != null)
			{
				comboTemplate.SetActive(true);
			}
			okButton.gameObject.GetComponentsInChildren<HLLocalisedString>(true)[0].StringID = LanguageStringIdentifier.ACTION_OK;
		}

		public void OnEnable()
		{
			SetInterstitialData(MonoSingleton<ProgressLadderManager>.Instance.DeQueueInterstitialInfo());
		}

		public void OnClosed()
		{
			if (m_currentInfo.type == InterstitialRewardType.MultiplierUpgrade || (m_currentInfo.type == InterstitialRewardType.Combo && m_currentInfo.multiplierText != string.Empty))
			{
				MenuSystem.Instance.MoveToPageWithData(MenuPageIdentifier.multiplierup, false, PlayerState.Instance.ProgressLadderAnimatedXPAmount);
			}
		}
	}
}
