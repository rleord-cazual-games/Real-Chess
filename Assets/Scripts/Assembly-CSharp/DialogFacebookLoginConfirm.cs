using Hardlight.Localisation;
using SonicDash;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

public class DialogFacebookLoginConfirm : MonoBehaviour
{
	[SerializeField]
	private Text m_prizeText;

	[SerializeField]
	private PrizeIconController m_prizeIcon;

	public void AwardFacebookLogin()
	{
		MonoSingleton<InboxManager>.Instance.AddItem(LanguageStringIdentifier.LABEL_FACEBOOK_PRIZE, LanguageStringIdentifier.LABEL_FACEBOOK_INFO, "FacebookBox", 1);
		using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Facebook Login Reward"))
		{
			playerStateWriter.PlayerState.MarkFacebookLoginRewardAsReceived();
		}
		HLEventDispatch.GenerateEvent("FacebookRewardClaimed");
	}

	private void OnEnable()
	{
		PopulateFacebookReward();
	}

	private void PopulateFacebookReward()
	{
		PrizeBox prizeBoxByName = MonoSingleton<PrizeBoxManager>.Instance.GetPrizeBoxByName("FacebookBox");
		VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(prizeBoxByName.GetRewardByIndex(0).ProductID);
		m_prizeIcon.RefreshImageWithType(product.Category);
		m_prizeText.text = prizeBoxByName.GetRewardByIndex(0).RewardInteger.ToString();
	}
}
