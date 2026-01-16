using System.Collections.Generic;
using CTNetTypes;

public class HLLiveStrings
{
	private Dictionary<uint, LiveStringEntry> m_entriesLookup;

	private GetLiveStringsResponse m_currentData;

	public string Hash
	{
		get
		{
			if (m_currentData == null)
			{
				return string.Empty;
			}
			return m_currentData.Hash;
		}
	}

	public HLLiveStrings()
	{
		m_entriesLookup = null;
		m_currentData = null;
	}

	public string GetString(string identifier)
	{
		uint identifierCRC = HLCRC32.Generate(identifier);
		return GetString(identifier, identifierCRC);
	}

	public string GetString(string identifier, uint identifierCRC)
	{
		LiveStringEntry value = null;
		if (m_entriesLookup.TryGetValue(identifierCRC, out value) && value.K == identifier)
		{
			return value.V;
		}
		return null;
	}

	public string GetString(uint identifierCRC)
	{
		LiveStringEntry value = null;
		if (m_entriesLookup.TryGetValue(identifierCRC, out value))
		{
			return value.V;
		}
		return null;
	}

	public bool IsValid()
	{
		return m_currentData != null && m_entriesLookup != null;
	}

	public void LoadFromServerData(GetLiveStringsResponse response)
	{
		m_currentData = response;
		CreateLookupTable();
	}

	public bool LoadFromSaveData(string jsonData)
	{
		m_currentData = null;
		m_entriesLookup = null;
		HLNetObjectMap hLNetObjectMap = HLNetJSONSerializer.Decode<HLNetObjectMap>(jsonData);
		if (hLNetObjectMap == null)
		{
			return false;
		}
		m_currentData = GetLiveStringsResponse.fromObject(hLNetObjectMap);
		if (m_currentData == null)
		{
			return false;
		}
		CreateLookupTable();
		return true;
	}

	public string SaveToSaveData()
	{
		if (!IsValid())
		{
			return null;
		}
		HLNetObjectMap hLNetObjectMap = m_currentData.toObject();
		if (hLNetObjectMap == null)
		{
			return null;
		}
		return HLNetJSONSerializer.Encode(hLNetObjectMap);
	}

	private void CreateLookupTable()
	{
		m_entriesLookup = new Dictionary<uint, LiveStringEntry>(m_currentData.Entries.Length);
		for (int i = 0; i < m_currentData.Entries.Length; i++)
		{
			uint key = HLCRC32.Generate(m_currentData.Entries[i].K);
			m_entriesLookup[key] = m_currentData.Entries[i];
		}
	}
}
