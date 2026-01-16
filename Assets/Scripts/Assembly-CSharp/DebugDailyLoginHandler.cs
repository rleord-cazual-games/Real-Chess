using SonicDash.Player;
using UnityEngine;
using UnityEngine.UI;

public class DebugDailyLoginHandler : MonoBehaviour
{
	[SerializeField]
	private Button m_fakeLoginYesterday;

	private void Awake()
	{
		m_fakeLoginYesterday.onClick.AddListener(OnFakeLoginYesterdayClicked);
	}

	private void OnFakeLoginYesterdayClicked()
	{
		MonoSingleton<DailyLoginBonusManager>.Instance.Debug_FakeLoginYesterday();
	}
}
