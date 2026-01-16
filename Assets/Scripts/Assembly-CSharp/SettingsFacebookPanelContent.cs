using System.Collections;
using Hardlight.Localisation;
using SonicDash;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

public class SettingsFacebookPanelContent : MonoBehaviour
{
	[SerializeField]
	private GameObject m_rewardContent;

	[SerializeField]
	private Text m_prizeText;

	[SerializeField]
	private LanguageStringIdentifier m_localisationId;

	[SerializeField]
	private PrizeIconController m_prizeIcon;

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
			StartCoroutine(DelayedUpdate());
		}
	}

	private IEnumerator DelayedUpdate()
	{
		yield return new WaitForSeconds(1.5f);
		OnEnable();
	}

	private void OnEnable()
	{
		if (m_rewardContent != null)
		{
			if (HasPlayerBeenRewardedForFacebookLogin())
			{
				m_rewardContent.SetActive(false);
			}
			else
			{
				m_rewardContent.SetActive(true);
			}
			PopulateFacebookReward();
		}
	}

	private void PopulateFacebookReward()
	{
		PrizeBox prizeBoxByName = MonoSingleton<PrizeBoxManager>.Instance.GetPrizeBoxByName("FacebookBox");
		VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(prizeBoxByName.GetRewardByIndex(0).ProductID);
		m_prizeIcon.RefreshImageWithType(product.Category);
		m_prizeText.text = string.Format(HLLanguage.Strings.GetString(m_localisationId), prizeBoxByName.GetRewardByIndex(0).RewardInteger);
	}

	private bool HasPlayerBeenRewardedForFacebookLogin()
	{
		return PlayerState.Instance.FacebookLoginRewarded;
	}
}
