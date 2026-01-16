using System.Linq;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Cameras
{
	[RequireComponent(typeof(Camera))]
	public class CameraDrawDistanceConfiguration : MonoBehaviour
	{
		[SerializeField]
		[BitMaskNonFlags(typeof(SupportedDevices.Type))]
		public BitFlags32 m_supportedDevices = BitFlags32.AllSelectedNonFlags<SupportedDevices.Type>();

		[SerializeField]
		private float[] m_drawDistances = Enumerable.Repeat(1000f, 32).ToArray();

		[SerializeField]
		private float m_farClipPlane = 200f;

		private void Start()
		{
			if (m_supportedDevices.isIndexSet((int)SupportedDevices.getCurrentDeviceType()))
			{
				Camera component = GetComponent<Camera>();
				component.layerCullDistances = m_drawDistances;
				component.farClipPlane = m_farClipPlane;
				if (SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.SkyboxEnabled) || SupportedDevices.getCurrentDeviceType() == SupportedDevices.Type.iPhone4 || SupportedDevices.getCurrentDeviceType() == SupportedDevices.Type.AndroidUltraLo)
				{
					component.clearFlags = CameraClearFlags.Color;
				}
				else
				{
					component.clearFlags = CameraClearFlags.Skybox;
				}
			}
		}
	}
}
