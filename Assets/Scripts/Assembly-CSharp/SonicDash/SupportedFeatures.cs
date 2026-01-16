using System;
using System.Collections;
using System.Collections.Generic;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash
{
	[RequireComponent(typeof(SupportedDevices))]
	public class SupportedFeatures : MonoSingleton<SupportedFeatures>
	{
		public enum FeatureType
		{
			HiResTextures = 0,
			Target60FPS = 1,
			EnvironmentalProjectorShadows = 2,
			DenseScenics = 3,
			BounceLighting = 4,
			LowEndParticles = 5,
			HighEndParticles = 6,
			TrackBendShader = 7,
			MediumQualitySetting = 8,
			HighQualitySetting = 9,
			Ads = 10,
			SkyboxEnabled = 11,
			CharacterProjectorShadows = 12,
			EmptyTrackPoolsAtStart = 13,
			LowEndScenics = 14,
			HighEndScenics = 15,
			HighEndTrackPieces = 16,
			DetailedUI = 17
		}

		[Serializable]
		private class Feature
		{
			[SerializeField]
			public FeatureType m_featureType = FeatureType.LowEndParticles;

			[SerializeField]
			[BitMaskNonFlags(typeof(SupportedDevices.Type))]
			public BitFlags32 m_supportedDevices = BitFlags32.AllSelectedNonFlags<SupportedDevices.Type>();
		}

		[SerializeField]
		private int m_memoryRequiredForBatchingAndCombining = 1024;

		[SerializeField]
		private List<Feature> m_features;

		private Dictionary<FeatureType, bool> m_supportedFeatures = new Dictionary<FeatureType, bool>();

		public static bool IsFeatureSupported(FeatureType type)
		{
			bool value;
			if (MonoSingleton<SupportedFeatures>.Instance != null && MonoSingleton<SupportedFeatures>.Instance.m_supportedFeatures.TryGetValue(type, out value))
			{
				return value;
			}
			return false;
		}

		public static bool IsBatchingAndCombiningSupported()
		{
			return SystemInfo.systemMemorySize >= MonoSingleton<SupportedFeatures>.Instance.m_memoryRequiredForBatchingAndCombining;
		}

		protected override void Awake()
		{
			base.Awake();
			StartCoroutine(StartUp());
		}

		private IEnumerator StartUp()
		{
			yield return StartCoroutine(MonoSingleton<SupportedDevices>.WaitOnInstance());
			for (int i = 0; i < m_features.Count; i++)
			{
				bool value = m_features[i].m_supportedDevices.isIndexSet((int)SupportedDevices.getCurrentDeviceType());
				m_supportedFeatures.Add(m_features[i].m_featureType, value);
			}
			if (IsFeatureSupported(FeatureType.HighQualitySetting))
			{
				QualitySettings.SetQualityLevel(Array.IndexOf(QualitySettings.names, "MobileHi"));
			}
			else if (IsFeatureSupported(FeatureType.MediumQualitySetting))
			{
				QualitySettings.SetQualityLevel(Array.IndexOf(QualitySettings.names, "MobileMed"));
			}
			else
			{
				QualitySettings.SetQualityLevel(Array.IndexOf(QualitySettings.names, "MobileLo"));
			}
		}
	}
}
