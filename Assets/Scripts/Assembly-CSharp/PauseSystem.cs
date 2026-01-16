using System.Collections;
using SonicDash;
using SonicDash.UI;
using UnityEngine;

public class PauseSystem : MonoSingleton<PauseSystem>
{
	[SerializeField]
	protected float m_unpauseDuration = 1f;

	private IEnumerator m_unpausing;

	public bool IsPaused { get; private set; }

	public bool IsUnpausing { get; private set; }

	public bool ShowQuitButton { get; private set; }

	public float UnpauseDuration
	{
		get
		{
			return m_unpauseDuration;
		}
		set
		{
		}
	}

	private void Start()
	{
		HLEventDispatch.RegisterInterest("EndRunning", this, HLEventDispatch.Priority.Lowest);
	}

	public void RequestPause(bool showQuitOption)
	{
		if (m_unpausing != null)
		{
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.ingame_countdown))
			{
				OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_countdown);
			}
			StopCoroutine(m_unpausing);
		}
		IsPaused = true;
		ShowQuitButton = showQuitOption;
		MenuSystem.Instance.MoveToPage(MenuPageIdentifier.pause);
		HLEventDispatch.GenerateEvent("OnGamePause");
		TimeScaler.Pause = 0f;
	}

	public void OnApplicationPause(bool pause)
	{
		if (!pause || !MonoSingleton<GameFlow>.Instance.RunInProgress || !(MenuSystem.Instance.CurrentPage == null) || MenuSystem.Instance.NextPageID != 0 || !(DialogSystem.Instance.CurrentPage == null))
		{
			return;
		}
		if (m_unpausing != null)
		{
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.ingame_countdown))
			{
				OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_countdown);
			}
			StopCoroutine(m_unpausing);
		}
		OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_countdown);
		RequestPause(false);
	}

	public void RequestUnpause()
	{
		if (IsPaused)
		{
			m_unpausing = Unpause();
			StartCoroutine(m_unpausing);
		}
	}

	public void ForceUnpauseCountdown()
	{
		if (m_unpausing != null)
		{
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.ingame_countdown))
			{
				OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_countdown);
			}
			StopCoroutine(m_unpausing);
		}
		TimeScaler.Pause = 0f;
		m_unpausing = Unpause();
		StartCoroutine(m_unpausing);
	}

	public void RequestQuit()
	{
		if (IsUnpausing)
		{
			return;
		}
		if (m_unpausing != null)
		{
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.ingame_countdown))
			{
				OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingame_countdown);
			}
			StopCoroutine(m_unpausing);
			m_unpausing = null;
		}
		using (PlayerStateWriter parameter = new PlayerStateWriter("Quit Run"))
		{
			HLEventDispatch.GenerateEvent("EndRunning", parameter, "Cancelled");
		}
		HLEventDispatch.GenerateEvent("OnGameUnpause");
		IsPaused = false;
		IsUnpausing = false;
	}

	private IEnumerator Unpause()
	{
		IsUnpausing = true;
		if (MenuSystem.Instance.IsOpen || MenuSystem.Instance.IsOpening)
		{
			MenuSystem.Instance.CloseAllPages();
		}
		OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_countdown);
		yield return StartCoroutine(Utilities.WaitForRealSeconds(m_unpauseDuration));
		TimeScaler.Pause = 1f;
		IsPaused = false;
		IsUnpausing = false;
		HLEventDispatch.GenerateEvent("OnGameUnpause");
		m_unpausing = null;
	}

	private void Event_EndRunning(PlayerStateWriter writer, string reason)
	{
		StartCoroutine(WaitBeforeUnPausing());
	}

	private IEnumerator WaitBeforeUnPausing()
	{
		yield return StartCoroutine(Utilities.WaitForRealSeconds(0.5f));
		TimeScaler.Pause = 1f;
	}
}
