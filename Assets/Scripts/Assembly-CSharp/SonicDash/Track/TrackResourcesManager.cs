using System;
using System.Collections;
using System.Collections.Generic;
using SonicDash.Audio;
using SonicDash.Skybox;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Track
{
	public class TrackResourcesManager : MonoBehaviour
	{
		public const string PooledPiecePoolName = "PooledPiece";

		public const string PooledObstaclePoolName = "PooledObstacle";

		public const string PooledSegmentPoolName = "PooledSegment";

		public const string PooledSectionPoolName = "PooledSection";

		public const string CommonResourcesPath = "Assets/Dash Assets/Zones/Common/Prefabs/Standard/";

		public const string DebugResourcesPath = "Assets/Dash Assets/Zones/Debug/Prefabs/";

		public const string EnemiesResourcePath = "Assets/Dash Assets/Zones/Common/Prefabs/Objects/Enemies/";

		public const string SectionTemplatesPath = "Assets/Dash Assets/Prefabs/Track/SectionTemplates/";

		public const string SectionTemplatesExportPath = "Assets/Dash Assets/Prefabs/Track/ExportedTemplates/";

		public const string SectionTemplatesResourcePath = "Track/";

		public const string SectionTemplatesResourceExportPath = "Assets/Resources/Track/";

		public const string TrackTemplatesMainAssetBundleName = "TrackTemplatesMain";

		public const string TrackTemplatesEnerbeamAssetBundleName = "TrackTemplatesEnerbeam";

		public const string TrackTemplatesRailsAssetBundleName = "TrackTemplatesRails";

		public const string TrackTemplatesJunctionsAssetBundleName = "TrackTemplatesJunctions";

		public const string ZoneDataNameTemplate = "{0}_data";

		public const string ZoneDataNameTemplateUltraLo = "{0}_data_ultralow";

		public const string ZoneDataNameTemplateLo = "{0}_data_low";

		public const string ZoneScenicDataNameTemplate = "{0}_scenic_data";

		public const string ZoneScenicDataNameTemplateUltraLo = "{0}_scenic_data_ultralow";

		public const string ZoneScenicDataNameTemplateLo = "{0}_scenic_data_low";

		public const string ZoneTracksDataNameTemplate = "{0}_tracks_data";

		public const string ZoneTracksDataNameTemplateLo = "{0}_tracks_data_low";

		public const string ZoneCommonAssetBundleName = "ZoneCommon";

		public static readonly string[] s_normalZones = new string[6] { "Zone1", "Zone4", "Zone2", "Zone1", "Zone4_valentines", "Zone2" };

		public static string[] s_specialZones = null;

		private TrackResourcesZoneData m_commonData;

		private TrackResourcesZoneData m_zoneData;

		private TrackResourcesTrackData m_commonTrackData;

		private TrackResourcesTrackData m_zoneTrackData;

		private TrackResourcesScenicData m_scenicData;

		private int m_zoneIndex;

		private string[] m_currentZones;

		private List<TrackPiece> m_allPieces;

		private List<TrackObstacle> m_allObstacles;

		private SkyboxController m_skybox;

		[SerializeField]
		private TrackObstacle m_pooledObstacle;

		[SerializeField]
		private nwPrefabPool m_trackPools;

		[SerializeField]
		private nwPrefabPool m_objectPools;

		[SerializeField]
		private SpeedDescriptor m_speedDescriptor;

		private SpeedDescriptor m_overridingSpeedDescriptor;

		public static TrackResourcesManager Instance { get; private set; }

		public static nwPrefabPool TrackPools { get; private set; }

		public static nwPrefabPool ObjectPools { get; private set; }

		public static bool IsLoaded { get; private set; }

		public TrackObstacle PooledObstacle
		{
			get
			{
				return m_pooledObstacle;
			}
		}

		public List<TrackPiece> Pieces
		{
			get
			{
				return m_allPieces;
			}
		}

		public List<TrackObstacle> Obstacles
		{
			get
			{
				return m_allObstacles;
			}
		}

		public ScenicSegment[] ZoneScenicPieces
		{
			get
			{
				return m_scenicData.Scenics;
			}
		}

		public int CurrentZoneIndex
		{
			get
			{
				return m_zoneIndex;
			}
		}

		public string[] CurrentZones
		{
			get
			{
				return m_currentZones;
			}
		}

		public string CurrentZoneID
		{
			get
			{
				return m_currentZones[m_zoneIndex];
			}
		}

		public void OverrideSpeedDescriptor(SpeedDescriptor speedDescriptor)
		{
			m_overridingSpeedDescriptor = speedDescriptor;
		}

		public void ClearOverrideSpeedDescriptor()
		{
			m_overridingSpeedDescriptor = null;
		}

		public SpeedDescriptor GetSpeedDescriptor()
		{
			if (m_overridingSpeedDescriptor != null)
			{
				return m_overridingSpeedDescriptor;
			}
			return m_speedDescriptor;
		}

		public IEnumerator UnLoadZone()
		{
			IsLoaded = false;
			for (int num = ZoneScenicPieces.Length - 1; num >= 0; num--)
			{
				TrackPools.DeletePool(TrackPools.GetPool(ZoneScenicPieces[num].name));
			}
			Resources.UnloadAsset(m_scenicData);
			m_scenicData = null;
			yield return null;
			for (int num2 = m_zoneData.Obstacles.Length - 1; num2 >= 0; num2--)
			{
				TrackPools.DeletePool(TrackPools.GetPool(m_zoneData.Obstacles[num2].name));
			}
			yield return null;
			for (int num3 = m_zoneTrackData.TrackPieces.Length - 1; num3 >= 0; num3--)
			{
				TrackPools.DeletePool(TrackPools.GetPool(m_zoneTrackData.TrackPieces[num3].name));
			}
			Resources.UnloadAsset(m_zoneTrackData);
			m_zoneTrackData = null;
			yield return null;
			m_allPieces.Clear();
			m_allObstacles.Clear();
			TrackSegment.RemoveReferenceToTrackPrefabs();
			if (m_skybox != null)
			{
				UnityEngine.Object.Destroy(m_skybox.gameObject);
			}
			Resources.UnloadAsset(m_zoneData);
			m_zoneData = null;
			yield return null;
			if (SupportedDevices.getCurrentDeviceType() != SupportedDevices.Type.iPhone4)
			{
				yield return Resources.UnloadUnusedAssets();
			}
			yield return null;
			GC.Collect();
		}

		private string GetRequiredZoneDataName(string zone)
		{
			string text = null;
			if (SupportedDevices.getCurrentDeviceType() == SupportedDevices.Type.iPhone4 || SupportedDevices.getCurrentDeviceType() == SupportedDevices.Type.AndroidUltraLo)
			{
				return string.Format("{0}_data_ultralow", zone);
			}
			string format = ((QualitySettings.maximumLODLevel < 2) ? "{0}_data" : "{0}_data_low");
			return string.Format(format, zone);
		}

		private string GetRequiredScenicDataName(string zone)
		{
			string empty = string.Empty;
			empty = (SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.HighEndScenics) ? "{0}_scenic_data" : ((!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.LowEndScenics)) ? "{0}_scenic_data_ultralow" : "{0}_scenic_data_low"));
			return string.Format(empty, zone);
		}

		private string GetRequiredTracksDataName(string zone)
		{
			string empty = string.Empty;
			empty = ((!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.HighEndTrackPieces)) ? "{0}_tracks_data_low" : "{0}_tracks_data");
			return string.Format(empty, zone);
		}

		public void RebaseZone(int zoneIndex, string[] zones)
		{
			for (int i = 0; i < zones.Length; i++)
			{
				if (zones[i].Equals(CurrentZoneID))
				{
					m_currentZones = zones;
					m_zoneIndex = i;
					break;
				}
			}
		}

		public IEnumerator LoadZone(int zoneIndex, string[] zones)
		{
			if (m_commonData == null)
			{
				m_commonData = Resources.Load("zones/Common_data") as TrackResourcesZoneData;
				CreateCommonObstaclesPools();
			}
			if (m_commonTrackData == null)
			{
				string requiredTracksDataName = GetRequiredTracksDataName("Common");
				m_commonTrackData = Resources.Load("zones/" + requiredTracksDataName, typeof(TrackResourcesTrackData)) as TrackResourcesTrackData;
				CreateCommonTrackPiecesPools();
			}
			m_zoneIndex = zoneIndex;
			m_currentZones = zones;
			string zone = m_currentZones[m_zoneIndex];
			string zoneFilename = GetRequiredZoneDataName(zone);
			m_zoneData = Resources.Load("zones/" + zoneFilename, typeof(TrackResourcesZoneData)) as TrackResourcesZoneData;
			string scenicFilename = GetRequiredScenicDataName(zone);
			m_scenicData = Resources.Load("zones/" + scenicFilename, typeof(TrackResourcesScenicData)) as TrackResourcesScenicData;
			string tracksFileName = GetRequiredTracksDataName(zone);
			m_zoneTrackData = Resources.Load("zones/" + tracksFileName, typeof(TrackResourcesTrackData)) as TrackResourcesTrackData;
			LoadZonePieces();
			LoadZoneObstacles(m_zoneData);
			LoadSkybox(m_zoneData);
			StartCoroutine(LoadLighting(m_zoneData));
			StartCoroutine(LoadMusic(m_zoneData));
			CreateZoneTrackPiecesPools();
			CreateZoneObstaclesPools();
			CreateScenicsPool();
			ScenicGenerator.Instance.GenerateCurrentSegments(true, true, null);
			GlobalBendShader.Instance.StopAndRegenerate(m_zoneData.BendAnimation);
			while (!ObjectPools.AreAllPrefabPoolsPrepared())
			{
				yield return null;
			}
			GC.Collect();
			IsLoaded = true;
		}

		private void LoadZonePieces()
		{
			m_allPieces = new List<TrackPiece>(m_zoneTrackData.TrackPieces.Length + m_commonTrackData.TrackPieces.Length);
			m_allPieces.AddRange(m_commonTrackData.TrackPieces);
			m_allPieces.AddRange(m_zoneTrackData.TrackPieces);
		}

		private void LoadZoneObstacles(TrackResourcesZoneData zonedata)
		{
			m_allObstacles = new List<TrackObstacle>(zonedata.Obstacles.Length + m_commonData.Obstacles.Length);
			m_allObstacles.AddRange(m_commonData.Obstacles);
			m_allObstacles.AddRange(zonedata.Obstacles);
		}

		private void LoadSkybox(TrackResourcesZoneData zonedata)
		{
			if (SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.SkyboxEnabled))
			{
				m_skybox = UnityEngine.Object.Instantiate(zonedata.SkyBox);
				m_skybox.name = "Skybox";
			}
			else
			{
				RenderSettings.skybox = zonedata.SkyBox.m_lowSkyboxMaterial;
			}
		}

		private IEnumerator LoadLighting(TrackResourcesZoneData zonedata)
		{
			while (LightingManager.Instance == null)
			{
				yield return null;
			}
			LightingManager.Instance.LoadZoneLighting(zonedata.Lighting);
		}

		private IEnumerator LoadMusic(TrackResourcesZoneData zonedata)
		{
			while (MusicManager.Instance == null)
			{
				yield return null;
			}
			MusicManager.Instance.SetZoneClip(zonedata.NormalMusic);
		}

		public int GetNextZone()
		{
			int num = m_zoneIndex + 1;
			if (num >= m_currentZones.Length)
			{
				num = 0;
			}
			return num;
		}

		private void Start()
		{
			Instance = this;
			TrackPools = m_trackPools;
			ObjectPools = m_objectPools;
			int zoneIndex = UnityEngine.Random.Range(0, s_normalZones.Length);
			StartCoroutine(LoadZone(zoneIndex, s_normalZones));
		}

		private void CreateCommonTrackPiecesPools()
		{
			for (int i = 0; i < m_commonTrackData.TrackPieces.Length; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_commonTrackData.TrackPieces[i].gameObject);
				gameObject.name = m_commonTrackData.TrackPieces[i].name;
				gameObject.transform.parent = TrackPools.transform;
				nwPrefabPool.PoolProperties poolProperties = new nwPrefabPool.PoolProperties();
				poolProperties.m_behaviour |= nwPrefabPool.PoolProperties.Behaviour.ExpandIfFull;
				poolProperties.m_poolSource = nwPrefabPool.PoolProperties.Source.Prefab;
				poolProperties.m_prefab = gameObject;
				poolProperties.m_initialSize = ((!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.EmptyTrackPoolsAtStart)) ? GuesstimateTrackPiecesPoolSize(m_commonTrackData.TrackPieces[i]) : 0);
				string text = string.Format("{0}", gameObject.name);
				poolProperties.m_poolName = text.Trim().ToLowerInvariant();
				TrackPools.AddPool(poolProperties);
				gameObject.SetActive(false);
			}
		}

		private void CreateZoneTrackPiecesPools()
		{
			for (int i = 0; i < m_zoneTrackData.TrackPieces.Length; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_zoneTrackData.TrackPieces[i].gameObject);
				gameObject.transform.rotation = Quaternion.identity;
				gameObject.name = m_zoneTrackData.TrackPieces[i].name;
				gameObject.transform.parent = TrackPools.transform;
				nwPrefabPool.PoolProperties poolProperties = new nwPrefabPool.PoolProperties();
				poolProperties.m_behaviour |= nwPrefabPool.PoolProperties.Behaviour.ExpandIfFull;
				poolProperties.m_poolSource = nwPrefabPool.PoolProperties.Source.Prefab;
				poolProperties.m_prefab = gameObject;
				poolProperties.m_initialSize = ((!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.EmptyTrackPoolsAtStart)) ? GuesstimateTrackPiecesPoolSize(m_zoneTrackData.TrackPieces[i]) : 0);
				string text = string.Format("{0}", gameObject.name);
				poolProperties.m_poolName = text.Trim().ToLowerInvariant();
				TrackPools.AddPool(poolProperties);
				gameObject.SetActive(false);
			}
		}

		private int GuesstimateTrackPiecesPoolSize(TrackPiece piece)
		{
			int num = (TrackPiece.IsSlope(piece.PieceType, false) ? 4 : (TrackPiece.IsTurn(piece.PieceType) ? 1 : ((piece.PieceType != TrackPiece.Type.Tunnel) ? 8 : 9)));
			if (piece.PieceLane == TrackPiece.Lane.Any)
			{
				num *= 3;
			}
			if (piece.IsOnlySecondLvel)
			{
				num = Mathf.CeilToInt((float)num / 2f);
			}
			return Mathf.Max(1, num);
		}

		private void CreateCommonObstaclesPools()
		{
			for (int i = 0; i < m_commonData.Obstacles.Length; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_commonData.Obstacles[i].gameObject);
				gameObject.name = m_commonData.Obstacles[i].name;
				gameObject.transform.parent = TrackPools.transform;
				nwPrefabPool.PoolProperties poolProperties = new nwPrefabPool.PoolProperties();
				poolProperties.m_behaviour |= nwPrefabPool.PoolProperties.Behaviour.ExpandIfFull;
				poolProperties.m_poolSource = nwPrefabPool.PoolProperties.Source.Prefab;
				poolProperties.m_prefab = gameObject;
				poolProperties.m_initialSize = ((!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.EmptyTrackPoolsAtStart)) ? GuesstimateObstaclesPoolSize(gameObject) : 0);
				string text = string.Format("{0}", gameObject.name);
				poolProperties.m_poolName = text.Trim().ToLowerInvariant();
				TrackPools.AddPool(poolProperties);
				gameObject.SetActive(false);
			}
		}

		private void CreateZoneObstaclesPools()
		{
			for (int i = 0; i < m_zoneData.Obstacles.Length; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_zoneData.Obstacles[i].gameObject);
				gameObject.name = m_zoneData.Obstacles[i].name;
				gameObject.transform.parent = TrackPools.transform;
				nwPrefabPool.PoolProperties poolProperties = new nwPrefabPool.PoolProperties();
				poolProperties.m_behaviour |= nwPrefabPool.PoolProperties.Behaviour.ExpandIfFull;
				poolProperties.m_poolSource = nwPrefabPool.PoolProperties.Source.Prefab;
				poolProperties.m_prefab = gameObject;
				poolProperties.m_initialSize = ((!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.EmptyTrackPoolsAtStart)) ? GuesstimateObstaclesPoolSize(gameObject) : 0);
				string text = string.Format("{0}", gameObject.name);
				poolProperties.m_poolName = text.Trim().ToLowerInvariant();
				TrackPools.AddPool(poolProperties);
				gameObject.SetActive(false);
			}
		}

		private int GuesstimateObstaclesPoolSize(GameObject obstacleObject)
		{
			int result = 1;
			TrackObstacle component = obstacleObject.GetComponent<TrackObstacle>();
			if (component == null)
			{
				return result;
			}
			switch (component.m_type)
			{
			case TrackObstacle.Type.Block:
			case TrackObstacle.Type.Low:
				result = 12;
				break;
			case TrackObstacle.Type.High:
				result = 8;
				break;
			case TrackObstacle.Type.Medium:
				result = 11;
				break;
			case TrackObstacle.Type.Trap:
			case TrackObstacle.Type.Mine:
				result = 25;
				break;
			default:
				result = 6;
				break;
			}
			if (component.m_lane != TrackPiece.Lane.Any)
			{
				result = Mathf.CeilToInt((float)result / 3f);
			}
			return Mathf.Max(1, result);
		}

		private void DestroyChildren(Transform parent, int layerMask, bool root)
		{
			for (int num = parent.transform.childCount - 1; num >= 0; num--)
			{
				Transform child = parent.transform.GetChild(num);
				DestroyChildren(child, layerMask, false);
			}
			if (!root && parent.childCount == 0 && (parent.gameObject.layer & layerMask) == 0)
			{
				parent.parent = null;
				UnityEngine.Object.Destroy(parent.gameObject);
			}
		}

		private void CreateScenicsPool()
		{
			List<Mesh> meshes = new List<Mesh>();
			for (int i = 0; i < ZoneScenicPieces.Length; i++)
			{
				if (SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.TrackBendShader))
				{
					BoundsExtender[] componentsInChildren = ZoneScenicPieces[i].GetComponentsInChildren<BoundsExtender>(true);
					for (int j = 0; j < componentsInChildren.Length; j++)
					{
						componentsInChildren[j].ExtendBounds(meshes);
					}
				}
				GameObject gameObject = UnityEngine.Object.Instantiate(ZoneScenicPieces[i].gameObject);
				if (!SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.DenseScenics))
				{
					int layerMask = LayerMask.NameToLayer("ScenicFloor") | LayerMask.NameToLayer("Track") | LayerMask.NameToLayer("JunctionTrack");
					DestroyChildren(gameObject.transform, layerMask, true);
				}
				gameObject.name = ZoneScenicPieces[i].name;
				gameObject.transform.parent = TrackPools.transform;
				nwPrefabPool.PoolProperties poolProperties = new nwPrefabPool.PoolProperties();
				poolProperties.m_behaviour |= nwPrefabPool.PoolProperties.Behaviour.ExpandIfFull;
				poolProperties.m_behaviour |= nwPrefabPool.PoolProperties.Behaviour.ActiveForOneFrame;
				poolProperties.m_poolSource = nwPrefabPool.PoolProperties.Source.Prefab;
				poolProperties.m_prefab = gameObject;
				poolProperties.m_initialSize = ((ZoneScenicPieces[i].m_type != ScenicSegment.Type.Straight) ? 1 : 4);
				poolProperties.m_keepObjectsEnabled = true;
				string text = string.Format("{0}", gameObject.name);
				poolProperties.m_poolName = text.Trim().ToLowerInvariant();
				TrackPools.AddPool(poolProperties);
				gameObject.SetActive(false);
			}
		}

		private void KillExcessiveGameObjects(Transform transform)
		{
			int num = 0;
			while (num < transform.childCount)
			{
				Transform child = transform.GetChild(num);
				KillExcessiveGameObjects(child);
				if (child.childCount == 0 && child.GetComponents<Component>().Length <= 1)
				{
					UnityEngine.Object.DestroyImmediate(child.gameObject);
				}
				else
				{
					num++;
				}
			}
		}
	}
}
