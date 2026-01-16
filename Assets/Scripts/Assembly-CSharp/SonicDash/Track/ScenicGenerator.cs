using System.Collections.Generic;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Track
{
	public class ScenicGenerator : MonoBehaviour
	{
		private List<ScenicSegment>[] m_currentZoneAvailableSegments = new List<ScenicSegment>[EnumUtilities.GetCount<ScenicSegment.Type>()];

		private int[] m_currentSegmentIndex = new int[EnumUtilities.GetCount<ScenicSegment.Type>()];

		public static ScenicGenerator Instance { get; private set; }

		public ScenicSegment GetNextScenicSegment(ScenicSegment.Type type)
		{
			if (m_currentSegmentIndex[(int)type] >= m_currentZoneAvailableSegments[(int)type].Count)
			{
				GenerateCurrentSegments(false, false, type);
			}
			m_currentSegmentIndex[(int)type]++;
			nwPrefabPool.PoolIdentifier pool = TrackResourcesManager.TrackPools.GetPool(m_currentZoneAvailableSegments[(int)type][m_currentSegmentIndex[(int)type] - 1].name);
			ScenicSegment component = TrackResourcesManager.TrackPools.Spawn(pool).GetComponent<ScenicSegment>();
			component.ActivateScenic();
			return component;
		}

		public void GenerateCurrentSegments(bool changedZone, bool changeAll, ScenicSegment.Type? type)
		{
			int index = m_currentSegmentIndex[0] - 1;
			ScenicSegment scenicSegment = null;
			if (!changedZone)
			{
				scenicSegment = m_currentZoneAvailableSegments[0][index];
			}
			if (changedZone)
			{
				for (int i = 0; i < EnumUtilities.GetCount<ScenicSegment.Type>(); i++)
				{
					m_currentZoneAvailableSegments[i].Clear();
				}
				for (int j = 0; j < TrackResourcesManager.Instance.ZoneScenicPieces.Length; j++)
				{
					int type2 = (int)TrackResourcesManager.Instance.ZoneScenicPieces[j].m_type;
					m_currentZoneAvailableSegments[type2].Add(TrackResourcesManager.Instance.ZoneScenicPieces[j]);
				}
			}
			for (int k = 0; k < EnumUtilities.GetCount<ScenicSegment.Type>(); k++)
			{
				if (changeAll || changedZone || type == (ScenicSegment.Type?)k)
				{
					Utilities.Shuffle(m_currentZoneAvailableSegments[k]);
					m_currentSegmentIndex[k] = 0;
				}
			}
			if (!changedZone && m_currentZoneAvailableSegments[0][0] == scenicSegment)
			{
				m_currentZoneAvailableSegments[0].RemoveAt(0);
				m_currentZoneAvailableSegments[0].Add(scenicSegment);
			}
		}

		public void DespawnScenic(ScenicSegment scenic)
		{
			scenic.DeactivateScenic();
			TrackResourcesManager.TrackPools.Despawn(scenic.gameObject);
		}

		public void Unload()
		{
			for (int i = 0; i < EnumUtilities.GetCount<ScenicSegment.Type>(); i++)
			{
				m_currentZoneAvailableSegments[i].Clear();
			}
		}

		private void Awake()
		{
			Instance = this;
			for (int i = 0; i < EnumUtilities.GetCount<ScenicSegment.Type>(); i++)
			{
				m_currentZoneAvailableSegments[i] = new List<ScenicSegment>();
			}
		}
	}
}
