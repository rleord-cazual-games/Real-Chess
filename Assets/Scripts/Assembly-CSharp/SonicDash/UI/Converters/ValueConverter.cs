using UnityEngine;

namespace SonicDash.UI.Converters
{
	public abstract class ValueConverter<T> : MonoBehaviour
	{
		private T m_output = default(T);

		public T Output
		{
			get
			{
				m_output = Calculate();
				return m_output;
			}
			set
			{
			}
		}

		public abstract T Calculate();
	}
}
