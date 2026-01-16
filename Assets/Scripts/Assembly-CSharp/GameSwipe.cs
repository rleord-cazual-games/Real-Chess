using SonicDash;
using SonicDash.Track;
using UnityEngine;

public class GameSwipe : MonoBehaviour
{
	public int Slot0Character
	{
		get
		{
			return (int)PlayerState.Instance.GetCharacterSlot(0);
		}
		set
		{
		}
	}

	public int Slot1Character
	{
		get
		{
			return (int)PlayerState.Instance.GetCharacterSlot(1);
		}
		set
		{
		}
	}

	public int Slot2Character
	{
		get
		{
			return (int)PlayerState.Instance.GetCharacterSlot(2);
		}
		set
		{
		}
	}

	public string ZoneID
	{
		get
		{
			return TrackResourcesManager.Instance.CurrentZoneID;
		}
		set
		{
		}
	}

	public void TriggerLoading()
	{
		MonoSingleton<GameFlow>.Instance.OnGameSwipeComplete();
	}

	public void TriggerStartRunning()
	{
		MonoSingleton<GameFlow>.Instance.OnGameSwipeRemoved();
	}
}
