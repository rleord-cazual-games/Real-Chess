namespace CTNetTypes
{
	public class EventScoreReport : HLNetSerializableObject
	{
		private int m_eventId;

		private long m_score;

		private PlayerSnapshot m_snapshot;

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

		public long Score
		{
			get
			{
				return m_score;
			}
			set
			{
				m_score = value;
			}
		}

		public PlayerSnapshot Snapshot
		{
			get
			{
				return m_snapshot;
			}
			set
			{
				m_snapshot = value;
			}
		}

		public EventScoreReport()
		{
			m_eventId = 0;
			m_score = 0L;
			m_snapshot = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("eventId", m_eventId, false))
			{
				return false;
			}
			if (!objectMap.serialize("score", m_score, false))
			{
				return false;
			}
			if (!objectMap.serialize("snapshot", m_snapshot, false))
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
			if (!objectMap.deserialize("score", out m_score, false))
			{
				return false;
			}
			if (!objectMap.deserialize("snapshot", out m_snapshot, false))
			{
				return false;
			}
			return true;
		}

		public static EventScoreReport fromObject(HLNetObjectMapInterface objectMap)
		{
			EventScoreReport eventScoreReport = new EventScoreReport();
			if (!eventScoreReport.deserialize(objectMap))
			{
				return null;
			}
			return eventScoreReport;
		}
	}
}
