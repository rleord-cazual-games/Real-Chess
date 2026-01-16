using System.Collections.Generic;
using SonicDash;
using UnityEngine;

public sealed class BoundsExtender : MonoBehaviour
{
	public Vector3 m_boundsExtension = new Vector3(0f, 0f, 0f);

	public void ExtendBounds(List<Mesh> meshes)
	{
		Mesh sharedMesh = GetComponent<MeshFilter>().sharedMesh;
		if (sharedMesh == null)
		{
			sharedMesh = GetComponent<SkinnedMeshRenderer>().sharedMesh;
		}
		if (!(sharedMesh != null) || meshes.Contains(sharedMesh))
		{
			return;
		}
		meshes.Add(sharedMesh);
		Bounds bounds = sharedMesh.bounds;
		Bounds bounds2 = default(Bounds);
		Vector3 vector = m_boundsExtension * 0.5f;
		Vector3 vector2 = bounds.min - vector;
		Vector3 vector3 = bounds.max + vector;
		bounds2.SetMinMax(vector2, vector3);
		sharedMesh.bounds = bounds2;
		if ((SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.HighEndScenics) || SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.LowEndScenics)) && SupportedFeatures.IsBatchingAndCombiningSupported() && sharedMesh.isReadable && sharedMesh.vertices != null)
		{
			List<Vector3> list = new List<Vector3>(sharedMesh.vertices);
			list.Add(vector2);
			list.Add(vector3);
			sharedMesh.vertices = list.ToArray();
			for (int i = 0; i < sharedMesh.subMeshCount; i++)
			{
				List<int> list2 = new List<int>(sharedMesh.GetTriangles(i));
				list2.Add(list.Count - 1);
				list2.Add(list.Count - 2);
				list2.Add(list.Count - 1);
				sharedMesh.SetTriangles(list2.ToArray(), i);
			}
		}
	}
}
