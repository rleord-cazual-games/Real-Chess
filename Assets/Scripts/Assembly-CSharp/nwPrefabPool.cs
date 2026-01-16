using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class nwPrefabPool : MonoBehaviour
{
	public enum SpawnState
	{
		Spawned = 0,
		Despawned = 1,
		Unknown = 2
	}

	[Serializable]
	public class PoolProperties
	{
		[Flags]
		public enum Behaviour
		{
			CycleUsed = 1,
			ExternalOwnership = 2,
			ExpandIfFull = 4,
			UnloadAssets = 8,
			AutomaticCulling = 0x10,
			Expanded = 0x20,
			IgnoreTimeScale = 0x40,
			ActiveForOneFrame = 0x80
		}

		public enum Source
		{
			Prefab = 0,
			Resource = 1,
			AssetBundle = 2
		}

		public string m_poolName = string.Empty;

		public Source m_poolSource;

		public string m_resourceName = string.Empty;

		public GameObject m_prefab;

		public int m_initialSize;

		public int m_maximumSize;

		public Behaviour m_behaviour;

		public int m_cullSize;

		public float m_cullDelay;

		public bool m_keepObjectsEnabled;
	}

	public class PoolIdentifier
	{
		public int Index { get; private set; }

		public PoolIdentifier(int index)
		{
			Index = index;
		}
	}

	private enum InitialisationPoint
	{
		SceneLoaded = 0,
		OnFirstUse = 1,
		OnDemand = 2
	}

	private class PoolContent
	{
		[Flags]
		public enum InstanceState
		{
			Spawned = 1,
			DelayedDespawning = 2,
			IgnoreTimeScale = 4
		}

		[Flags]
		public enum PoolState
		{
			Initialised = 1,
			Culling = 2
		}

		public List<GameObject> m_instances;

		public List<long> m_birthTime;

		public List<InstanceState> m_instanceState;

		public PoolIdentifier m_identifier;

		public PoolState m_poolState;

		public PoolContent(int index)
		{
			m_identifier = new PoolIdentifier(index);
		}
	}

	private const float MaximumDelta = 1f;

	private List<PoolContent> m_poolContent;

	private Dictionary<GameObject, int> m_objectLookup;

	private float m_timeLastFrame;

	private float m_independentDelta;

	[SerializeField]
	private List<PoolProperties> m_poolProperties = new List<PoolProperties>();

	[SerializeField]
	private InitialisationPoint m_initialisationPoint;

	public void AddPool(PoolProperties props)
	{
		m_poolProperties.Add(props);
		PoolContent item = new PoolContent(m_poolProperties.Count - 1);
		m_poolContent.Add(item);
		InitialisePoolContent(new PoolIdentifier(m_poolProperties.Count - 1));
	}

	public void DeletePool(PoolIdentifier id)
	{
		Transform transform = base.transform.Find(m_poolProperties[id.Index].m_prefab.name);
		if (transform != null)
		{
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		DespawnPool(id);
		CullPool(id);
		m_poolProperties.RemoveAt(id.Index);
		m_poolContent.RemoveAt(id.Index);
	}

	public void InitialisePool()
	{
		for (int i = 0; i < m_poolContent.Count; i++)
		{
			InitialisePool(m_poolContent[i].m_identifier);
		}
	}

	public void InitialisePool(PoolIdentifier poolIdentifier)
	{
		InitialisePoolContent(poolIdentifier);
	}

	public bool AreAllPrefabPoolsPrepared()
	{
		for (int i = 0; i < m_poolContent.Count; i++)
		{
			if (!IsPrefabPoolPrepared(m_poolContent[i].m_identifier))
			{
				return false;
			}
		}
		return true;
	}

	public void ResetPool()
	{
		for (int i = 0; i < m_poolContent.Count; i++)
		{
			ResetPool(m_poolContent[i].m_identifier);
		}
	}

	public void ResetPool(PoolIdentifier poolIdentifier)
	{
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		PoolProperties poolProperties = m_poolProperties[poolIdentifier.Index];
		int num = poolContent.m_instanceState.FindIndex((PoolContent.InstanceState entry) => (entry & PoolContent.InstanceState.Spawned) != 0);
		if (num != -1)
		{
			return;
		}
		for (int num2 = 0; num2 < poolContent.m_instances.Count; num2++)
		{
			m_objectLookup.Remove(poolContent.m_instances[num2]);
			UnityEngine.Object.Destroy(poolContent.m_instances[num2]);
			poolContent.m_instances[num2] = null;
		}
		poolContent.m_birthTime = null;
		poolContent.m_instances = null;
		poolContent.m_instanceState = null;
		if (poolProperties.m_poolSource == PoolProperties.Source.Resource)
		{
			poolProperties.m_prefab = null;
			if ((poolProperties.m_behaviour & PoolProperties.Behaviour.UnloadAssets) != 0)
			{
				Resources.UnloadUnusedAssets();
			}
		}
		else if (poolProperties.m_poolSource == PoolProperties.Source.AssetBundle)
		{
			poolProperties.m_prefab = null;
			if ((poolProperties.m_behaviour & PoolProperties.Behaviour.UnloadAssets) != 0)
			{
				Resources.UnloadUnusedAssets();
			}
		}
		poolContent.m_poolState &= ~PoolContent.PoolState.Initialised;
	}

	public void CullPool()
	{
		for (int i = 0; i < m_poolContent.Count; i++)
		{
			PoolIdentifier identifier = m_poolContent[i].m_identifier;
			if (IsInstanceCullingRequired(identifier))
			{
				CullExcessiveInstances(identifier);
			}
		}
	}

	public void CullPool(PoolIdentifier poolIdentifier)
	{
		if (IsInstanceCullingRequired(poolIdentifier))
		{
			CullExcessiveInstances(poolIdentifier);
		}
	}

	public void DespawnPool()
	{
		for (int i = 0; i < m_poolContent.Count; i++)
		{
			DespawnPool(m_poolContent[i].m_identifier);
		}
	}

	public void DespawnPool(PoolIdentifier poolIdentifier)
	{
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		for (int i = 0; i < poolContent.m_instances.Count; i++)
		{
			if ((poolContent.m_instanceState[i] & PoolContent.InstanceState.Spawned) != 0)
			{
				SetInstanceSpawnState(poolIdentifier, i, false);
			}
		}
	}

	public PoolIdentifier GetPool(string poolName)
	{
		for (int i = 0; i < m_poolContent.Count; i++)
		{
			if (string.Equals(poolName, m_poolProperties[i].m_poolName, StringComparison.OrdinalIgnoreCase))
			{
				return m_poolContent[i].m_identifier;
			}
		}
		return null;
	}

	public GameObject Spawn(PoolIdentifier poolIdentifier)
	{
		if (!IsPrefabPoolPrepared(poolIdentifier))
		{
			return null;
		}
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		PoolProperties poolProperties = m_poolProperties[poolIdentifier.Index];
		GameObject gameObject = SpawnFreeInstance(poolIdentifier);
		if (gameObject == null)
		{
			bool flag = poolContent.m_instances.Count < poolProperties.m_maximumSize;
			bool flag2 = (poolProperties.m_behaviour & PoolProperties.Behaviour.ExpandIfFull) != 0;
			if (flag || flag2)
			{
				if (!flag2 || !flag)
				{
				}
				gameObject = SpawnNewInstance(poolIdentifier);
			}
			else if ((poolProperties.m_behaviour & PoolProperties.Behaviour.CycleUsed) != 0)
			{
				gameObject = SpawnOldestInstance(poolIdentifier);
			}
		}
		return gameObject;
	}

	public bool Despawn(GameObject instance)
	{
		return Despawn(instance, 0f);
	}

	public bool Despawn(PoolIdentifier poolIdentifier, GameObject instance)
	{
		return Despawn(poolIdentifier, instance, 0f);
	}

	public bool Despawn(GameObject instance, float despawnDelay)
	{
		if (instance == null)
		{
			return false;
		}
		int value;
		if (m_objectLookup.TryGetValue(instance, out value))
		{
			int index = (value >> 16) & 0xFFFF;
			int instanceIndex = value & 0xFFFF;
			PoolContent poolContent = m_poolContent[index];
			if (despawnDelay == 0f)
			{
				SetInstanceSpawnState(poolContent.m_identifier, instanceIndex, false);
			}
			else
			{
				StartCoroutine(DelayInstanceDespawn(poolContent.m_identifier, instanceIndex, despawnDelay));
			}
			return true;
		}
		return false;
	}

	public bool Despawn(PoolIdentifier poolIdentifier, GameObject instance, float despawnDelay)
	{
		if (!IsPrefabPoolPrepared(poolIdentifier))
		{
			return false;
		}
		if (instance == null)
		{
			return false;
		}
		int value;
		if (m_objectLookup.TryGetValue(instance, out value))
		{
			int num = (value >> 16) & 0xFFFF;
			int instanceIndex = value & 0xFFFF;
			if (num == poolIdentifier.Index)
			{
				if (despawnDelay == 0f)
				{
					SetInstanceSpawnState(poolIdentifier, instanceIndex, false);
				}
				else
				{
					StartCoroutine(DelayInstanceDespawn(poolIdentifier, instanceIndex, despawnDelay));
				}
				return true;
			}
		}
		return false;
	}

	public SpawnState GetState(GameObject instance)
	{
		int value;
		if (m_objectLookup.TryGetValue(instance, out value))
		{
			int index = (value >> 16) & 0xFFFF;
			int index2 = value & 0xFFFF;
			PoolContent poolContent = m_poolContent[index];
			return ((poolContent.m_instanceState[index2] & PoolContent.InstanceState.Spawned) == 0) ? SpawnState.Despawned : SpawnState.Spawned;
		}
		return SpawnState.Unknown;
	}

	public SpawnState GetState(PoolIdentifier poolIdentifier, GameObject instance)
	{
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		for (int i = 0; i < poolContent.m_instances.Count; i++)
		{
			if (!(poolContent.m_instances[i] != instance))
			{
				return ((poolContent.m_instanceState[i] & PoolContent.InstanceState.Spawned) == 0) ? SpawnState.Despawned : SpawnState.Spawned;
			}
		}
		return SpawnState.Unknown;
	}

	private void Start()
	{
		ValidatePoolProperties();
		InitialisePoolContentsList();
		if (m_initialisationPoint == InitialisationPoint.SceneLoaded)
		{
			for (int i = 0; i < m_poolProperties.Count; i++)
			{
				InitialisePoolContent(m_poolContent[i].m_identifier);
			}
		}
		m_timeLastFrame = Time.realtimeSinceStartup;
	}

	private void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		m_independentDelta = realtimeSinceStartup - m_timeLastFrame;
		m_independentDelta = Mathf.Clamp(m_independentDelta, 0f, 1f);
		m_timeLastFrame = realtimeSinceStartup;
	}

	private GameObject SpawnFreeInstance(PoolIdentifier poolIdentifier)
	{
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		int num = poolContent.m_instanceState.FindIndex((PoolContent.InstanceState entry) => (entry & PoolContent.InstanceState.Spawned) == 0);
		if (num == -1)
		{
			return null;
		}
		SetInstanceSpawnState(poolIdentifier, num, true);
		return poolContent.m_instances[num];
	}

	private GameObject SpawnNewInstance(PoolIdentifier poolIdentifier)
	{
		int num = AddInstanceToPool(poolIdentifier);
		SetInstanceSpawnState(poolIdentifier, num, true);
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		return poolContent.m_instances[num];
	}

	private GameObject SpawnOldestInstance(PoolIdentifier poolIdentifier)
	{
		int num = -1;
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		for (int i = 0; i < poolContent.m_instances.Count; i++)
		{
			if ((poolContent.m_instanceState[i] & PoolContent.InstanceState.Spawned) == 0)
			{
				continue;
			}
			if (num == -1)
			{
				num = i;
				continue;
			}
			long num2 = poolContent.m_birthTime[num];
			long num3 = poolContent.m_birthTime[i];
			if (num3 < num2)
			{
				num = i;
			}
		}
		if (num != -1)
		{
			SetInstanceSpawnState(poolIdentifier, num, true);
		}
		return (num != -1) ? poolContent.m_instances[num] : null;
	}

	private void SetInstanceSpawnState(PoolIdentifier poolIdentifier, int instanceIndex, bool spawned)
	{
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		PoolProperties poolProperties = m_poolProperties[poolContent.m_identifier.Index];
		if (spawned)
		{
			poolContent.m_instanceState[instanceIndex] |= PoolContent.InstanceState.Spawned;
			poolContent.m_birthTime[instanceIndex] = DateTime.Now.Ticks;
			poolContent.m_instances[instanceIndex].SetActive(true);
		}
		else
		{
			poolContent.m_instanceState[instanceIndex] &= ~PoolContent.InstanceState.Spawned;
			if (!poolProperties.m_keepObjectsEnabled)
			{
				poolContent.m_instances[instanceIndex].SetActive(false);
			}
			if ((poolProperties.m_behaviour & PoolProperties.Behaviour.ExternalOwnership) == 0)
			{
				poolContent.m_instances[instanceIndex].transform.parent = base.transform;
			}
			if ((poolProperties.m_behaviour & PoolProperties.Behaviour.AutomaticCulling) != 0 && (poolContent.m_poolState & PoolContent.PoolState.Culling) == 0 && IsInstanceCullingRequired(poolIdentifier))
			{
				if (poolProperties.m_cullDelay == 0f)
				{
					CullExcessiveInstances(poolIdentifier);
				}
				else
				{
					StartCoroutine(DelayInstanceCulling(poolIdentifier));
				}
			}
		}
		poolContent.m_instanceState[instanceIndex] &= ~PoolContent.InstanceState.DelayedDespawning;
	}

	private int AddInstanceToPool(PoolIdentifier poolIdentifier)
	{
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		PoolProperties poolProperties = m_poolProperties[poolContent.m_identifier.Index];
		GameObject prefab = poolProperties.m_prefab;
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		gameObject.transform.parent = base.transform;
		gameObject.gameObject.SetActive(poolProperties.m_keepObjectsEnabled);
		string text = string.Format("{0} (via '{1}')", poolProperties.m_poolName, base.name);
		gameObject.gameObject.name = text;
		poolContent.m_instances.Add(gameObject);
		poolContent.m_birthTime.Add(0L);
		poolContent.m_instanceState.Add((PoolContent.InstanceState)0);
		int value = (poolIdentifier.Index << 16) | (poolContent.m_instances.Count - 1);
		m_objectLookup.Add(gameObject, value);
		return poolContent.m_instances.Count - 1;
	}

	private void CullExcessiveInstances(PoolIdentifier poolIdentifer)
	{
		PoolProperties poolProperties = m_poolProperties[poolIdentifer.Index];
		PoolContent poolContent = m_poolContent[poolIdentifer.Index];
		poolContent.m_poolState &= ~PoolContent.PoolState.Culling;
		int num = poolContent.m_instances.Count - poolProperties.m_cullSize;
		if (num <= 0)
		{
			return;
		}
		int num2 = poolContent.m_instances.Count - 1;
		int num3 = 0;
		while (num2 >= 0 && num3 < num)
		{
			if ((poolContent.m_instanceState[num2] & PoolContent.InstanceState.Spawned) == 0)
			{
				m_objectLookup.Remove(poolContent.m_instances[num2]);
				UnityEngine.Object.Destroy(poolContent.m_instances[num2]);
				poolContent.m_birthTime.RemoveAt(num2);
				poolContent.m_instances.RemoveAt(num2);
				poolContent.m_instanceState.RemoveAt(num2);
				num3++;
			}
			num2--;
		}
	}

	private void ValidatePoolProperties()
	{
		int num = 0;
		int num2 = 0;
		foreach (PoolProperties poolProperty in m_poolProperties)
		{
			if (poolProperty.m_poolName == null)
			{
				num++;
			}
			if ((poolProperty.m_behaviour & PoolProperties.Behaviour.ExpandIfFull) == 0 && poolProperty.m_maximumSize == 0)
			{
				num2++;
			}
		}
		if (num != 0)
		{
		}
		if (num2 == 0)
		{
		}
	}

	private void InitialisePoolContentsList()
	{
		m_poolContent = new List<PoolContent>(m_poolProperties.Count);
		m_objectLookup = new Dictionary<GameObject, int>();
		for (int i = 0; i < m_poolProperties.Count; i++)
		{
			m_poolContent.Add(new PoolContent(i));
		}
	}

	private void InitialisePoolContent(PoolIdentifier poolIdentifier)
	{
		PoolProperties poolProperties = m_poolProperties[poolIdentifier.Index];
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		if ((poolContent.m_poolState & PoolContent.PoolState.Initialised) != 0)
		{
			return;
		}
		if (poolProperties.m_poolSource == PoolProperties.Source.Resource && !string.IsNullOrEmpty(poolProperties.m_resourceName))
		{
			poolProperties.m_prefab = Resources.Load(poolProperties.m_resourceName) as GameObject;
		}
		else if (poolProperties.m_poolSource == PoolProperties.Source.AssetBundle && !string.IsNullOrEmpty(poolProperties.m_resourceName))
		{
			StartCoroutine(InitialisePoolContentAssetBundle(poolIdentifier));
			return;
		}
		if (poolProperties.m_prefab == null)
		{
			return;
		}
		int initialSize = poolProperties.m_initialSize;
		poolContent.m_instances = new List<GameObject>(initialSize);
		poolContent.m_birthTime = new List<long>(initialSize);
		poolContent.m_instanceState = new List<PoolContent.InstanceState>(initialSize);
		for (int i = 0; i < initialSize; i++)
		{
			AddInstanceToPool(poolIdentifier);
		}
		if ((poolProperties.m_behaviour & PoolProperties.Behaviour.ActiveForOneFrame) != 0)
		{
			for (int j = 0; j < poolContent.m_instances.Count; j++)
			{
				poolContent.m_instances[j].SetActive(true);
				if (!poolProperties.m_keepObjectsEnabled)
				{
					StartCoroutine(DisableInstanceNextFrame(poolContent.m_instances[j]));
				}
			}
		}
		poolContent.m_poolState |= PoolContent.PoolState.Initialised;
	}

	private IEnumerator DisableInstanceNextFrame(GameObject go)
	{
		yield return null;
		go.SetActive(false);
	}

	private IEnumerator InitialisePoolContentAssetBundle(PoolIdentifier poolIdentifier)
	{
		PoolProperties thisProperties = m_poolProperties[poolIdentifier.Index];
		PoolContent thisContent = m_poolContent[poolIdentifier.Index];
		AssetHandle assetHandle = AssetManager.LoadAsset(thisProperties.m_resourceName, null, typeof(GameObject));
		if (assetHandle == null)
		{
			yield break;
		}
		while (!assetHandle.IsReady)
		{
			yield return null;
		}
		thisProperties.m_prefab = assetHandle.Asset as GameObject;
		assetHandle.ClearAsset(false);
		if (!(thisProperties.m_prefab == null))
		{
			int initalInstanceCount = thisProperties.m_initialSize;
			thisContent.m_instances = new List<GameObject>(initalInstanceCount);
			thisContent.m_birthTime = new List<long>(initalInstanceCount);
			thisContent.m_instanceState = new List<PoolContent.InstanceState>(initalInstanceCount);
			for (int i = 0; i < initalInstanceCount; i++)
			{
				AddInstanceToPool(poolIdentifier);
			}
			thisContent.m_poolState |= PoolContent.PoolState.Initialised;
		}
	}

	private bool IsInstanceCullingRequired(PoolIdentifier poolIdentifier)
	{
		PoolProperties poolProperties = m_poolProperties[poolIdentifier.Index];
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		if (poolContent.m_instances.Count <= poolProperties.m_cullSize)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < poolContent.m_instanceState.Count; i++)
		{
			if ((poolContent.m_instanceState[i] & PoolContent.InstanceState.Spawned) != 0)
			{
				num++;
			}
		}
		if (num > poolProperties.m_cullSize)
		{
			return false;
		}
		return true;
	}

	private bool IsPrefabPoolPrepared(PoolIdentifier poolIdentifier)
	{
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		if ((poolContent.m_poolState & PoolContent.PoolState.Initialised) == 0 && m_initialisationPoint == InitialisationPoint.OnFirstUse)
		{
			InitialisePoolContent(poolIdentifier);
		}
		return (poolContent.m_poolState & PoolContent.PoolState.Initialised) != 0;
	}

	private IEnumerator DelayInstanceDespawn(PoolIdentifier poolIdentifier, int instanceIndex, float despawnDelay)
	{
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		PoolProperties poolProperties = m_poolProperties[poolIdentifier.Index];
		poolContent.m_instanceState[instanceIndex] |= PoolContent.InstanceState.DelayedDespawning;
		bool ignoreTimeScale;
		for (float timePassed = 0f; timePassed < despawnDelay; timePassed += ((!ignoreTimeScale) ? Time.deltaTime : m_independentDelta))
		{
			if ((poolContent.m_instanceState[instanceIndex] & PoolContent.InstanceState.DelayedDespawning) != 0)
			{
				yield return null;
				ignoreTimeScale = (((poolProperties.m_behaviour & PoolProperties.Behaviour.IgnoreTimeScale) != 0) ? true : false);
				continue;
			}
			yield break;
		}
		SetInstanceSpawnState(poolIdentifier, instanceIndex, false);
	}

	private IEnumerator DelayInstanceCulling(PoolIdentifier poolIdentifier)
	{
		PoolContent poolContent = m_poolContent[poolIdentifier.Index];
		PoolProperties poolProperties = m_poolProperties[poolIdentifier.Index];
		poolContent.m_poolState |= PoolContent.PoolState.Culling;
		bool ignoreTimeScale;
		for (float timePassed = 0f; timePassed < poolProperties.m_cullDelay; timePassed += ((!ignoreTimeScale) ? Time.deltaTime : m_independentDelta))
		{
			if ((poolContent.m_poolState & PoolContent.PoolState.Culling) != 0)
			{
				yield return null;
				ignoreTimeScale = (((poolProperties.m_behaviour & PoolProperties.Behaviour.IgnoreTimeScale) != 0) ? true : false);
				continue;
			}
			yield break;
		}
		if (IsInstanceCullingRequired(poolIdentifier))
		{
			CullExcessiveInstances(poolIdentifier);
		}
	}
}
