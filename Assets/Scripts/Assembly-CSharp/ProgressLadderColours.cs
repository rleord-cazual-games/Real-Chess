using System;
using System.Collections.Generic;
using Hardlight.UI;
using SonicDash.Player.Components;
using SonicDash.Progress;
using UnityEngine;
using UnityEngine.UI;

public class ProgressLadderColours : MonoBehaviour
{
	[SerializeField]
	private Image m_cornerEdgeSprite;

	[SerializeField]
	private Image m_cornerInnerSprite;

	[SerializeField]
	private Image m_cornerFillSprite;

	[SerializeField]
	private Hardlight.UI.Gradient m_cornerFillShadowGradient;

	[SerializeField]
	private Hardlight.UI.Gradient m_backgroundGradient;

	[SerializeField]
	private Image m_backgroundSprite;

	[SerializeField]
	private Image m_BorderTopSprite;

	[SerializeField]
	private Image m_BorderBottomSprite;

	[NonSerialized]
	public List<ProgressLadderMasterColours.ProgressLadderPanelColoursListElement> m_colours;

	[NonSerialized]
	public ProgressLadderMasterColours m_masterColours;

	public void SetDefaultColours()
	{
		if (m_masterColours == null)
		{
			m_masterColours = MonoSingleton<ProgressLadderManager>.Instance.GetMasterColours();
		}
		m_colours = m_masterColours.GetDefaultPanelColours();
	}

	public void SetColoursFromCharacter(TeamSwapCharacterInformation characterInfo)
	{
		m_colours = characterInfo.m_progressLaddderPanelColours;
	}

	public void SetColoursFromFeature(UnlockableFeature featureInfo)
	{
		if (m_masterColours == null)
		{
			m_masterColours = MonoSingleton<ProgressLadderManager>.Instance.GetMasterColours();
		}
		m_colours = m_masterColours.GetDefaultPanelColours();
		for (int i = 0; i < m_colours.Count; i++)
		{
			switch (m_colours[i].state)
			{
			case ProgressLadderDisplayItem.ElementState.NotStarted:
				m_colours[i].colours.m_keyImageTint = featureInfo.m_keyImageSilhouetteTint;
				break;
			case ProgressLadderDisplayItem.ElementState.Complete:
			case ProgressLadderDisplayItem.ElementState.Active:
				m_colours[i].colours.m_keyImageTint = Color.white;
				break;
			}
		}
	}

	public void SetColourMode(ProgressLadderDisplayItem.ElementState state, Image characterSprite, Image featureSprite)
	{
		ProgressLadderMasterColours.ProgressLadderPanelColoursListElement progressLadderPanelColoursListElement = null;
		for (int i = 0; i < m_colours.Count; i++)
		{
			if (m_colours[i].state == state)
			{
				progressLadderPanelColoursListElement = m_colours[i];
				break;
			}
		}
		if (progressLadderPanelColoursListElement != null)
		{
			if ((bool)m_cornerEdgeSprite)
			{
				m_cornerEdgeSprite.color = progressLadderPanelColoursListElement.colours.m_cornerEdgeColour;
			}
			if ((bool)m_cornerInnerSprite)
			{
				m_cornerInnerSprite.color = progressLadderPanelColoursListElement.colours.m_cornerInnerColour;
			}
			if ((bool)m_cornerFillSprite)
			{
				m_cornerFillSprite.color = progressLadderPanelColoursListElement.colours.m_cornerInnerColour;
			}
			if ((bool)m_cornerFillShadowGradient)
			{
				m_cornerFillShadowGradient.StartColour = progressLadderPanelColoursListElement.colours.m_cornerEdgeColour;
			}
			if ((bool)m_cornerFillShadowGradient)
			{
				m_cornerFillShadowGradient.EndColour = progressLadderPanelColoursListElement.colours.m_cornerInnerColour;
			}
			if ((bool)m_backgroundGradient)
			{
				m_backgroundGradient.StartColour = progressLadderPanelColoursListElement.colours.m_backgroundFadeStart;
			}
			if ((bool)m_backgroundGradient)
			{
				m_backgroundGradient.EndColour = progressLadderPanelColoursListElement.colours.m_backgroundFadeEnd;
			}
			if ((bool)m_backgroundSprite)
			{
				m_backgroundSprite.sprite = progressLadderPanelColoursListElement.colours.m_backgroundTexture;
			}
			if ((bool)m_BorderTopSprite)
			{
				m_BorderTopSprite.color = progressLadderPanelColoursListElement.colours.m_borderColour;
			}
			if ((bool)m_BorderBottomSprite)
			{
				m_BorderBottomSprite.color = progressLadderPanelColoursListElement.colours.m_borderColour;
			}
			if ((bool)characterSprite)
			{
				characterSprite.color = progressLadderPanelColoursListElement.colours.m_keyImageTint;
				characterSprite.material = progressLadderPanelColoursListElement.colours.m_keyImageShader;
			}
			if ((bool)featureSprite)
			{
				featureSprite.color = progressLadderPanelColoursListElement.colours.m_keyImageTint;
				featureSprite.material = progressLadderPanelColoursListElement.colours.m_keyImageShader;
			}
		}
	}
}
