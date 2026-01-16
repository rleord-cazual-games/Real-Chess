using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.FTUE;
using SonicDash.Inventory;
using SonicDash.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class CharacterSelectPage : MenuPage
	{
		public enum SelectMode
		{
			CharacterLeft = 0,
			CharacterCentre = 1,
			CharacterRight = 2
		}

		private static SelectMode s_screenSelectMode = SelectMode.CharacterCentre;

		public static SelectMode s_lastScreenSelectMode = SelectMode.CharacterCentre;

		[DefaultPropertyValue("Name")]
		public string m_characterName = string.Empty;

		[DefaultPropertyValue("Core Ability")]
		public string m_coreAbilityName = string.Empty;

		[DefaultPropertyValue("Score Multiplier")]
		public string m_characterUpgradableAbilityName = string.Empty;

		[DefaultPropertyValue("Score")]
		public string m_characterUpgradableAbilityNameShort = string.Empty;

		[DefaultPropertyValue("x1")]
		public string m_characterUpgradableAbilityValue = string.Empty;

		[DefaultPropertyValue("X")]
		public string m_characterUpgradableAbilityValuePrefix = string.Empty;

		[DefaultPropertyValue("Next Level...")]
		public string m_characterNextLevelBenefit = string.Empty;

		[DefaultPropertyValue("Sub Ability 01")]
		public string m_characterBonusAbility1Name = string.Empty;

		[DefaultPropertyValue("Sub Ability 02")]
		public string m_characterBonusAbility2Name = string.Empty;

		[DefaultPropertyValue("1000")]
		public string m_characterPurchaseCost = string.Empty;

		[DefaultPropertyValue("Name")]
		public string m_spriteName = string.Empty;

		[DefaultPropertyValue("Score Multiplier")]
		public string m_spriteUpgradableAbilityName = string.Empty;

		[DefaultPropertyValue("x1")]
		public string m_spriteUpgradableAbilityValue = string.Empty;

		[DefaultPropertyValue("1000")]
		public string m_spriteNextUpgradeCost = string.Empty;

		[SerializeField]
		private PropertyReference[] m_abilityLevelDisplay = new PropertyReference[5];

		[SerializeField]
		private PropertyReference m_purchaseCharacterInteraction;

		[SerializeField]
		private PropertyReference m_purchaseCharacterButton;

		[SerializeField]
		private PropertyReference m_purchaseCharacterCost;

		[SerializeField]
		private PropertyReference m_abilityUpgradeButton;

		[SerializeField]
		private Button m_abilityUpgradeInteractive;

		[SerializeField]
		private PropertyReference m_abilityUpgradeCost;

		[SerializeField]
		private PropertyReference m_abilityEvolveButton;

		[SerializeField]
		private UnityEvent m_onShowCharacter;

		[SerializeField]
		private Button m_showRunnersButton;

		[SerializeField]
		private Button m_infoButtonInteraction;

		[SerializeField]
		public UnityEvent m_onFilledSlotSelected;

		[SerializeField]
		public UnityEvent m_onEmptySlotSelected;

		[SerializeField]
		private PropertyReference SubAbility1ColourProperty;

		[SerializeField]
		private Color SubAbility1LockedColour = new Color(1f, 1f, 1f, 1f);

		[SerializeField]
		private Color SubAbility1UnLockedColour = new Color(1f, 1f, 1f, 1f);

		[SerializeField]
		private PropertyReference SubAbility2ColourProperty;

		[SerializeField]
		private Color SubAbility2LockedColour = new Color(1f, 1f, 1f, 1f);

		[SerializeField]
		private Color SubAbility2UnLockedColour = new Color(1f, 1f, 1f, 1f);

		[SerializeField]
		private Color m_charBorderColourUnselected = Color.white;

		[SerializeField]
		private Color m_charBorderColourInTeam = Color.white;

		private CharacterDefines.Type[] m_characterSlots = new CharacterDefines.Type[3];

		private CharacterDefines.Type[] m_characterSlotAtStart = new CharacterDefines.Type[3];

		private List<CharacterSlotSpecificContent> m_characterSlotSpecificContent = new List<CharacterSlotSpecificContent>();

		private int m_currentCharacterSlot;

		public static CharacterSelectPage Instance { get; private set; }

		public int SelectedCharacterLevel
		{
			get
			{
				return MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableLevel(CurrentlySelectedCharacter);
			}
			private set
			{
			}
		}

		public static SelectMode ScreenSelectMode
		{
			get
			{
				return s_screenSelectMode;
			}
			set
			{
				s_screenSelectMode = value;
			}
		}

		private CharacterDefines.Type CurrentlySelectedCharacter
		{
			get
			{
				return m_characterSlots[m_currentCharacterSlot];
			}
		}

		public void UpdateCharacterSelected()
		{
			MonoSingleton<CharacterSelectedInfo>.Instance.SelectedCharacter(CurrentlySelectedCharacter);
		}

		public void GetEvolvePoint(ref int evolvePoint)
		{
			if (MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableLevel(CurrentlySelectedCharacter) - 1 == MonoSingleton<CharacterAbilityLevels>.Instance.firstAbilityLockedLevel)
			{
				evolvePoint = 1;
			}
			else if (MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableLevel(CurrentlySelectedCharacter) - 1 == MonoSingleton<CharacterAbilityLevels>.Instance.secondAbilityLockedLevel)
			{
				evolvePoint = 2;
			}
		}

		public bool InTeam(CharacterDefines.Type character, ref int characterSlot)
		{
			for (int i = 0; i < m_characterSlots.Length; i++)
			{
				if (m_characterSlots[i] == character)
				{
					characterSlot = i;
					return true;
				}
			}
			return false;
		}

		public void PurchaseCharacter()
		{
			TeamSwapInformation.UpdateTeam(m_currentCharacterSlot, CurrentlySelectedCharacter);
			TeamSwapInformation.SelectedSlot(m_currentCharacterSlot);
			MonoSingleton<CharacterUnLocks>.Instance.PurchaseCharacter(CurrentlySelectedCharacter, false);
		}

		public void UnpurchasedCharacter()
		{
			for (int i = 0; i < m_characterSlots.Length; i++)
			{
				if (!MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(m_characterSlots[i]))
				{
					MonoSingleton<CharacterUnLocks>.Instance.UnpurchasedCharacter(m_characterSlots[i]);
					break;
				}
			}
		}

		public void UpdatePurchaseState(CharacterDefines.Type character)
		{
			Carousel componentInChildren = GetComponentInChildren<Carousel>();
			if (componentInChildren != null)
			{
				componentInChildren.UpdatePurchaseStatus();
				componentInChildren.UpdateLockedStatus();
			}
			UpdateCharacterSlots(character);
			RefreshUpgradeAbilityButton();
			DialogConfirmedPurchase.DisplayProperties props = new DialogConfirmedPurchase.DisplayProperties();
			props.m_characterSpriteLabelID = CharacterDefines.GetLocalisedName(character);
			props.m_character = character;
			DialogConfirmedPurchaseHelper.GetCharacterAbilityStrings(character, ref props);
			DialogConfirmedPurchaseHelper.OpenDialogConfirmedPurchase(props);
		}

		private bool GetEmptySlot(ref int emptySlot)
		{
			for (int i = 0; i < m_characterSlots.Length; i++)
			{
				if (m_characterSlots[i] == CharacterDefines.Type.None)
				{
					emptySlot = i;
					return true;
				}
			}
			return false;
		}

		private void UpdateCharacterSlots(CharacterDefines.Type character)
		{
			int characterSlot = -1;
			if (!InTeam(character, ref characterSlot))
			{
				for (int i = 0; i < 3; i++)
				{
					if (i != m_currentCharacterSlot && m_characterSlots[i] == CharacterDefines.Type.None)
					{
						m_characterSlots[i] = CurrentlySelectedCharacter;
						break;
					}
				}
				m_characterSlots[m_currentCharacterSlot] = character;
				OnTeamChanged();
			}
			else if (characterSlot >= 0 && characterSlot != m_currentCharacterSlot)
			{
				CharacterDefines.Type currentlySelectedCharacter = CurrentlySelectedCharacter;
				if (currentlySelectedCharacter != CharacterDefines.Type.None)
				{
					m_characterSlots[m_currentCharacterSlot] = m_characterSlots[characterSlot];
					m_characterSlots[characterSlot] = currentlySelectedCharacter;
					OnTeamChanged();
				}
			}
		}

		public void AddToCurrentSlot(CharacterDefines.Type character)
		{
			UpdateCharacterSlots(character);
			Carousel componentInChildren = GetComponentInChildren<Carousel>();
			componentInChildren.UpdatePurchaseStatus();
			componentInChildren.UpdateLockedStatus();
			UpdateSlotInformation();
		}

		public void CurrentCharacterSlotChanged(int slot)
		{
			if (slot != m_currentCharacterSlot)
			{
				m_currentCharacterSlot = slot;
				s_screenSelectMode = (SelectMode)m_currentCharacterSlot;
				Carousel componentInChildren = GetComponentInChildren<Carousel>();
				if (componentInChildren != null)
				{
					componentInChildren.OnCharacterSlotChanged(MonoSingleton<Team>.Instance.GetCharacterType(m_currentCharacterSlot));
				}
				ShowAbilityLevel();
				RefreshUpgradeAbilityButton();
				UpdateBannerGradients();
				UpdateSlotInformation();
				TeamSwapInformation.SelectedSlot(slot);
				TeamSwapInformation.UpdateTeam(slot, CurrentlySelectedCharacter);
				BroadcastMessage("OnCharacterChange", SendMessageOptions.DontRequireReceiver);
				UpdateCharacterSelected();
			}
		}

		private void UpdateSlotInformation()
		{
			if (CurrentlySelectedCharacter == CharacterDefines.Type.None)
			{
				m_onEmptySlotSelected.Invoke();
			}
			else
			{
				m_onFilledSlotSelected.Invoke();
			}
		}

		public CharacterDefines.Type GetCharacterInSlot(int slot)
		{
			return m_characterSlots[slot];
		}

		public void UpgradeConfirmed()
		{
			OnTeamChanged();
		}

		public void SaveTeamFromDoneButton()
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("SaveTeamFromDoneButton"))
			{
				SaveTeam(writer);
			}
		}

		public void SaveTeam(PlayerStateWriter writer = null)
		{
			m_characterSlots.CopyTo(m_characterSlotAtStart, 0);
			if (writer == null)
			{
				using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("SaveCharacterSlots"))
				{
					playerStateWriter.PlayerState.SetCharacterSlots(m_characterSlots);
					return;
				}
			}
			writer.PlayerState.SetCharacterSlots(m_characterSlots);
		}

		public void UpgradeAbilityLevel()
		{
			if (MonoSingleton<CharacterAbilityLevels>.Instance != null)
			{
				TeamSwapInformation.UpdateTeam(m_currentCharacterSlot, CurrentlySelectedCharacter);
				TeamSwapInformation.SelectedSlot(m_currentCharacterSlot);
				MonoSingleton<CharacterAbilityLevels>.Instance.UpgradeAbility(CurrentlySelectedCharacter, CurrentlySelectedCharacter, UpgradeConfirmed);
			}
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (m_characterSlotSpecificContent.Count == 0)
			{
				m_characterSlotSpecificContent.AddRange(GetComponentsInChildren<CharacterSlotSpecificContent>(true));
				m_characterSlotSpecificContent.Sort((CharacterSlotSpecificContent c1, CharacterSlotSpecificContent c2) => c1.Slot.CompareTo(c2.Slot));
			}
			MonoSingleton<CharacterLoader>.Instance.SetupDefault();
			for (int num = 0; num < 3; num++)
			{
				m_characterSlots[num] = (CharacterDefines.Type)PlayerState.Instance.CharacterSlots[num];
			}
			m_onShowCharacter.Invoke();
			CurrentCharacterSlotChanged((int)s_screenSelectMode);
			Carousel componentInChildren = GetComponentInChildren<Carousel>();
			if (componentInChildren != null)
			{
				componentInChildren.UpdatePurchaseStatus();
				componentInChildren.UpdateLockedStatus();
			}
			OnTeamChanged();
		}

		public override void Hide()
		{
			base.Hide();
			SaveTeamFromDoneButton();
		}

		public void ShowAbilityLevel()
		{
			int upgradableLevel = MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableLevel(CurrentlySelectedCharacter);
			int num = (upgradableLevel + 1) % 5;
			int numUpgradeLevels = MonoSingleton<CharacterAbilityLevels>.Instance.GetNumUpgradeLevels(CurrentlySelectedCharacter);
			if (upgradableLevel >= numUpgradeLevels - 1)
			{
				num = ((numUpgradeLevels != 0) ? 5 : 0);
			}
			for (int i = 0; i < 5; i++)
			{
				bool flag = i < num;
				if (m_abilityLevelDisplay[i] != null)
				{
					m_abilityLevelDisplay[i].Set(flag);
				}
			}
			if (upgradableLevel >= 6)
			{
				SubAbility1ColourProperty.Set(SubAbility1UnLockedColour);
			}
			else
			{
				SubAbility1ColourProperty.Set(SubAbility1LockedColour);
			}
			if (upgradableLevel >= 11)
			{
				SubAbility2ColourProperty.Set(SubAbility2UnLockedColour);
			}
			else
			{
				SubAbility2ColourProperty.Set(SubAbility2LockedColour);
			}
		}

		public void RefreshUpgradeAbilityButton()
		{
			CharacterDefines.Type currentlySelectedCharacter = CurrentlySelectedCharacter;
			PropertyReference abilityUpgradeButton = m_abilityUpgradeButton;
			PropertyReference abilityEvolveButton = m_abilityEvolveButton;
			PropertyReference abilityUpgradeCost = m_abilityUpgradeCost;
			Button abilityUpgradeInteractive = m_abilityUpgradeInteractive;
			if (!MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(currentlySelectedCharacter))
			{
				abilityUpgradeButton.Set(false);
				m_abilityEvolveButton.Set(false);
				m_purchaseCharacterInteraction.Set(true);
				m_purchaseCharacterButton.Set(true);
				ProductPriceHelper component = m_purchaseCharacterCost.target.transform.parent.gameObject.GetComponent<ProductPriceHelper>();
				component.ProductID = CharacterDefines.GetProductName(currentlySelectedCharacter);
				component.RefreshFields();
			}
			else
			{
				m_purchaseCharacterButton.Set(false);
				m_purchaseCharacterInteraction.Set(false);
				if (MonoSingleton<CharacterAbilityLevels>.Instance.CanUpgrade(currentlySelectedCharacter))
				{
					abilityUpgradeButton.Set(true);
					abilityUpgradeInteractive.interactable = true;
					abilityUpgradeCost.target.gameObject.SetActive(true);
					ProductPriceHelper component2 = abilityUpgradeCost.target.transform.parent.gameObject.GetComponent<ProductPriceHelper>();
					component2.RefreshFields();
				}
				else
				{
					abilityUpgradeButton.Set(false);
					abilityUpgradeInteractive.interactable = false;
					abilityUpgradeCost.target.gameObject.SetActive(false);
				}
				FTUEUIComponent component3 = abilityUpgradeInteractive.gameObject.GetComponent<FTUEUIComponent>();
				if (component3 != null)
				{
					component3.UpdateActivation();
				}
				abilityEvolveButton.Set(false);
			}
			if (m_infoButtonInteraction != null)
			{
				m_infoButtonInteraction.interactable = currentlySelectedCharacter != CharacterDefines.Type.None;
				FTUEUIComponent component4 = m_infoButtonInteraction.gameObject.GetComponent<FTUEUIComponent>();
				if (component4 != null)
				{
					component4.UpdateActivation();
				}
			}
			if ((bool)MonoSingleton<CharacterAbilityLevels>.Instance)
			{
				m_characterName = HLLanguage.Strings.GetString(CharacterDefines.GetLocalisedName(currentlySelectedCharacter));
				if (!MonoSingleton<CharacterAbilityLevels>.Instance.GetSignatureAbilityName(currentlySelectedCharacter, ref m_coreAbilityName))
				{
					m_coreAbilityName = string.Empty;
				}
				MonoSingleton<CharacterAbilityLevels>.Instance.GetScoreMultiplierPercentage(currentlySelectedCharacter, ref m_characterUpgradableAbilityName);
				MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableMultiplierNameShort(currentlySelectedCharacter, ref m_characterUpgradableAbilityNameShort);
				MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableMultiplierValue(currentlySelectedCharacter, ref m_characterUpgradableAbilityValue);
				MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableMultiplierValuePrefix(currentlySelectedCharacter, ref m_characterUpgradableAbilityValuePrefix);
				string characterNextLevelBenefit = string.Empty;
				if (MonoSingleton<CharacterAbilityLevels>.Instance.CanUpgrade(currentlySelectedCharacter))
				{
					string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.SCORE_MULTIPLIER_NEXT_PERCENTAGE);
					float number = 0f;
					MonoSingleton<CharacterAbilityLevels>.Instance.GetNextUpgradableMultiplierValue(currentlySelectedCharacter, ref number);
					number = (number - 1f) * 100f;
					characterNextLevelBenefit = string.Format(format, (int)(number + 0.5f));
				}
				m_characterNextLevelBenefit = characterNextLevelBenefit;
				m_characterPurchaseCost = MonoSingleton<CharacterUnLocks>.Instance.GetCharacterCost(currentlySelectedCharacter).ToString();
			}
		}

		public void OnShowRunnersButtonClicked()
		{
			s_lastScreenSelectMode = s_screenSelectMode;
			s_screenSelectMode = (SelectMode)m_currentCharacterSlot;
		}

		public bool AnySelectedCharacterIsLocked()
		{
			for (int i = 0; i < m_characterSlots.Length; i++)
			{
				if (!MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(m_characterSlots[i]))
				{
					return true;
				}
			}
			return false;
		}

		public void DialogGeneralInformationConfirm()
		{
			m_characterSlotAtStart.CopyTo(m_characterSlots, 0);
			OnTeamChanged();
			OpenPreviousMenuPage openPreviousMenuPage = Object.FindObjectOfType<OpenPreviousMenuPage>();
			if (openPreviousMenuPage != null)
			{
				openPreviousMenuPage.OpenPage();
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Instance = this;
			m_currentCharacterSlot = 1;
			if (m_showRunnersButton != null)
			{
				m_showRunnersButton.onClick.AddListener(OnShowRunnersButtonClicked);
			}
		}

		private void OnTeamChanged()
		{
			foreach (CharacterSlotSpecificContent item in m_characterSlotSpecificContent)
			{
				item.Refresh();
			}
			TeamSwapInformation.UpdateTeam(0, GetCharacterInSlot(0));
			TeamSwapInformation.UpdateTeam(1, GetCharacterInSlot(1));
			TeamSwapInformation.UpdateTeam(2, GetCharacterInSlot(2));
			TeamSwapInformation.SelectedSlot(m_currentCharacterSlot);
			ShowAbilityLevel();
			RefreshUpgradeAbilityButton();
			UpdateBannerGradients();
			UpdateCarouselBorders();
			UpdateCharacterSelected();
			BroadcastMessage("OnCharacterChange", SendMessageOptions.DontRequireReceiver);
		}

		private void UpdateBannerGradients()
		{
			if (!(this == null))
			{
				TeamColouriserGradient[] componentsInChildren = GetComponentsInChildren<TeamColouriserGradient>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].Colourise(CurrentlySelectedCharacter);
				}
			}
		}

		private void UpdateCarouselBorders()
		{
			Carousel componentInChildren = GetComponentInChildren<Carousel>();
			if (!(componentInChildren != null))
			{
				return;
			}
			for (int i = 0; i < componentInChildren.NumElements; i++)
			{
				GameObject element = componentInChildren.GetElement(i);
				Button componentInChildren2 = element.GetComponentInChildren<Button>();
				CharacterSelectionButton componentInChildren3 = element.GetComponentInChildren<CharacterSelectionButton>();
				bool flag = false;
				if ((bool)componentInChildren3)
				{
					CharacterDefines.Type[] characterSlots = m_characterSlots;
					foreach (CharacterDefines.Type type in characterSlots)
					{
						if (type == componentInChildren3.GetCharacter())
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						componentInChildren3.OnTeamAdded();
					}
					else
					{
						componentInChildren3.OnTeamRemoved();
					}
				}
				if ((bool)componentInChildren2)
				{
					ColorBlock colors = componentInChildren2.colors;
					colors.normalColor = ((!flag) ? m_charBorderColourUnselected : m_charBorderColourInTeam);
					componentInChildren2.colors = colors;
				}
			}
		}
	}
}
