using SonicDash.Player;
using SonicDash.Track;
using UnityEngine;

public class ParticleSplineTracker : MonoBehaviour
{
	private Character m_character;

	private void Start()
	{
		m_character = base.gameObject.GetComponentInParent<Character>();
	}

	private void Update()
	{
		if (!(m_character != null))
		{
			return;
		}
		Vector3 position = base.transform.position;
		if (m_character.isOnEnerbeam())
		{
			if (m_character.EnerbeamController.Runner != null)
			{
				position = m_character.EnerbeamController.Runner.m_position;
			}
		}
		else if (m_character.TrackRunner != null)
		{
			Vector3 position2;
			Quaternion orientation;
			m_character.TrackRunner.GetLanePosition(TrackPiece.Lane.Middle, out position2, out orientation);
		}
		position.y = 0f;
		position.x = 0f;
		base.transform.position = position;
		base.transform.rotation = Quaternion.identity;
	}
}
