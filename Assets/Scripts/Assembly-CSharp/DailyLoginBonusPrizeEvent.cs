using SonicDash.Inventory;
using SonicDash.Player;
using UnityEngine;
using UnityEngine.UI;

public class DailyLoginBonusPrizeEvent : MonoBehaviour
{
	public int m_claimDay;

	[SerializeField]
	private Image m_prizeImage;

	[SerializeField]
	private Text m_prizeDescription;

	public void OnEnable()
	{
		string[] rewardProductIdsForDay = MonoSingleton<DailyLoginBonusManager>.Instance.GetRewardProductIdsForDay(m_claimDay);
		if (rewardProductIdsForDay.Length > 0)
		{
			string productId = rewardProductIdsForDay[0];
			m_prizeImage.sprite = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeImage(productId);
			m_prizeDescription.text = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeText(productId);
		}
	}
}
