using UnityEngine;
using UnityEngine.UI;

public class PTXPromoUI_LaunchButton : MonoBehaviour
{
	[SerializeField]
	[Tooltip("The GameObject that owns the launch button visuals")]
	private GameObject m_Content;

	[SerializeField]
	[Tooltip("The Image to which the icon texture is injected")]
	private Image m_IconImage;

	private PTXPromoIconConfig m_config;

	private PTXPromoAd[] m_ads;

	private int m_currentAd;

	private int m_impressionCount;

	public bool IsShowing
	{
		get
		{
			return m_Content.activeSelf;
		}
	}

	private void OnEnable()
	{
		m_Content.SetActive(false);
		m_impressionCount = 0;
		PTXPromo.LaunchButtonPlacementActive(this);
	}

	public void TryActivateLaunchButton(PTXPromoIconConfig config, PTXPromoAd[] adList)
	{
		m_config = config;
		m_ads = adList;
		if (m_config == null || m_ads.Length <= 0)
		{
			return;
		}
		PTXPromoAd pTXPromoAd = null;
		for (int i = 0; i < m_ads.Length; i++)
		{
			PTXPromoAd pTXPromoAd2 = m_ads[i];
			if (pTXPromoAd2.Name.CompareTo(m_config.FirstAd) == 0)
			{
				pTXPromoAd = pTXPromoAd2;
				m_currentAd = i;
				break;
			}
		}
		if (pTXPromoAd == null)
		{
			pTXPromoAd = m_ads[0];
			m_currentAd = 0;
		}
		TryShow();
	}

	private void TryShow()
	{
		Sprite sprite = m_IconImage.sprite;
		if (sprite != null)
		{
			m_IconImage.sprite = null;
			PTXPromo.ReleaseIconTexture(sprite);
		}
		sprite = PTXPromo.RequestIconTexture(m_ads[m_currentAd].IconTexture);
		if (sprite != null)
		{
			m_IconImage.sprite = sprite;
			m_Content.SetActive(true);
			PTXPromo.OnShowLaunchButton(m_ads[m_currentAd], m_impressionCount);
			m_impressionCount++;
		}
	}

	private void OnDisable()
	{
		m_Content.SetActive(false);
		Sprite sprite = m_IconImage.sprite;
		if (sprite != null)
		{
			m_IconImage.sprite = null;
			PTXPromo.ReleaseIconTexture(sprite);
		}
		PTXPromo.LaunchButtonPlacementInactive(this);
	}

	public void LaunchButtonClicked()
	{
		PTXPromo.FullScreenViewRequestedFromLaunchButton(m_currentAd);
		if (m_ads.Length > 1)
		{
			m_currentAd++;
			if (m_currentAd >= m_ads.Length)
			{
				m_currentAd = 0;
			}
			TryShow();
		}
	}
}
