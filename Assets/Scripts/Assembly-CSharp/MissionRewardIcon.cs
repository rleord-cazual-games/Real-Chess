using Hardlight.Localisation;
using SonicDash.Inventory;
using SonicDash.Missions;
using UnityEngine;
using UnityEngine.UI;

public class MissionRewardIcon : MonoBehaviour
{
	[SerializeField]
	private bool m_IsChainA = true;

	[SerializeField]
	private bool m_NextMission;

	[SerializeField]
	private Sprite m_defaultPrizeImage;

	[SerializeField]
	private GameObject m_boxTag;

	private Sprite m_prizeImage;

	public Sprite PrizeImage
	{
		get
		{
			if (m_prizeImage != null)
			{
				return m_prizeImage;
			}
			return m_defaultPrizeImage;
		}
		set
		{
		}
	}

	public bool ChainA
	{
		get
		{
			return m_IsChainA;
		}
		set
		{
			if (m_IsChainA != value)
			{
				m_IsChainA = value;
				Setup();
			}
		}
	}

	public void OnEnable()
	{
		Setup();
	}

	private void Setup()
	{
		Mission mission = MonoSingleton<MissionManager>.Instance.GetCurrentMission(m_IsChainA);
		if (m_NextMission)
		{
			mission = MonoSingleton<MissionManager>.Instance.GetNextMission(m_IsChainA);
		}
		if (!(mission != null))
		{
			return;
		}
		Reward component = mission.GetComponent<Reward>();
		if (!(component != null))
		{
			return;
		}
		m_prizeImage = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeImage(component.ProductID);
		VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(component.ProductID);
		if (product.Category == VendorProduct.ProductCategory.PrizeBox && m_boxTag != null)
		{
			m_boxTag.SetActive(component.RewardInteger > 1);
			Text componentInChildren = m_boxTag.GetComponentInChildren<Text>();
			if (componentInChildren != null)
			{
				componentInChildren.text = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_PRIZE_MULTIPLIER), component.RewardInteger);
			}
		}
	}
}
