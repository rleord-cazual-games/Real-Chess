using SonicDash.Splines;
using UnityEngine;

public class SplineFollowTest : MonoBehaviour
{
	public GameObject m_sonic;

	public Spline m_theSpline;

	public float m_speed = 2f;

	private Tracker m_splineTracker;

	private void Start()
	{
		BaseSpline.SplinePosition position = m_theSpline.FindNearestPointOnSpline(m_sonic.transform.position);
		m_splineTracker = new Tracker();
		m_splineTracker.Reset(position);
		UpdateSonic();
	}

	private void Update()
	{
		m_splineTracker.AdvanceAlongSpline(m_speed, null);
		UpdateSonic();
	}

	private void UpdateSonic()
	{
		Vector3 position = Vector3.zero;
		Quaternion rotation = Quaternion.identity;
		m_splineTracker.GetTransform(ref position, ref rotation);
		m_sonic.transform.position = position;
		m_sonic.transform.rotation = rotation;
	}
}
