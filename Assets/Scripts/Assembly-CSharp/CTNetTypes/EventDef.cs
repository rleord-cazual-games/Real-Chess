namespace CTNetTypes
{
	public class EventDef : HLNetSerializableObject
	{
		public enum EventState
		{
			Inactive = 0,
			Open = 1,
			Closed = 2
		}

		public enum EventType
		{
			Progress = 0,
			Ranking = 1,
			Daily = 2,
			Global = 3
		}

		private int m_eventId;

		private int m_displaySlot;

		private string m_title;

		private string m_info;

		private string m_bannerImage;

		private int m_state;

		private int m_cost;

		private int m_requiredXP;

		private string m_requiredCharacter;

		private string m_specialLineUp;

		private EventParamPair[] m_params;

		private long m_startTimeUTC;

		private long m_endTimeUTC;

		private long m_globalProgressTarget;

		private int m_rankUpThreshold;

		private int m_type;

		private string m_scoringStat;

		private EventRewardDef[] m_rewards;

		private EventRewardDef[] m_progressRewards;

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

		public int DisplaySlot
		{
			get
			{
				return m_displaySlot;
			}
			set
			{
				m_displaySlot = value;
			}
		}

		public string Title
		{
			get
			{
				return m_title;
			}
			set
			{
				m_title = value;
			}
		}

		public string Info
		{
			get
			{
				return m_info;
			}
			set
			{
				m_info = value;
			}
		}

		public string BannerImage
		{
			get
			{
				return m_bannerImage;
			}
			set
			{
				m_bannerImage = value;
			}
		}

		public int State
		{
			get
			{
				return m_state;
			}
			set
			{
				m_state = value;
			}
		}

		public int Cost
		{
			get
			{
				return m_cost;
			}
			set
			{
				m_cost = value;
			}
		}

		public int RequiredXP
		{
			get
			{
				return m_requiredXP;
			}
			set
			{
				m_requiredXP = value;
			}
		}

		public string RequiredCharacter
		{
			get
			{
				return m_requiredCharacter;
			}
			set
			{
				m_requiredCharacter = value;
			}
		}

		public string SpecialLineUp
		{
			get
			{
				return m_specialLineUp;
			}
			set
			{
				m_specialLineUp = value;
			}
		}

		public EventParamPair[] Params
		{
			get
			{
				return m_params;
			}
			set
			{
				m_params = value;
			}
		}

		public long StartTimeUTC
		{
			get
			{
				return m_startTimeUTC;
			}
			set
			{
				m_startTimeUTC = value;
			}
		}

		public long EndTimeUTC
		{
			get
			{
				return m_endTimeUTC;
			}
			set
			{
				m_endTimeUTC = value;
			}
		}

		public long GlobalProgressTarget
		{
			get
			{
				return m_globalProgressTarget;
			}
			set
			{
				m_globalProgressTarget = value;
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

		public int Type
		{
			get
			{
				return m_type;
			}
			set
			{
				m_type = value;
			}
		}

		public string ScoringStat
		{
			get
			{
				return m_scoringStat;
			}
			set
			{
				m_scoringStat = value;
			}
		}

		public EventRewardDef[] Rewards
		{
			get
			{
				return m_rewards;
			}
			set
			{
				m_rewards = value;
			}
		}

		public EventRewardDef[] ProgressRewards
		{
			get
			{
				return m_progressRewards;
			}
			set
			{
				m_progressRewards = value;
			}
		}

		public EventDef()
		{
			m_eventId = 0;
			m_displaySlot = 0;
			m_title = null;
			m_info = null;
			m_bannerImage = null;
			m_state = 0;
			m_cost = 0;
			m_requiredXP = 0;
			m_requiredCharacter = null;
			m_specialLineUp = null;
			m_params = null;
			m_startTimeUTC = 0L;
			m_endTimeUTC = 0L;
			m_globalProgressTarget = 0L;
			m_rankUpThreshold = 0;
			m_type = 0;
			m_scoringStat = null;
			m_rewards = null;
			m_progressRewards = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("eventId", m_eventId, false))
			{
				return false;
			}
			if (!objectMap.serialize("displaySlot", m_displaySlot, false))
			{
				return false;
			}
			if (!objectMap.serialize("title", m_title, false))
			{
				return false;
			}
			if (!objectMap.serialize("info", m_info, false))
			{
				return false;
			}
			if (!objectMap.serialize("bannerImage", m_bannerImage, false))
			{
				return false;
			}
			if (!objectMap.serialize("state", m_state, false))
			{
				return false;
			}
			if (!objectMap.serialize("cost", m_cost, false))
			{
				return false;
			}
			if (!objectMap.serialize("requiredXP", m_requiredXP, false))
			{
				return false;
			}
			if (!objectMap.serialize("requiredCharacter", m_requiredCharacter, false))
			{
				return false;
			}
			if (!objectMap.serialize("specialLineUp", m_specialLineUp, false))
			{
				return false;
			}
			if (!objectMap.serialize("params", m_params, false))
			{
				return false;
			}
			if (!objectMap.serialize("startTimeUTC", m_startTimeUTC, false))
			{
				return false;
			}
			if (!objectMap.serialize("endTimeUTC", m_endTimeUTC, false))
			{
				return false;
			}
			if (!objectMap.serialize("globalProgressTarget", m_globalProgressTarget, false))
			{
				return false;
			}
			if (!objectMap.serialize("rankUpThreshold", m_rankUpThreshold, false))
			{
				return false;
			}
			if (!objectMap.serialize("type", m_type, false))
			{
				return false;
			}
			if (!objectMap.serialize("scoringStat", m_scoringStat, false))
			{
				return false;
			}
			if (!objectMap.serialize("rewards", m_rewards, false))
			{
				return false;
			}
			if (!objectMap.serialize("progressRewards", m_progressRewards, false))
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
			if (!objectMap.deserialize("displaySlot", out m_displaySlot, false))
			{
				return false;
			}
			if (!objectMap.deserialize("title", out m_title, false))
			{
				return false;
			}
			if (!objectMap.deserialize("info", out m_info, false))
			{
				return false;
			}
			if (!objectMap.deserialize("bannerImage", out m_bannerImage, false))
			{
				return false;
			}
			if (!objectMap.deserialize("state", out m_state, false))
			{
				return false;
			}
			if (!objectMap.deserialize("cost", out m_cost, false))
			{
				return false;
			}
			if (!objectMap.deserialize("requiredXP", out m_requiredXP, false))
			{
				return false;
			}
			if (!objectMap.deserialize("requiredCharacter", out m_requiredCharacter, false))
			{
				return false;
			}
			if (!objectMap.deserialize("specialLineUp", out m_specialLineUp, false))
			{
				return false;
			}
			if (!objectMap.deserialize("params", out m_params, false))
			{
				return false;
			}
			if (!objectMap.deserialize("startTimeUTC", out m_startTimeUTC, false))
			{
				return false;
			}
			if (!objectMap.deserialize("endTimeUTC", out m_endTimeUTC, false))
			{
				return false;
			}
			if (!objectMap.deserialize("globalProgressTarget", out m_globalProgressTarget, false))
			{
				return false;
			}
			if (!objectMap.deserialize("rankUpThreshold", out m_rankUpThreshold, false))
			{
				return false;
			}
			if (!objectMap.deserialize("type", out m_type, false))
			{
				return false;
			}
			if (!objectMap.deserialize("scoringStat", out m_scoringStat, false))
			{
				return false;
			}
			if (!objectMap.deserialize("rewards", out m_rewards, false))
			{
				return false;
			}
			if (!objectMap.deserialize("progressRewards", out m_progressRewards, false))
			{
				return false;
			}
			return true;
		}

		public static EventDef fromObject(HLNetObjectMapInterface objectMap)
		{
			EventDef eventDef = new EventDef();
			if (!eventDef.deserialize(objectMap))
			{
				return null;
			}
			return eventDef;
		}
	}
}
