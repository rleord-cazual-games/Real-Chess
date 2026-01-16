namespace CTNetTypes
{
	public class CheckNameRequest : HLNetSerializableObject
	{
		private string m_name;

		public string Name
		{
			get
			{
				return m_name;
			}
			set
			{
				m_name = value;
			}
		}

		public CheckNameRequest()
		{
			m_name = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("name", m_name, false))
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
			if (!objectMap.deserialize("name", out m_name, false))
			{
				return false;
			}
			return true;
		}

		public static CheckNameRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			CheckNameRequest checkNameRequest = new CheckNameRequest();
			if (!checkNameRequest.deserialize(objectMap))
			{
				return null;
			}
			return checkNameRequest;
		}
	}
}
