using System.Collections.Generic;
using UnityEngine;

namespace SonicDash.AgeRangeLimit
{
	public class AgeLimitFeatureRestriction : MonoBehaviour
	{
		public List<FeatureRestriction> m_featureRestrictionOverrideList;

		public bool IsFeatureControlled(FeatureAgeRangeGated feature)
		{
			if (feature == FeatureAgeRangeGated.None)
			{
				return false;
			}
			if (m_featureRestrictionOverrideList == null)
			{
				return false;
			}
			int i = 0;
			for (int count = m_featureRestrictionOverrideList.Count; i < count; i++)
			{
				FeatureAgeRangeGated feature2 = m_featureRestrictionOverrideList[i].m_feature;
				if (feature2 != FeatureAgeRangeGated.None && feature2 == feature)
				{
					return m_featureRestrictionOverrideList[i].m_enableRestriction;
				}
			}
			return false;
		}

		public bool IsFeatureBlocked(FeatureAgeRangeGated feature)
		{
			if (feature == FeatureAgeRangeGated.None)
			{
				return true;
			}
			if (m_featureRestrictionOverrideList == null)
			{
				return true;
			}
			int i = 0;
			for (int count = m_featureRestrictionOverrideList.Count; i < count; i++)
			{
				FeatureRestriction featureRestriction = m_featureRestrictionOverrideList[i];
				FeatureAgeRangeGated feature2 = featureRestriction.m_feature;
				if (feature2 != FeatureAgeRangeGated.None && feature2 == feature)
				{
					if (!IsPlayersAgeRestricted())
					{
						return false;
					}
					return m_featureRestrictionOverrideList[i].m_defaultBlockValue;
				}
			}
			return true;
		}

		private bool IsPlayersAgeRestricted()
		{
			return MonoSingleton<DashLegalPlugin>.Instance.RestrictedMode;
		}
	}
}
