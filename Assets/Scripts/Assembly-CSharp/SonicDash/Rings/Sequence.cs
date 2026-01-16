using UnityEngine;

namespace SonicDash.Rings
{
	public class Sequence : MonoBehaviour
	{
		[SerializeField]
		private Ring.Type m_type = Ring.Type.Blue;

		public Ring.Type Type
		{
			get
			{
				return m_type;
			}
		}
	}
}
