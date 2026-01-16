using CTNetTypes;

namespace SonicDash.Events
{
	internal class EventSegments
	{
		private static string SaveProperty_EventSegmentsSize = "Event_SegmentsSize";

		private static string SaveProperty_EventSegmentsMinScore = "Event_SegmentMinScore";

		private static string SaveProperty_EventSegmentsPercentage = "Event_SegmentPercentage";

		private float[] m_percentages;

		private long[] m_minScores;

		public void CreateFromServerData(EventSegmentEntry[] segments)
		{
			m_percentages = new float[segments.Length];
			m_minScores = new long[segments.Length];
			for (int i = 0; i < segments.Length; i++)
			{
				m_percentages[i] = segments[i].Percent;
				m_minScores[i] = segments[i].Score;
			}
		}

		public int GetNumEntries()
		{
			return m_percentages.Length;
		}

		public long GetMinScore(int index)
		{
			if (index >= 0 && index < m_minScores.Length)
			{
				return m_minScores[index];
			}
			return 0L;
		}

		public float GetPercentage(int index)
		{
			if (index >= 0 && index < m_percentages.Length)
			{
				return m_percentages[index];
			}
			return 100f;
		}

		public int CalcSegment(long score)
		{
			int i;
			for (i = 0; i < m_minScores.Length; i++)
			{
				if (score >= m_minScores[i])
				{
					return i;
				}
			}
			return i;
		}

		public static void OnPropertyStoreSave(EventSegments newSegments, HLPropertyList propertyList, string eventName)
		{
			if (newSegments != null && newSegments.m_minScores != null)
			{
				propertyList.AddProperty(eventName + SaveProperty_EventSegmentsSize, newSegments.m_minScores.Length);
				for (int i = 0; i < newSegments.m_minScores.Length; i++)
				{
					propertyList.AddProperty(eventName + SaveProperty_EventSegmentsMinScore + i, newSegments.m_minScores[i]);
					propertyList.AddProperty(eventName + SaveProperty_EventSegmentsPercentage + i, newSegments.m_percentages[i]);
				}
			}
			else
			{
				propertyList.AddProperty(eventName + SaveProperty_EventSegmentsSize, 0);
			}
		}

		public static EventSegments OnPropertyStoreLoad(HLPropertyList propertyList, string eventName)
		{
			EventSegments eventSegments = null;
			if (propertyList.PropertyValid(eventName + SaveProperty_EventSegmentsSize))
			{
				int num = propertyList.AsInt(eventName + SaveProperty_EventSegmentsSize);
				if (num > 0)
				{
					eventSegments = new EventSegments();
					eventSegments.m_minScores = new long[num];
					eventSegments.m_percentages = new float[num];
					for (int i = 0; i < num; i++)
					{
						if (propertyList.PropertyValid(eventName + SaveProperty_EventSegmentsMinScore + i))
						{
							eventSegments.m_minScores[i] = propertyList.AsLong(eventName + SaveProperty_EventSegmentsMinScore + i);
						}
						if (propertyList.PropertyValid(eventName + SaveProperty_EventSegmentsPercentage + i))
						{
							eventSegments.m_percentages[i] = propertyList.AsFloat(eventName + SaveProperty_EventSegmentsPercentage + i);
						}
					}
				}
			}
			return eventSegments;
		}
	}
}
