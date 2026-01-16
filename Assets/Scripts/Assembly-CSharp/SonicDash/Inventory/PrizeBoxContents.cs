using UnityEngine;

namespace SonicDash.Inventory
{
	[RequireComponent(typeof(ABTesting))]
	public class PrizeBoxContents : MonoBehaviour
	{
		[SerializeField]
		private float m_Probability = 1f;

		public float Probability
		{
			get
			{
				return m_Probability;
			}
			set
			{
				m_Probability = value;
			}
		}
	}
}
