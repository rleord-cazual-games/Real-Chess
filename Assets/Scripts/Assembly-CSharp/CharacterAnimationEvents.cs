using SonicDash.Player;
using UnityEngine;

public class CharacterAnimationEvents : MonoBehaviour
{
	[SerializeField]
	private GameObject m_ballObject;

	[SerializeField]
	private GameObject m_skeletonObject;

	[SerializeField]
	private GameObject m_faceObject;

	public void ForceSwitchToBall()
	{
		SwitchToBall();
	}

	public void ForceSwitchToSkeleton()
	{
		SwitchToSkeleton();
	}

	private void SwitchToBall()
	{
		if (m_ballObject != null)
		{
			m_ballObject.SetActive(true);
		}
		m_skeletonObject.SetActive(false);
		if (m_faceObject != null)
		{
			m_faceObject.SetActive(false);
		}
	}

	private void SwitchToSkeleton()
	{
		if (m_ballObject != null)
		{
			m_ballObject.SetActive(false);
		}
		m_skeletonObject.SetActive(true);
		if (m_faceObject != null)
		{
			m_faceObject.SetActive(true);
		}
	}

	private void FreezeFrame()
	{
		MonoSingleton<Team>.Instance.FreezeGame();
	}

	private void FinishedTransitionAnim()
	{
		MonoSingleton<Team>.Instance.FinishedTransitionAnim();
	}
}
