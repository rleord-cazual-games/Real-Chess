using System.Collections.Generic;
using UnityEngine;

namespace SonicDash.AgeRangeLimit
{
	public class AgeLimitManager : MonoSingleton<AgeLimitManager>
	{
		[SerializeField]
		private int m_cooldownPeriodInHours = 2;

		[SerializeField]
		private AgeLimitFeatureRestriction m_featureRestriction;

		[SerializeField]
		private int[] m_rangeLowers = new int[6] { 2, 7, 13, 16, 26, 41 };

		[SerializeField]
		private int[] m_rangeUppers = new int[6] { 6, 12, 15, 25, 40, 2147483647 };

		[SerializeField]
		private string[] m_rangeLabels = new string[6] { "2-6", "7-12", "13-15", "16-25", "26-40", "40+" };

		public bool AgeSet
		{
			get
			{
				if (PlayerState.Instance == null)
				{
					return true;
				}
				return PlayerState.Instance.PlayersAge > 0;
			}
			private set
			{
			}
		}

		public bool AgeRangeSet
		{
			get
			{
				if (PlayerState.Instance == null)
				{
					return true;
				}
				return PlayerState.Instance.PlayersAgeRangeMin > 0 && PlayerState.Instance.PlayersAgeRangeMax > 0;
			}
			private set
			{
			}
		}

		public string AgeRangeLabel
		{
			get
			{
				if (!AgeRangeSet)
				{
					return string.Empty;
				}
				if (PlayerState.Instance == null)
				{
					return string.Empty;
				}
				return GetAgeRangeLabel();
			}
		}

		public bool CanChangeAge
		{
			get
			{
				if (!AgeRangeSet)
				{
					return true;
				}
				return HLTime.GetCurrentTime().CurrentTime.Subtract(PlayerState.Instance.PlayersAgeDateSet.CurrentTime).TotalHours >= (double)m_cooldownPeriodInHours;
			}
			private set
			{
			}
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("LegalAccessGranted", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
		}

		public bool ConvertPlayerAgeToRange(int playerAge, out int playerAgeRangeMin, out int playerAgeRangeMax)
		{
			playerAgeRangeMin = -1;
			playerAgeRangeMax = -1;
			if (playerAge < 0)
			{
				return false;
			}
			int i = 0;
			for (int num = m_rangeUppers.Length; i < num; i++)
			{
				int num2 = m_rangeUppers[i];
				int num3 = m_rangeLowers[i];
				if (playerAge >= num3 && playerAge <= num2)
				{
					playerAgeRangeMin = num3;
					playerAgeRangeMax = num2;
					return true;
				}
			}
			return false;
		}

		public bool GetAgeRange(int index, out int ageRangeMin, out int ageRangeMax)
		{
			ageRangeMin = -1;
			ageRangeMax = -1;
			if (index < 0 || index >= m_rangeLowers.Length)
			{
				return false;
			}
			ageRangeMin = m_rangeLowers[index];
			ageRangeMax = m_rangeUppers[index];
			return true;
		}

		public bool IsFeatureBlocked(FeatureAgeRangeGated feature)
		{
			if (!IsFeatureControlled(feature))
			{
				return false;
			}
			if (!IsFeatureSupported(feature))
			{
				return true;
			}
			if (!AgeRangeSet)
			{
				return true;
			}
			if (m_featureRestriction == null)
			{
				return false;
			}
			return m_featureRestriction.IsFeatureBlocked(feature);
		}

		private bool IsFeatureSupported(FeatureAgeRangeGated feature)
		{
			if (feature != FeatureAgeRangeGated.InterstitialAdverts && feature != FeatureAgeRangeGated.RewardedAdverts)
			{
				return true;
			}
			return SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.Ads);
		}

		private bool IsFeatureControlled(FeatureAgeRangeGated feature)
		{
			if (m_featureRestriction == null)
			{
				return false;
			}
			return m_featureRestriction.IsFeatureControlled(feature);
		}

		private string GetAgeRangeLabel()
		{
			int ageRangeIndex = GetAgeRangeIndex();
			if (ageRangeIndex < 0)
			{
				return string.Empty;
			}
			return m_rangeLabels[ageRangeIndex];
		}

		private int GetAgeRangeIndex()
		{
			if (PlayerState.Instance == null)
			{
				return -1;
			}
			int i = 0;
			for (int num = m_rangeLowers.Length; i < num; i++)
			{
				int num2 = m_rangeLowers[i];
				if (num2 == PlayerState.Instance.PlayersAgeRangeMin)
				{
					return i;
				}
			}
			return -1;
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			if (AgeRangeSet && MonoSingleton<DashLegalPlugin>.Instance.AccessGranted)
			{
				UpdateFeatureStatusInNative();
			}
		}

		private void Event_LegalAccessGranted()
		{
			if (IsFeatureBlocked(FeatureAgeRangeGated.Social) && SLPluginSocial.IsSocialLoggedIn())
			{
				SLPluginSocial.Logout();
			}
			UpdateFeatureStatusInNative();
		}

		private void UpdateFeatureStatusInNative()
		{
			if (m_featureRestriction == null || m_featureRestriction.m_featureRestrictionOverrideList == null)
			{
				return;
			}
			List<FeatureRestriction> featureRestrictionOverrideList = m_featureRestriction.m_featureRestrictionOverrideList;
			int i = 0;
			for (int count = featureRestrictionOverrideList.Count; i < count; i++)
			{
				FeatureAgeRangeGated feature = featureRestrictionOverrideList[i].m_feature;
				if (feature != FeatureAgeRangeGated.None)
				{
					FeatureStatusUpdate(feature, IsFeatureBlocked(feature));
				}
			}
		}

		private void FeatureStatusUpdate(FeatureAgeRangeGated feature, bool result)
		{
			AndroidJavaClass androidJavaClass = null;
			try
			{
				androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.ActivityGame");
				androidJavaClass.CallStatic("UpdateAgeGatedServiceStatus", feature.ToString(), result);
			}
			catch (AndroidJavaException)
			{
			}
		}
	}
}
