using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[AddComponentMenu("Mesh/Combine Children")]
public class CombineChildrenExtended : MonoBehaviour
{
	public int frameToWait;

	public bool generateTriangleStrips = true;

	public bool combineOnStart = true;

	public bool destroyAfterOptimized;

	public bool castShadow = true;

	public bool receiveShadow = true;

	public bool keepLayer = true;

	public bool addMeshCollider;

	private void Start()
	{
	}

	private IEnumerator CombineLate()
	{
		for (int i = 0; i < frameToWait; i++)
		{
			yield return 0;
		}
	}

	[ContextMenu("Combine Now")]
	public void Combine(string path)
	{
		Component[] componentsInChildren = GetComponentsInChildren(typeof(MeshFilter), true);
		Matrix4x4 worldToLocalMatrix = base.transform.worldToLocalMatrix;
		Hashtable[] array = new Hashtable[32];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			MeshFilter meshFilter = (MeshFilter)componentsInChildren[i];
			Renderer component = componentsInChildren[i].GetComponent<Renderer>();
			CombineInstance combineInstance = new CombineInstance
			{
				mesh = meshFilter.sharedMesh
			};
			if (!(component != null) || !component.enabled || !(combineInstance.mesh != null))
			{
				continue;
			}
			combineInstance.transform = worldToLocalMatrix * meshFilter.transform.localToWorldMatrix;
			if (array[component.gameObject.layer] == null)
			{
				array[component.gameObject.layer] = new Hashtable();
			}
			Hashtable hashtable = array[component.gameObject.layer];
			Material[] sharedMaterials = component.sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				combineInstance.subMeshIndex = Math.Min(j, combineInstance.mesh.subMeshCount - 1);
				ArrayList arrayList = (ArrayList)hashtable[sharedMaterials[j]];
				if (arrayList != null)
				{
					arrayList.Add(combineInstance);
					continue;
				}
				arrayList = new ArrayList();
				arrayList.Add(combineInstance);
				hashtable.Add(sharedMaterials[j], arrayList);
			}
			if (Application.isPlaying && destroyAfterOptimized && combineOnStart)
			{
				UnityEngine.Object.Destroy(component.gameObject);
			}
			else if (destroyAfterOptimized)
			{
				UnityEngine.Object.DestroyImmediate(component.gameObject);
			}
			else
			{
				component.enabled = false;
			}
		}
		for (int k = 0; k < 32; k++)
		{
			Hashtable hashtable2 = array[k];
			if (hashtable2 == null)
			{
				continue;
			}
			foreach (DictionaryEntry item in hashtable2)
			{
				ArrayList arrayList2 = (ArrayList)item.Value;
				CombineInstance[] combine = (CombineInstance[])arrayList2.ToArray(typeof(CombineInstance));
				GameObject gameObject = new GameObject("Combined mesh");
				if (keepLayer)
				{
					gameObject.layer = k;
				}
				gameObject.transform.parent = base.transform;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.AddComponent(typeof(MeshFilter));
				gameObject.AddComponent<MeshRenderer>();
				gameObject.GetComponent<Renderer>().material = (Material)item.Key;
				MeshFilter meshFilter2 = (MeshFilter)gameObject.GetComponent(typeof(MeshFilter));
				Mesh mesh = new Mesh();
				mesh.CombineMeshes(combine, true, true);
				if (Application.isPlaying)
				{
					meshFilter2.mesh = mesh;
				}
				else
				{
					meshFilter2.sharedMesh = mesh;
				}
				gameObject.GetComponent<Renderer>().shadowCastingMode = (castShadow ? ShadowCastingMode.On : ShadowCastingMode.Off);
				gameObject.GetComponent<Renderer>().receiveShadows = receiveShadow;
				if (addMeshCollider)
				{
					gameObject.AddComponent<MeshCollider>();
				}
			}
		}
	}

	[ContextMenu("Save mesh as asset")]
	private void SaveMeshAsAsset()
	{
	}
}
