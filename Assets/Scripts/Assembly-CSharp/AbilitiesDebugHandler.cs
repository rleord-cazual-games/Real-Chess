using SonicDash;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Utils;
using UnityEngine;
using UnityEngine.UI;

public class AbilitiesDebugHandler : MonoBehaviour
{
	[SerializeField]
	private Button m_decreaseAbility;

	[SerializeField]
	private Button m_increaseAbility;

	private CharacterDefines.Type m_selectedCharacter;

	[SerializeField]
	private Button m_toggleSlot1;

	[SerializeField]
	private Button m_toggleSlot2;

	[SerializeField]
	private Text m_selectedCharacterText;

	[SerializeField]
	private Text m_UpgradableLevelText;

	[SerializeField]
	private Text m_BonusSlot1StatusText;

	[SerializeField]
	private Text m_BonusSlot2StatusText;

	[SerializeField]
	private Button m_decreaseChar;

	[SerializeField]
	private Button m_increaseChar;

	protected virtual void Awake()
	{
		m_decreaseAbility.onClick.AddListener(OnDecreaseUpgradableClicked);
		m_increaseAbility.onClick.AddListener(OnIncreaseUpgradableClicked);
		m_toggleSlot1.onClick.AddListener(OnToggleSlot1Clicked);
		m_toggleSlot2.onClick.AddListener(OnToggleSlot2Clicked);
		m_decreaseChar.onClick.AddListener(OnDecreaseCharClicked);
		m_increaseChar.onClick.AddListener(OnIncreaseCharClicked);
		m_selectedCharacter = CharacterDefines.Type.Sonic;
		RefreshTextFields();
	}

	private void OnIncreaseCharClicked()
	{
		EnumUtilities.AdjustValue(m_selectedCharacter, 1);
		RefreshTextFields();
	}

	private void OnDecreaseCharClicked()
	{
		EnumUtilities.AdjustValue(m_selectedCharacter, -1);
		if (m_selectedCharacter == CharacterDefines.Type.None)
		{
			m_selectedCharacter = (CharacterDefines.Type)(EnumUtilities.GetCount<CharacterDefines.Type>() - 1);
		}
		RefreshTextFields();
	}

	private void OnIncreaseUpgradableClicked()
	{
		if (MonoSingleton<CharacterAbilityLevels>.Instance != null)
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("Increase Upgrade"))
			{
				MonoSingleton<CharacterAbilityLevels>.Instance.UpgradableLevel_Increase(writer, m_selectedCharacter);
				RefreshTextFields();
			}
		}
	}

	private void OnDecreaseUpgradableClicked()
	{
		if (MonoSingleton<CharacterAbilityLevels>.Instance != null)
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("Decrease Upgrade"))
			{
				MonoSingleton<CharacterAbilityLevels>.Instance.UpgradableLevel_Decrease(writer, m_selectedCharacter);
				RefreshTextFields();
			}
		}
	}

	private void RefreshTextFields()
	{
		if (MonoSingleton<CharacterAbilityLevels>.Instance != null)
		{
			m_selectedCharacterText.text = m_selectedCharacter.ToString();
			m_UpgradableLevelText.text = MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableLevel(m_selectedCharacter).ToString();
			string text = "No bonus ability found";
			m_BonusSlot1StatusText.text = text;
			m_BonusSlot2StatusText.text = text;
		}
	}

	private void OnToggleSlot1Clicked()
	{
	}

	private void OnToggleSlot2Clicked()
	{
	}
}
