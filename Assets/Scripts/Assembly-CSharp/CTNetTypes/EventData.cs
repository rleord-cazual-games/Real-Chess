namespace CTNetTypes
{
	public class EventData : HLNetSerializableObject
	{
		private int m_eventId;

		private int m_eventState;

		private int m_rankUpThreshold;

		private long m_eventProgress;

		private long m_eventGlobalProgress;

		private long m_eventGlobalProgressVelocity;

		private EventLeaderboardEntry[] m_entries;

		private EventSegmentEntry[] m_segments;

		public int EventId
		{
			get
			{
				return m_eventId;
			}
			set
			{
				m_eventId = value;
			}
		}

		public int EventState
		{
			get
			{
				return m_eventState;
			}
			set
			{
				m_eventState = value;
			}
		}

		public int RankUpThreshold
		{
			get
			{
				return m_rankUpThreshold;
			}
			set
			{
				m_rankUpThreshold = value;
			}
		}

		public long EventProgress
		{
			get
			{
				return m_eventProgress;
			}
			set
			{
				m_eventProgress = value;
			}
		}

		public long EventGlobalProgress
		{
			get
			{
				return m_eventGlobalProgress;
			}
			set
			{
				m_eventGlobalProgress = value;
			}
		}

		public long EventGlobalProgressVelocity
		{
			get
			{
				return m_eventGlobalProgressVelocity;
			}
			set
			{
				m_eventGlobalProgressVelocity = value;
			}
		}

		public EventLeaderboardEntry[] Entries
		{
			get
			{
				return m_entries;
			}
			set
			{
				m_entries = value;
			}
		}

		public EventSegmentEntry[] Segments
		{
			get
			{
				return m_segments;
			}
			set
			{
				m_segments = value;
			}
		}

		public EventData()
		{
			m_eventId = 0;
			m_eventState = 0;
			m_rankUpThreshold = 0;
			m_eventProgress = 0L;
			m_eventGlobalProgress = 0L;
			m_eventGlobalProgressVelocity = 0L;
			m_entries = null;
			m_segments = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("eventId", m_eventId, false))
			{
				return false;
			}
			if (!objectMap.serialize("eventState", m_eventState, false))
			{
				return false;
			}
			if (!objectMap.serialize("rankUpThreshold", m_rankUpThreshold, false))
			{
				return false;
			}
			if (!objectMap.serialize("eventProgress", m_eventProgress, false))
			{
				return false;
			}
			if (!objectMap.serialize("eventGlobalProgress", m_eventGlobalProgress, false))
			{
				return false;
			}
			if (!objectMap.serialize("eventGlobalProgressVelocity", m_eventGlobalProgressVelocity, false))
			{
				return false;
			}
			if (!objectMap.serialize("entries", m_entries, true))
			{
				return false;
			}
			if (!objectMap.serialize("segments", m_segments, true))
			{
				return false;
			}
			return true;
		}

		public HLNetObjectMap toObject()
		{
			HLNetObjectMap hLNetObjectMap = new HLNetObjectMap();
			if (!serialize(hLNetObjectMap))
			{
				return null;
			}
			return hLNetObjectMap;
		}

		public bool deserialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.deserialize("eventId", out m_eventId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("eventState", out m_eventState, false))
			{
				return false;
			}
			if (!objectMap.deserialize("rankUpThreshold", out m_rankUpThreshold, false))
			{
				return false;
			}
			if (!objectMap.deserialize("eventProgress", out m_eventProgress, false))
			{
				return false;
			}
			if (!objectMap.deserialize("eventGlobalProgress", out m_eventGlobalProgress, false))
			{
				return false;
			}
			if (!objectMap.deserialize("eventGlobalProgressVelocity", out m_eventGlobalProgressVelocity, false))
			{
				return false;
			}
			if (!objectMap.deserialize("entries", out m_entries, true))
			{
				return false;
			}
			if (!objectMap.deserialize("segments", out m_segments, true))
			{
				return false;
			}
			return true;
		}

		public static EventData fromObject(HLNetObjectMapInterface objectMap)
		{
			EventData eventData = new EventData();
			if (!eventData.deserialize(objectMap))
			{
				return null;
			}
			return eventData;
		}
	}
}
