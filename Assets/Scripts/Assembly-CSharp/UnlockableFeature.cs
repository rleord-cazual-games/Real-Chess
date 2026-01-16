using System;
using Hardlight.Localisation;
using SonicDash.FTUE;
using SonicDash.UI;
using UnityEngine;

[Serializable]
public class UnlockableFeature
{
	public string m_name = string.Empty;

	public int m_unlockLevel;

	public FTUEManager.Phase m_FTUEPhaseToTrigger;

	public Sprite m_image;

	public LanguageStringIdentifier m_localisationId;

	public MenuPageIdentifier m_showMeTargetPage;

	public Color m_keyImageSilhouetteTint = Color.black;
}
