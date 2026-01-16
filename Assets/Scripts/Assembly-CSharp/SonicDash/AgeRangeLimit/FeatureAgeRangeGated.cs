using System;

namespace SonicDash.AgeRangeLimit
{
	[Flags]
	public enum FeatureAgeRangeGated
	{
		None = 0,
		InterstitialAdverts = 2,
		RewardedAdverts = 4,
		Social = 8,
		Notifications = 0x10
	}
}
