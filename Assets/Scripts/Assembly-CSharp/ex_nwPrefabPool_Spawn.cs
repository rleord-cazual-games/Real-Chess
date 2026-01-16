using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ex_nwPrefabPool_Spawn : MonoBehaviour
{
	private void Start()
	{
		nwPrefabPool component = GetComponent<nwPrefabPool>();
		component.InitialisePool();
		StartCoroutine(CycleSpawnPoolSpawning(component, "Fixed Prefab Pool", 0.6f, false));
		StartCoroutine(CycleSpawnPoolSpawning(component, "Infinite Prefab Pool", 0.6f, false));
		StartCoroutine(CycleSpawnPoolSpawning(component, "Cycled Prefab Pool", 0.7f, true));
		StartCoroutine(CycleSpawnPoolSpawning(component, "Resource Prefab Pool", 0.5f, false));
		StartCoroutine(CycleSpawnPoolDelayedSpawn(component));
		StartCoroutine(CycleSpawnPoolCulling(component));
	}

	private void PositionGuiTexture(GameObject instance)
	{
		if (!(instance == null))
		{
			GUITexture component = instance.GetComponent<GUITexture>();
			Vector3 position = component.transform.position;
			position.x = Random.Range(0f, 1f);
			position.y = Random.Range(0f, 1f);
			component.transform.position = position;
		}
	}

	private IEnumerator CycleSpawnPoolSpawning(nwPrefabPool prefabPool, string poolName, float spawnChance, bool reparentInstance)
	{
		yield return null;
		List<GameObject> spawnedList = new List<GameObject>();
		nwPrefabPool.PoolIdentifier poolIdentifier = prefabPool.GetPool(poolName);
		float resetTime = 0f;
		while (true)
		{
			float waitTime = Random.Range(0.05f, 0.4f);
			yield return new WaitForSeconds(waitTime);
			if ((Random.value <= spawnChance) ? true : false)
			{
				GameObject gameObject = prefabPool.Spawn(poolIdentifier);
				if (gameObject != null)
				{
					spawnedList.Add(gameObject);
					PositionGuiTexture(gameObject);
					if (reparentInstance)
					{
						gameObject.transform.parent = null;
					}
				}
			}
			else if (spawnedList.Count != 0)
			{
				int index = Random.Range(0, spawnedList.Count - 1);
				GameObject instance = spawnedList[index];
				prefabPool.Despawn(instance);
				spawnedList.RemoveAt(index);
			}
			resetTime += Time.deltaTime + waitTime;
			if (!(resetTime >= 4f))
			{
				continue;
			}
			foreach (GameObject item in spawnedList)
			{
				prefabPool.Despawn(item);
			}
			spawnedList.Clear();
			prefabPool.ResetPool(poolIdentifier);
			yield return new WaitForSeconds(1f);
			prefabPool.InitialisePool(poolIdentifier);
			resetTime = 0f;
			yield return new WaitForSeconds(1f);
		}
	}

	private IEnumerator CycleSpawnPoolDelayedSpawn(nwPrefabPool prefabPool)
	{
		yield return null;
		nwPrefabPool.PoolIdentifier poolIdentifier = prefabPool.GetPool("Delayed Prefab Pool");
		while (true)
		{
			GameObject spawnedInstance = prefabPool.Spawn(poolIdentifier);
			PositionGuiTexture(spawnedInstance);
			prefabPool.Despawn(spawnedInstance, 2f);
			do
			{
				yield return null;
				spawnedInstance = prefabPool.Spawn(poolIdentifier);
			}
			while (spawnedInstance == null);
			prefabPool.Despawn(spawnedInstance);
		}
	}

	private IEnumerator CycleSpawnPoolCulling(nwPrefabPool prefabPool)
	{
		yield return null;
		nwPrefabPool.PoolIdentifier poolIdentifier = prefabPool.GetPool("Culled Prefab Pool");
		while (true)
		{
			prefabPool.DespawnPool(poolIdentifier);
			yield return new WaitForSeconds(3f);
			List<GameObject> spawnedList = new List<GameObject>();
			for (int i = 0; i < 10; i++)
			{
				GameObject gameObject = prefabPool.Spawn(poolIdentifier);
				spawnedList.Add(gameObject);
				PositionGuiTexture(gameObject);
			}
			yield return new WaitForSeconds(3f);
			for (int j = 0; j < spawnedList.Count; j++)
			{
				if (j % 4 != 0)
				{
					prefabPool.Despawn(poolIdentifier, spawnedList[j]);
				}
			}
			yield return new WaitForSeconds(5f);
		}
	}
}
