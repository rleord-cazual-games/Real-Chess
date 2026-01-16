using UnityEngine;

public class EventRewardProgressMarker : MonoBehaviour
{
	private int m_rewardIndex;

	public int RewardIndex
	{
		get
		{
			return m_rewardIndex;
		}
		set
		{
			m_rewardIndex = value;
		}
	}
}
