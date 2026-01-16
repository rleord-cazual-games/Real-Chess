using System;
using System.Collections.Generic;
using SonicDash.Cameras;
using UnityEngine;

namespace SonicDash.Rings
{
	public class Render : MonoBehaviour
	{
		public enum Mode
		{
			Batched = 0,
			Immediate = 1
		}

		private static readonly Quaternion RingOrientation;

		private const int AnimationSheetDimensions = 8;

		private const int AnimationSheetRingRows = 2;

		private const float AnimationSheetFrameSize = 0.125f;

		private const int AnimationSheetFrames = 16;

		private static Camera s_activeCamera;

		private static int[] s_animationFrame;

		private static float[] s_animationTime;

		private static Vector2[][] s_animationUvs;

		private static Mesh[] s_ringMeshes;

		private static Material s_ringMaterial;

		private static List<Ring> s_ringSequence;

		private static int s_layerIndex;

		private static Mesh s_meshToRender;

		private const int s_maximumRingsToRender = 400;

		private static Vector3[] s_meshVertices;

		private static Vector2[] s_meshUvs;

		private static Color[] s_meshColors;

		[SerializeField]
		private Mesh m_ringMesh;

		[SerializeField]
		private Material m_ringMaterial;

		static Render()
		{
			RingOrientation = Quaternion.Euler(90f, 0f, 0f);
			s_activeCamera = null;
			s_animationFrame = null;
			s_animationTime = null;
			s_animationUvs = null;
			s_ringMeshes = null;
			s_ringMaterial = null;
			s_ringSequence = null;
			s_layerIndex = -1;
			s_meshToRender = null;
			s_meshVertices = null;
			s_meshUvs = null;
			s_meshColors = null;
			s_ringSequence = new List<Ring>(400);
			s_animationFrame = new int[Ring.TypeLength];
			s_animationTime = new float[Ring.TypeLength];
			s_animationUvs = new Vector2[Ring.TypeLength][];
			s_ringMeshes = new Mesh[Ring.TypeLength];
			for (int i = 0; i < Ring.TypeLength; i++)
			{
				s_animationUvs[i] = new Vector2[4];
			}
		}

		public static void SetMaterialAndMesh(Material ringMaterial, Mesh ringMesh)
		{
			s_ringMaterial = ringMaterial;
			for (int i = 0; i < Ring.TypeLength; i++)
			{
				s_ringMeshes[i] = new Mesh();
				s_ringMeshes[i].vertices = ringMesh.vertices;
				s_ringMeshes[i].triangles = ringMesh.triangles;
				s_ringMeshes[i].uv = ringMesh.uv;
				s_ringMeshes[i].colors = ringMesh.colors;
			}
			s_meshToRender = new Mesh();
			s_meshVertices = new Vector3[400 * ringMesh.vertices.Length * 2];
			s_meshUvs = new Vector2[400 * ringMesh.vertices.Length * 2];
			s_meshColors = new Color[400 * ringMesh.colors.Length * 2];
			int[] array = new int[400 * ringMesh.triangles.Length * 2];
			for (int j = 0; j < 800; j++)
			{
				int num = j * ringMesh.vertices.Length;
				for (int k = 0; k < ringMesh.triangles.Length; k++)
				{
					array[j * ringMesh.triangles.Length + k] = ringMesh.triangles[k] + num;
				}
			}
			s_meshToRender.vertices = s_meshVertices;
			s_meshToRender.uv2 = s_meshUvs;
			s_meshToRender.colors = s_meshColors;
			s_meshToRender.SetTriangles(array, 0);
			s_meshToRender.bounds = new Bounds(Vector3.zero, Vector3.one * float.MaxValue);
		}

		public static void AddSequence(Ring[] ringSequence)
		{
			for (int i = 0; i < ringSequence.Length; i++)
			{
				AddRing(ringSequence[i]);
			}
		}

		public static void AddRing(Ring ring)
		{
			Vector3 forward = Vector3.forward;
			float num = float.MinValue;
			if (Application.isPlaying && CameraController.Instance != null)
			{
				forward = CameraController.Instance.MainCamera.transform.forward;
				num = Vector3.Dot(forward, CameraController.Instance.MainCamera.transform.position);
			}
			ring.ZValueForSorting = Vector3.Dot(forward, ring.Position);
			if (!(ring.ZValueForSorting < num))
			{
				int num2 = s_ringSequence.BinarySearch(ring, ring);
				if (num2 < 0)
				{
					s_ringSequence.Insert(~num2, ring);
				}
				else if (num2 >= s_ringSequence.Count)
				{
					s_ringSequence.Add(ring);
				}
				else
				{
					s_ringSequence.Insert(num2, ring);
				}
			}
		}

		public static void RenderSequences(Mode renderMode)
		{
			UpdateCurrentCamera();
			if ((s_activeCamera == null && renderMode == Mode.Batched) || s_ringMaterial == null || s_ringMeshes[0] == null)
			{
				return;
			}
			for (int i = 0; i < Ring.TypeLength; i++)
			{
				UpdateTextureFrame((Ring.Type)i, renderMode);
			}
			Vector3[] scale = Settings.Scale;
			if (s_layerIndex == -1)
			{
				s_layerIndex = LayerMask.NameToLayer("Powerup");
			}
			Camera camera = ((!(CameraController.Instance != null)) ? null : CameraController.Instance.MainCamera);
			int num = Math.Min(s_ringSequence.Count - 1, 399);
			for (int num2 = num; num2 >= 0; num2--)
			{
				if (s_ringSequence[num2].Active)
				{
					int ringType = (int)s_ringSequence[num2].RingType;
					if (renderMode == Mode.Batched)
					{
						Vector3 forward = s_activeCamera.transform.position - s_ringSequence[num2].Position;
						Quaternion q = Quaternion.LookRotation(forward, Vector3.up);
						q *= RingOrientation;
						if (camera != null)
						{
							Graphics.DrawMesh(s_ringMeshes[ringType], Matrix4x4.TRS(s_ringSequence[num2].Position, q, scale[ringType]), s_ringMaterial, s_layerIndex, camera, 0, null, false, false);
						}
						else
						{
							Graphics.DrawMesh(s_ringMeshes[ringType], Matrix4x4.TRS(s_ringSequence[num2].Position, q, scale[ringType]), s_ringMaterial, 0);
						}
					}
					else if (Camera.current != null)
					{
						Vector3 forward2 = Camera.current.transform.position - s_ringSequence[num2].Position;
						if (!(forward2.sqrMagnitude > 5000f))
						{
							Quaternion q2 = Quaternion.LookRotation(forward2, Vector3.up);
							q2 *= RingOrientation;
							s_ringMaterial.SetPass(0);
							Graphics.DrawMeshNow(s_ringMeshes[ringType], Matrix4x4.TRS(s_ringSequence[num2].Position, q2, scale[ringType]));
						}
					}
				}
			}
			s_ringSequence.Clear();
		}

		private static void RenderSequences()
		{
			if (MonoSingleton<GameFlow>.Instance == null || !MonoSingleton<GameFlow>.Instance.RunInProgress)
			{
				return;
			}
			Vector3[] vertices = s_ringMeshes[0].vertices;
			int num = Math.Min(s_ringSequence.Count - 1, 399);
			int i = 0;
			Camera camera = ((!(CameraController.Instance != null)) ? null : CameraController.Instance.MainCamera);
			if (s_layerIndex == -1)
			{
				s_layerIndex = LayerMask.NameToLayer("Powerup");
			}
			for (int num2 = num; num2 >= 0; num2--)
			{
				if (s_ringSequence[num2].Active)
				{
					int ringType = (int)s_ringSequence[num2].RingType;
					Vector3 forward = s_activeCamera.transform.position - s_ringSequence[num2].Position;
					Quaternion q = Quaternion.LookRotation(forward, Vector3.up);
					q *= RingOrientation;
					Matrix4x4 matrix4x = Matrix4x4.TRS(s_ringSequence[num2].Position, q, Settings.Scale[ringType]);
					for (int j = 0; j < vertices.Length; j++)
					{
						s_meshUvs[i] = s_animationUvs[ringType][j];
						s_meshVertices[i] = matrix4x.MultiplyPoint3x4(vertices[j]);
						s_meshColors[i] = Color.white;
						i++;
					}
				}
			}
			Vector3 zero = Vector3.zero;
			for (; i < s_meshVertices.Length; i++)
			{
				s_meshVertices[i] = zero;
			}
			s_meshToRender.vertices = s_meshVertices;
			s_meshToRender.uv = s_meshUvs;
			s_meshToRender.colors = s_meshColors;
			Graphics.DrawMesh(s_meshToRender, Matrix4x4.identity, s_ringMaterial, s_layerIndex, camera, 0, null, false, false);
		}

		public static void ClearSequence()
		{
			s_ringSequence.Clear();
		}

		private void Start()
		{
			SetMaterialAndMesh(m_ringMaterial, m_ringMesh);
		}

		private void Update()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			UpdateCurrentCamera();
			if (!(s_activeCamera == null) && !(s_ringMaterial == null) && !(s_ringMeshes[0] == null))
			{
				for (int i = 0; i < Ring.TypeLength; i++)
				{
					UpdateTextureFrame((Ring.Type)i, Mode.Batched);
				}
				RenderSequences();
				s_ringSequence.Clear();
			}
		}

		private static void UpdateCurrentCamera()
		{
			if (!(s_activeCamera != null))
			{
				GameObject gameObject = GameObject.FindGameObjectWithTag("MainCamera");
				if (gameObject != null)
				{
					s_activeCamera = gameObject.GetComponent<Camera>();
				}
			}
		}

		private static void UpdateTextureFrame(Ring.Type type, Mode renderMode)
		{
			float num = 1f / Settings.AnimationSpeed[(int)type];
			if (renderMode == Mode.Batched)
			{
				s_animationTime[(int)type] += Time.deltaTime;
				if (s_animationTime[(int)type] >= num)
				{
					s_animationFrame[(int)type]++;
					if (s_animationFrame[(int)type] >= 16)
					{
						s_animationFrame[(int)type] = 0;
					}
					s_animationTime[(int)type] -= num;
				}
			}
			SetMeshTextureFrames(type);
		}

		private static void SetMeshTextureFrames(Ring.Type type)
		{
			int num = s_animationFrame[(int)type];
			float num2 = 0.125f * (float)(num % 8);
			float num3 = 0.125f * Mathf.Floor((float)num / 8f);
			num3 += (float)type * 0.25f;
			s_animationUvs[(int)type][0].x = num2;
			s_animationUvs[(int)type][0].y = num3;
			s_animationUvs[(int)type][1].x = num2 + 0.125f;
			s_animationUvs[(int)type][1].y = num3;
			s_animationUvs[(int)type][2].x = num2;
			s_animationUvs[(int)type][2].y = num3 + 0.125f;
			s_animationUvs[(int)type][3].x = num2 + 0.125f;
			s_animationUvs[(int)type][3].y = num3 + 0.125f;
			s_ringMeshes[(int)type].uv = s_animationUvs[(int)type];
		}
	}
}
