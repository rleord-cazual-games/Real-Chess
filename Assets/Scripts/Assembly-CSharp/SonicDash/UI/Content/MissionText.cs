using Hardlight.Localisation;
using SonicDash.Inventory;
using SonicDash.Missions;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class MissionText : MonoBehaviour
	{
		public enum MissionTextType
		{
			kPrizeValue = 0,
			kDescription = 1,
			kRingIcon = 2,
			kRedRingIcon = 3,
			kSpriteIcon = 4,
			kXpValue = 5,
			kImage = 6,
			kPrizeLabel = 7,
			kPrizeImage = 8
		}

		[SerializeField]
		private MissionTextType m_Type = MissionTextType.kDescription;

		[SerializeField]
		private bool m_IsChainA = true;

		[SerializeField]
		private bool m_Refresh;

		[SerializeField]
		public bool m_NextMission;

		[SerializeField]
		private GameObject m_boxTag;

		private Text m_text;

		private Image m_image;

		private HLLocalisedString m_str;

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

		private void Awake()
		{
			m_text = GetComponent<Text>();
			m_image = GetComponent<Image>();
			m_str = GetComponent<HLLocalisedString>();
		}

		private void OnEnable()
		{
			Setup();
		}

		private void Update()
		{
			if (m_Refresh)
			{
				Setup();
				m_Refresh = false;
			}
		}

		public void Setup()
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
			if (component == null)
			{
				return;
			}
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(component.ProductID);
			switch (m_Type)
			{
			case MissionTextType.kPrizeValue:
				if (m_text != null)
				{
					m_text.text = component.RewardInteger.ToString();
				}
				break;
			case MissionTextType.kDescription:
				if (m_text != null)
				{
					m_text.text = mission.Description;
				}
				break;
			case MissionTextType.kRingIcon:
				if (product.Category == VendorProduct.ProductCategory.GoldRing)
				{
					SetVisibility(true);
				}
				else
				{
					SetVisibility(false);
				}
				break;
			case MissionTextType.kRedRingIcon:
				if (product.Category == VendorProduct.ProductCategory.RedRing)
				{
					SetVisibility(true);
				}
				else
				{
					SetVisibility(false);
				}
				break;
			case MissionTextType.kSpriteIcon:
				if (product.Category == VendorProduct.ProductCategory.Sprite)
				{
					SetVisibility(true);
				}
				else
				{
					SetVisibility(false);
				}
				break;
			case MissionTextType.kXpValue:
				if (m_text != null)
				{
					m_text.text = string.Empty;
				}
				break;
			case MissionTextType.kImage:
				if (m_image != null)
				{
					m_image.overrideSprite = mission.Image;
				}
				break;
			case MissionTextType.kPrizeLabel:
				if (m_str != null)
				{
					m_str.StringID = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeTextIdentifier(component.ProductID);
				}
				break;
			case MissionTextType.kPrizeImage:
				if (m_image != null)
				{
					m_image.overrideSprite = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeImage(component.ProductID);
				}
				break;
			}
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

		private void SetVisibility(bool visibility)
		{
			Image component = GetComponent<Image>();
			if (component != null)
			{
				component.enabled = visibility;
			}
		}
	}
}
