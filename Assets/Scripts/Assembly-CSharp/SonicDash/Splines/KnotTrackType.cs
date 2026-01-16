using UnityEngine;

namespace SonicDash.Splines
{
	public class KnotTrackType : MonoBehaviour
	{
		public enum Type
		{
			Track = 0,
			Gap = 1
		}

		[SerializeField]
		public Type m_type;
	}
}
