using SonicDash;
using UnityEngine;

public class SocialBarFacebookContent : MonoBehaviour
{
	[SerializeField]
	private GameObject m_rewardContent;

	[SerializeField]
	private GameObject m_nonRewardContent;

	private bool ShouldShowReward()
	{
		return !PlayerState.Instance.FacebookLoginRewarded;
	}

	private void Start()
	{
		HLEventDispatch.RegisterInterest("FacebookRewardClaimed", this);
	}

	private void OnDestroy()
	{
		HLEventDispatch.UnregisterAllInterests(this);
	}

	private void Event_FacebookRewardClaimed()
	{
		if (base.gameObject.activeInHierarchy)
		{
			OnEnable();
		}
	}

	private void OnEnable()
	{
		if (m_rewardContent != null && m_nonRewardContent != null)
		{
			if (ShouldShowReward())
			{
				m_rewardContent.SetActive(true);
				m_nonRewardContent.SetActive(false);
			}
			else
			{
				m_rewardContent.SetActive(false);
				m_nonRewardContent.SetActive(true);
			}
		}
	}
}
