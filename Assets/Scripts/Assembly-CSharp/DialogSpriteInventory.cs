using Hardlight.Localisation;
using SonicDash.UI;
using UnityEngine;
using UnityEngine.Events;

public class DialogSpriteInventory : MonoBehaviour
{
	public delegate void ConfirmOperation();

	public enum Mode
	{
		SlotConfirmation = 0,
		RowConfirmation = 1,
		SpriteConfirmation = 2
	}

	public class DisplayProperties
	{
		public ConfirmOperation m_confirmationCallback;

		public Mode m_displayMode;

		public int m_price;

		public Sprite m_image;

		public int m_level;

		public int m_row;

		public string m_name;

		public string m_ability;

		public int m_salePrice;
	}

	public UnityEvent m_OnEnableSpriteConfirm;

	public UnityEvent m_OnEnableSlotConfirm;

	public UnityEvent m_OnEnableRowConfirm;

	public PropertyReference m_spriteConfirmationLabel;

	public PropertyReference m_spriteImage;

	public PropertyReference m_spriteLevelContent;

	public PropertyReference m_spriteOneUseContent;

	public PropertyReference m_spriteLevel;

	public PropertyReference m_spriteName;

	public PropertyReference m_spriteAbility;

	public PropertyReference m_spriteSalePrice;

	private ConfirmOperation m_confirmCallback;

	private Mode m_displayMode;

	private int m_price;

	private Sprite m_image;

	private int m_level;

	private string m_name = "Sprite Name";

	private string m_ability = "Sprite Ability";

	private int m_salePrice;

	public int m_row { get; private set; }

	public DisplayProperties Properties
	{
		set
		{
			m_confirmCallback = value.m_confirmationCallback;
			m_displayMode = value.m_displayMode;
			m_price = value.m_price;
			m_image = value.m_image;
			m_level = value.m_level;
			m_row = value.m_row;
			m_name = value.m_name;
			m_ability = value.m_ability;
			m_salePrice = value.m_salePrice;
			UpdateDisplayMode();
		}
	}

	public void OnConfirmed()
	{
		m_confirmCallback();
	}

	private void OnShow(object settings)
	{
		DisplayProperties properties = (DisplayProperties)settings;
		Properties = properties;
	}

	private void UpdateDisplayMode()
	{
		if (m_displayMode == Mode.SlotConfirmation)
		{
			m_OnEnableSlotConfirm.Invoke();
		}
		else if (m_displayMode == Mode.RowConfirmation)
		{
			m_OnEnableRowConfirm.Invoke();
		}
		else
		{
			m_OnEnableSpriteConfirm.Invoke();
		}
		if (m_spriteConfirmationLabel != null)
		{
			HLLocalisedString component = m_spriteConfirmationLabel.target.gameObject.GetComponent<HLLocalisedString>();
			component.FormatStringOnStart(m_price);
		}
		m_spriteImage.Set(m_image);
		if (m_level == 0)
		{
			m_spriteLevelContent.Set(false);
			if (m_spriteOneUseContent != null)
			{
				m_spriteOneUseContent.Set(true);
			}
		}
		else
		{
			m_spriteLevelContent.Set(true);
			m_spriteLevel.Set(m_level);
			if (m_spriteOneUseContent != null)
			{
				m_spriteOneUseContent.Set(false);
			}
		}
		m_spriteName.Set(m_name);
		m_spriteAbility.Set(m_ability);
		m_spriteSalePrice.Set(m_salePrice);
	}
}
