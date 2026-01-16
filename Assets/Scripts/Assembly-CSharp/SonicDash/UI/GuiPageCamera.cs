using System.Collections.Generic;
using UnityEngine;

namespace SonicDash.UI
{
	[RequireComponent(typeof(Camera))]
	public class GuiPageCamera : MonoBehaviour
	{
		private static Dictionary<string, Camera> s_cameraRegistry = new Dictionary<string, Camera>();

		public static Camera GetCameraFromTag(string tag)
		{
			Camera value;
			s_cameraRegistry.TryGetValue(tag, out value);
			return value;
		}

		private void Awake()
		{
			Camera component = GetComponent<Camera>();
			if (component != null)
			{
				if (s_cameraRegistry.ContainsKey(base.gameObject.tag))
				{
					Object.Destroy(base.gameObject);
				}
				else
				{
					s_cameraRegistry.Add(base.gameObject.tag, component);
				}
			}
		}
	}
}
