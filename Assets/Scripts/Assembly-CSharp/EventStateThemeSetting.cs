using System;
using UnityEngine;

[Serializable]
public class EventStateThemeSetting
{
	public bool m_banner_prizeImageActive = true;

	public bool m_banner_typeImageActive = true;

	public bool m_banner_specialImageActive = true;

	public Sprite m_banner_specialImage;

	public Color m_banner_background_StartColour = Color.black;

	public Color m_banner_background_EndColour = Color.black;

	public Color m_banner_typeColour = Color.white;

	public Color m_banner_startColour = Color.blue;

	public Color m_banner_endColour = Color.blue;

	public Color m_banner_insetColour = Color.cyan;

	public Color m_banner_textColour = Color.white;

	public Color m_banner_textEffectColour = Color.black;

	public Color m_banner_textSecondaryColour = Color.white;

	public Color m_banner_textTertiaryColour = Color.green;

	public bool m_page_prizeImageActive = true;

	public bool m_page_specialImageActive = true;

	public bool m_page_backgroundImageActive = true;

	public bool m_page_backgroundPrefabActive = true;

	public GameObject m_page_backgroundPrefab;

	public Sprite m_page_backgroundImage;

	public float m_page_specialImageScale = 1f;

	public Color m_page_background_startColour = Color.blue;

	public Color m_page_background_endColour = Color.blue;

	public Color m_page_header_StartColour = Color.blue;

	public Color m_page_header_EndColour = Color.blue;

	public Color m_page_progressMarkerComplete_TextColour = Color.blue;

	public Color m_page_progressMarker_StartColour = Color.blue;

	public Color m_page_progressMarker_EndColour = Color.blue;

	public Color m_page_progressMarkerComplete_StartColour = Color.blue;

	public Color m_page_progressMarkerComplete_EndColour = Color.blue;

	public Color m_page_progressMarkerOutline_StartColour = Color.blue;

	public Color m_page_progressMarkerOutline_EndColour = Color.blue;
}
