using System;
using System.Collections.Generic;
using Hardlight.UI;
using SonicDash.Progress;
using UnityEngine;
using UnityEngine.UI;

public class ProgressLadderTextStyle : MonoBehaviour
{
	[Serializable]
	public class FontSettings
	{
		public string name = string.Empty;

		public ProgressLadderDisplayItem.ElementState state = ProgressLadderDisplayItem.ElementState.NotStarted;

		public bool allowBorder = true;

		public bool forcedBlack;
	}

	[SerializeField]
	private Text m_text;

	[SerializeField]
	private BetterOutline m_outline;

	[SerializeField]
	private Shadow m_shadow;

	[SerializeField]
	private List<FontSettings> fontSettingsList;

	[NonSerialized]
	public List<ProgressLadderMasterColours.ProgressLadderTextColoursListElement> m_colours;

	[NonSerialized]
	public ProgressLadderMasterColours m_masterColours;

	private void Start()
	{
		if (m_text == null)
		{
			m_text = GetComponent<Text>();
		}
		if (m_outline == null)
		{
			m_outline = GetComponent<BetterOutline>();
		}
		if (m_shadow == null)
		{
			m_shadow = GetComponent<Shadow>();
		}
	}

	public void UpdateFontSettings(ProgressLadderDisplayItem.ElementState state)
	{
		FontSettings fontSettingsForState = GetFontSettingsForState(state);
		if (m_masterColours == null)
		{
			m_masterColours = MonoSingleton<ProgressLadderManager>.Instance.GetMasterColours();
			m_colours = m_masterColours.GeDefaultTextColours();
		}
		if (!(m_text != null) || fontSettingsForState == null)
		{
			return;
		}
		if (fontSettingsForState.forcedBlack)
		{
			m_text.color = Color.black;
		}
		else
		{
			ProgressLadderMasterColours.ProgressLadderTextColoursListElement progressLadderTextColoursListElement = null;
			for (int i = 0; i < m_colours.Count; i++)
			{
				if (m_colours[i].state == state)
				{
					progressLadderTextColoursListElement = m_colours[i];
					break;
				}
			}
			m_text.color = progressLadderTextColoursListElement.colours.m_TextColour;
		}
		if (m_outline != null)
		{
			m_outline.enabled = fontSettingsForState.allowBorder;
		}
		if (m_shadow != null)
		{
			m_shadow.enabled = fontSettingsForState.allowBorder;
		}
	}

	private FontSettings GetFontSettingsForState(ProgressLadderDisplayItem.ElementState state)
	{
		if (fontSettingsList != null)
		{
			for (int i = 0; i < fontSettingsList.Count; i++)
			{
				if (state == fontSettingsList[i].state)
				{
					return fontSettingsList[i];
				}
			}
		}
		return null;
	}
}
