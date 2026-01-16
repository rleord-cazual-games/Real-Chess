using SonicDash.UI;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.Events;

public class MissionPrize : MonoBehaviour
{
	private enum State
	{
		Inactive = 0,
		WaitForBoxes = 1,
		WaitForFlip = 2,
		WaitForFlipMidPoint = 3,
		WaitForButtonPress = 4,
		WaitForPrize = 5
	}

	[SerializeField]
	private UnityEvent m_onShowNextButton;

	[SerializeField]
	private PropertyReference m_xpTextLevel;

	private MissionBox[] m_missionBoxes;

	private State m_state;

	private void Update()
	{
		State state = m_state;
		if (state == State.WaitForBoxes)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < m_missionBoxes.Length; i++)
			{
				if (!m_missionBoxes[i].Ignore && m_missionBoxes[i].isActiveAndEnabled)
				{
					num2++;
					if (!m_missionBoxes[i].Started)
					{
						m_missionBoxes[i].ScreenActive();
						break;
					}
					num += (m_missionBoxes[i].Finished ? 1 : 0);
				}
			}
			if (num == num2)
			{
				m_state = State.WaitForButtonPress;
				m_onShowNextButton.Invoke();
			}
		}
		if (m_xpTextLevel != null)
		{
			m_xpTextLevel.Set(0.ToString());
		}
	}

	public void ScreenActive()
	{
		m_missionBoxes = GetComponentsInChildren<MissionBox>(true);
		for (int i = 0; i < m_missionBoxes.Length; i++)
		{
			m_missionBoxes[i].Started = false;
			m_missionBoxes[i].Finished = false;
			m_missionBoxes[i].Refresh(true);
		}
		m_state = State.WaitForBoxes;
	}
}
