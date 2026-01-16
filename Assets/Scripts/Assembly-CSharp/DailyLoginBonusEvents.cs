using SonicDash.Player;
using UnityEngine;
using UnityEngine.Events;

public class DailyLoginBonusEvents : MonoBehaviour
{
	public int m_claimDay;

	[SerializeField]
	private UnityEvent m_OnEnableClaimed = new UnityEvent();

	[SerializeField]
	private UnityEvent m_OnEnableUnlockedClaim = new UnityEvent();

	[SerializeField]
	private UnityEvent m_OnEnableLockedClaim = new UnityEvent();

	public void OnEnable()
	{
		DailyLoginBonusManager.ClaimStatus claimStatus = MonoSingleton<DailyLoginBonusManager>.Instance.GetClaimStatus(base.gameObject, m_claimDay);
		if (claimStatus == DailyLoginBonusManager.ClaimStatus.claimed)
		{
			m_OnEnableClaimed.Invoke();
		}
		if (claimStatus == DailyLoginBonusManager.ClaimStatus.unlocked_claim)
		{
			m_OnEnableUnlockedClaim.Invoke();
		}
		if (claimStatus == DailyLoginBonusManager.ClaimStatus.locked_claim)
		{
			m_OnEnableLockedClaim.Invoke();
		}
	}
}
