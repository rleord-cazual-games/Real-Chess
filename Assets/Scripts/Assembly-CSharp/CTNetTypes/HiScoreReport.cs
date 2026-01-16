namespace CTNetTypes
{
	public class HiScoreReport : HLNetSerializableObject
	{
		private long m_score;

		private PlayerSnapshot m_snapshot;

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

		public HiScoreReport()
		{
			m_score = 0L;
			m_snapshot = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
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

		public static HiScoreReport fromObject(HLNetObjectMapInterface objectMap)
		{
			HiScoreReport hiScoreReport = new HiScoreReport();
			if (!hiScoreReport.deserialize(objectMap))
			{
				return null;
			}
			return hiScoreReport;
		}
	}
}
