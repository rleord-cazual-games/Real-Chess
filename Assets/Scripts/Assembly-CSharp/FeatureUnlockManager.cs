using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash;
using SonicDash.FTUE;
using UnityEngine;

public class FeatureUnlockManager : MonoSingleton<FeatureUnlockManager>
{
	[SerializeField]
	private List<UnlockableFeature> m_FeatureList;

	public bool TriggerUnlockForLevel(PlayerStateWriter writer, int level)
	{
		for (int i = 0; i < m_FeatureList.Count; i++)
		{
			if (m_FeatureList[i].m_unlockLevel == level)
			{
				return MonoSingleton<FTUEManager>.Instance.ActivatePhase(writer, m_FeatureList[i].m_FTUEPhaseToTrigger);
			}
		}
		return false;
	}

	public bool GetFeatureUnlockForLevel(int level, out UnlockableFeature featureData)
	{
		for (int i = 0; i < m_FeatureList.Count; i++)
		{
			if (m_FeatureList[i].m_unlockLevel == level)
			{
				featureData = m_FeatureList[i];
				return true;
			}
		}
		featureData = null;
		return false;
	}

	public bool CheckFeatureUnlockStatus(int level)
	{
		UnlockableFeature featureData = null;
		GetFeatureUnlockForLevel(level, out featureData);
		if (featureData != null)
		{
			return CheckFeatureUnlockStatus(featureData);
		}
		return false;
	}

	public bool CheckFeatureUnlockStatus(UnlockableFeature featureData)
	{
		if (MonoSingleton<FTUEManager>.Instance.IsPhaseActive(featureData.m_FTUEPhaseToTrigger) || MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(featureData.m_FTUEPhaseToTrigger))
		{
			return true;
		}
		return false;
	}

	public bool CheckFeatureUnlockStatus(int level, LanguageStringIdentifier ID)
	{
		return level >= FeatureUnlockedLevel(ID);
	}

	public int FeatureUnlockedLevel(LanguageStringIdentifier ID)
	{
		UnlockableFeature unlockableFeature = m_FeatureList.Find((UnlockableFeature c) => c.m_localisationId == ID);
		if (unlockableFeature == null)
		{
			return int.MaxValue;
		}
		return unlockableFeature.m_unlockLevel;
	}

	public int GetFeatureUnlockLevelByName(string name)
	{
		for (int i = 0; i < m_FeatureList.Count; i++)
		{
			if (m_FeatureList[i].m_name == name)
			{
				return m_FeatureList[i].m_unlockLevel;
			}
		}
		return -1;
	}
}
