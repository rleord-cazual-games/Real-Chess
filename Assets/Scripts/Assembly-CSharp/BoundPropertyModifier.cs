using SonicDash.Constants;
using SonicDash.Player.Components;
using SonicDash.UI.Content;
using UnityEngine;

public abstract class BoundPropertyModifier : MonoBehaviour
{
	protected int m_slot = -1;

	protected TeamSwapCharacterInformation m_characterInfo;

	public int Slot
	{
		get
		{
			return m_slot;
		}
	}

	protected void Awake()
	{
		m_characterInfo = GetComponentInParent<TeamSwapCharacterInformation>();
		UpdateLane();
	}

	public void UpdateLane()
	{
		CharacterSlotSpecificContent componentInParent = GetComponentInParent<CharacterSlotSpecificContent>();
		if (componentInParent != null)
		{
			m_slot = componentInParent.Slot;
		}
	}

	protected void OnEnable()
	{
		if (m_characterInfo != null)
		{
			OnCharacterChange(m_characterInfo.Character);
		}
		else
		{
			OnCharacterChange();
		}
	}

	public virtual void OnCharacterChange()
	{
		UpdateLane();
		if (m_characterInfo != null)
		{
			OnCharacterChange(m_characterInfo.m_character);
			return;
		}
		CharacterDefines.Type type = CharacterDefines.Type.None;
		TeamSwapInformation componentInParent = GetComponentInParent<TeamSwapInformation>();
		if (componentInParent != null)
		{
			switch (m_slot)
			{
			case 0:
				type = componentInParent.Slot0_Character;
				break;
			case 1:
				type = componentInParent.Slot1_Character;
				break;
			case 2:
				type = componentInParent.Slot2_Character;
				break;
			default:
				type = componentInParent.Selected_Character;
				break;
			}
			OnCharacterChange(type);
		}
	}

	public abstract void OnCharacterChange(CharacterDefines.Type character);
}
