using SonicDash;
using UnityEngine;

public class ServerConflictUIHelper : MonoBehaviour
{
	public void SyncCloud()
	{
		MonoSingleton<PlayerStateManager>.Instance.ResolveConflictAcceptServerVersion();
	}

	public void SyncDevice()
	{
		MonoSingleton<PlayerStateManager>.Instance.ResolveConflictAcceptLocalVersion();
	}

	public void AccountChanged()
	{
	}
}
