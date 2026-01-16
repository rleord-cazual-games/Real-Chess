using System;

namespace SonicDash.AgeRangeLimit
{
	[Serializable]
	public class FeatureRestriction
	{
		public FeatureAgeRangeGated m_feature;

		public bool m_defaultBlockValue;

		public bool m_enableRestriction = true;
	}
}
