using UnityEngine;

namespace SonicDash.Track
{
	public class TrackMovableAnimatorHelper : MonoBehaviour
	{
		private TrackMovable m_tMovable;

		public void StartMoving()
		{
			if (m_tMovable != null)
			{
				m_tMovable.HaveConfirmation = true;
			}
		}

		private void Start()
		{
			m_tMovable = base.transform.parent.GetComponent<TrackMovable>();
		}
	}
}
