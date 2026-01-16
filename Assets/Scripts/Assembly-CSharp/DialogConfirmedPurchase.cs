using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Player.Components;
using SonicDash.UI.Content;
using UnityEngine;

public class DialogConfirmedPurchase : MonoBehaviour
{
	public class DisplayProperties
	{
		public LanguageStringIdentifier m_characterSpriteLabelID = LanguageStringIdentifier.NAME_SONIC;

		public LanguageStringIdentifier m_subTitleID = LanguageStringIdentifier.LABEL_UPGRADE_INFO;

		public LanguageStringIdentifier m_Ability1NameID = LanguageStringIdentifier.LABEL_UPGRADE_INFO;

		public LanguageStringIdentifier m_Ability1DescID = LanguageStringIdentifier.LABEL_UPGRADE_INFO;

		public LanguageStringIdentifier m_Ability2NameID = LanguageStringIdentifier.LABEL_UPGRADE_INFO;

		public LanguageStringIdentifier m_Ability2DescID = LanguageStringIdentifier.LABEL_UPGRADE_INFO;

		public float m_upgradeNumber = -1f;

		public bool m_evolve;

		public CharacterDefines.Type m_character;
	}

	[DefaultPropertyValue("Sub Title!")]
	[HideInInspector]
	public string m_subTitleText = string.Empty;

	[DefaultPropertyValue("Ability 1 name!")]
	[HideInInspector]
	public string m_AbilityTitle1 = string.Empty;

	[DefaultPropertyValue("Ability 1 description!")]
	[HideInInspector]
	public string m_AbilityDescription1 = string.Empty;

	[DefaultPropertyValue("Ability 2 name!")]
	[HideInInspector]
	public string m_AbilityTitle2 = string.Empty;

	[DefaultPropertyValue("Ability 2 description!")]
	[HideInInspector]
	public string m_AbilityDescription2 = string.Empty;

	private CharacterDefines.Type m_character;

	public GameObject m_title;

	public GameObject m_subTitle;

	public GameObject m_AbilityName1;

	public GameObject m_AbilityDesc1;

	public GameObject m_AbilityName2;

	public GameObject m_AbilityDesc2;

	public DisplayProperties Properties
	{
		set
		{
			if (m_title != null)
			{
				m_title.SetActive(true);
			}
			if (m_subTitle != null)
			{
				m_subTitle.SetActive(true);
			}
			if (m_AbilityName1 != null)
			{
				m_AbilityName1.SetActive(true);
			}
			if (m_AbilityDesc1 != null)
			{
				m_AbilityDesc1.SetActive(true);
			}
			if (m_AbilityName2 != null)
			{
				m_AbilityName2.SetActive(true);
			}
			if (m_AbilityDesc2 != null)
			{
				m_AbilityDesc2.SetActive(true);
			}
			string arg = HLLanguage.Strings.GetString(value.m_characterSpriteLabelID);
			if (value.m_upgradeNumber < 0f)
			{
				m_subTitleText = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_CHARACTER_JOINED_TEAM);
				m_subTitleText = string.Format(m_subTitleText, arg);
				m_AbilityTitle1 = HLLanguage.Strings.GetString(value.m_Ability1NameID);
				m_AbilityDescription1 = HLLanguage.Strings.GetString(value.m_Ability1DescID);
				m_AbilityTitle2 = HLLanguage.Strings.GetString(value.m_Ability2NameID);
				m_AbilityDescription2 = HLLanguage.Strings.GetString(value.m_Ability2DescID);
			}
			else
			{
				if (m_title != null)
				{
					m_title.SetActive(false);
				}
				if (m_AbilityName1 != null)
				{
					m_AbilityName1.SetActive(false);
				}
				if (m_AbilityName2 != null)
				{
					m_AbilityName2.SetActive(false);
				}
				float upgradeNumber = value.m_upgradeNumber;
				upgradeNumber = Mathf.Round((upgradeNumber - 1f) * 100f);
				if (!value.m_evolve)
				{
					m_subTitleText = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_ABILITY_UPGRADED);
					string arg2 = HLLanguage.Strings.GetString(value.m_Ability1NameID);
					m_subTitleText = string.Format(m_subTitleText, arg2);
				}
				else
				{
					m_subTitleText = HLLanguage.Strings.GetString(value.m_subTitleID);
				}
				m_AbilityDescription1 = HLLanguage.Strings.GetString(value.m_Ability1DescID);
				m_AbilityDescription1 = string.Format(m_AbilityDescription1, arg, upgradeNumber);
				m_AbilityDescription2 = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_CHARACTER_UPGRADE_TIP);
			}
			m_character = value.m_character;
			ShowCharacterImage();
		}
	}

	private void OnShow(object settings)
	{
		DisplayProperties properties = (DisplayProperties)settings;
		Properties = properties;
	}

	public void ShowCharacterImage()
	{
		CharacterSpecificContent component = GetComponent<CharacterSpecificContent>();
		if (component != null)
		{
			component.SetCharacter(m_character);
			component.RefreshContent();
		}
		TeamSwapCharacterInformation[] componentsInChildren = GetComponentsInChildren<TeamSwapCharacterInformation>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].UpdateCharacter(m_character);
		}
		BroadcastMessage("OnCharacterChange", m_character, SendMessageOptions.DontRequireReceiver);
	}
}
