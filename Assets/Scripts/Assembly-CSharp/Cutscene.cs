using System.Collections;
using SonicDash;
using SonicDash.Cameras;
using SonicDash.Player;
using UnityEngine;

public class Cutscene : MonoBehaviour
{
	[SerializeField]
	private CameraProxy[] m_cameraProxies;

	[SerializeField]
	private Animator[] m_cameraAnimators;

	[SerializeField]
	private Animator m_eggmanAnimator;

	[SerializeField]
	private float m_duration = 3f;

	[SerializeField]
	private float m_initialShotDuration = 2f;

	public CameraProxy[] CameraProxies
	{
		get
		{
			return m_cameraProxies;
		}
	}

	public float Duration
	{
		get
		{
			return m_duration;
		}
	}

	public void Play(bool shortVersion)
	{
		float normalizedTime = 0f;
		if (shortVersion)
		{
			normalizedTime = m_initialShotDuration / m_duration;
		}
		for (int i = 0; i < m_cameraAnimators.Length; i++)
		{
			m_cameraAnimators[i].Play("Take 001", -1, normalizedTime);
		}
		m_eggmanAnimator.Play("Eggman_Intro", -1, normalizedTime);
		float duration = m_duration - ((!shortVersion) ? 0f : m_initialShotDuration);
		MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.TriggerIntro(shortVersion);
		StartCoroutine(DoPlay(duration));
	}

	private IEnumerator DoPlay(float duration)
	{
		float elapsedTime = 0f;
		int proxyToUse = Random.Range(0, m_cameraProxies.Length);
		HLEventDispatch.RegisterInterest("EndRunning", this);
		CameraStateMachine.Instance.SetIntroCutsceneState(m_cameraProxies[proxyToUse]);
		base.transform.position = new Vector3(0f, 0f, MonoSingleton<Team>.Instance.CurrentCharacter.transform.position.z);
		base.transform.parent = MonoSingleton<Team>.Instance.CurrentCharacter.transform;
		while (elapsedTime < duration)
		{
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		CameraStateMachine.Instance.SetState(CameraStates.Following);
		KillCutscene();
		HLEventDispatch.GenerateEvent("CutsceneFinished");
	}

	private void Event_EndRunning(PlayerStateWriter writer, string reason)
	{
		KillCutscene();
	}

	private void KillCutscene()
	{
		HLEventDispatch.UnregisterInterest("EndRunning", this);
		Object.Destroy(base.gameObject);
	}
}
