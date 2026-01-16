using System;
using System.Collections.Generic;
using SonicDash.Player.Components;
using SonicDash.Progress;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class RewardColours : MonoBehaviour
{
	[SerializeField]
	private Image m_edgeSprite;

	[SerializeField]
	private Image m_innerSprite;

	[SerializeField]
	private Image m_dropShadowSprite;

	[SerializeField]
	private Image m_prizeBoxImage;

	[NonSerialized]
	public List<ProgressLadderMasterColours.ProgressLadderRewardColoursListElement> m_colours;

	[NonSerialized]
	public ProgressLadderMasterColours m_masterColours;

	public void SetDefaultColours()
	{
		if (m_masterColours == null)
		{
			m_masterColours = MonoSingleton<ProgressLadderManager>.Instance.GetMasterColours();
		}
		m_colours = m_masterColours.GeDefaultRewardColours();
	}

	public void SetColoursFromCharacter(TeamSwapCharacterInformation characterInfo)
	{
		m_colours = characterInfo.m_progressLaddderRewardColours;
	}

	public void SetColourMode(ProgressLadderDisplayItem.ElementState state)
	{
		ProgressLadderMasterColours.ProgressLadderRewardColoursListElement progressLadderRewardColoursListElement = null;
		for (int i = 0; i < m_colours.Count; i++)
		{
			if (m_colours[i].state == state)
			{
				progressLadderRewardColoursListElement = m_colours[i];
				break;
			}
		}
		if (progressLadderRewardColoursListElement != null)
		{
			if ((bool)m_edgeSprite)
			{
				m_edgeSprite.color = progressLadderRewardColoursListElement.colours.m_edgeColour;
			}
			if ((bool)m_innerSprite)
			{
				m_innerSprite.color = progressLadderRewardColoursListElement.colours.m_innerColour;
			}
			if ((bool)m_dropShadowSprite)
			{
				m_dropShadowSprite.color = progressLadderRewardColoursListElement.colours.m_dropShadowColour;
			}
			if ((bool)m_prizeBoxImage)
			{
				m_prizeBoxImage.material = progressLadderRewardColoursListElement.colours.m_prizeBoxMaterial;
				m_prizeBoxImage.color = progressLadderRewardColoursListElement.colours.m_prizeBoxTint;
			}
		}
	}
}
