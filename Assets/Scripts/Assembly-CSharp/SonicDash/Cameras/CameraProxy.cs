using SonicDash.Constants;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Cameras
{
	public class CameraProxy : MonoBehaviour
	{
		[SerializeField]
		[Range(1f, 180f)]
		private float m_fieldOfView = 90f;

		[SerializeField]
		[BitMaskNonFlags(typeof(CharacterDefines.Type))]
		private BitFlags32 m_characterFilter;

		public bool isCharacterSupported(CharacterDefines.Type character)
		{
			return m_characterFilter.isIndexSet((int)character);
		}

		public float getFieldOfView()
		{
			return m_fieldOfView;
		}
	}
}
