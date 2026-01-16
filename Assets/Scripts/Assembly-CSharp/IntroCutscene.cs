using SonicDash.Boss;
using UnityEngine;

public class IntroCutscene : MonoSingleton<IntroCutscene>
{
	[SerializeField]
	private Cutscene m_cutscenePrefab;

	private bool m_shortVersion;

	protected override void Awake()
	{
		base.Awake();
		HLEventDispatch.RegisterInterest("StartRunning", this);
	}

	private void Event_StartRunning()
	{
		if (!MonoSingleton<BossLoader>.Instance.IsBossLoaded())
		{
			Cutscene component = Object.Instantiate(m_cutscenePrefab.gameObject).GetComponent<Cutscene>();
			component.Play(m_shortVersion);
			if (m_shortVersion)
			{
			}
			m_shortVersion = true;
		}
	}
}
