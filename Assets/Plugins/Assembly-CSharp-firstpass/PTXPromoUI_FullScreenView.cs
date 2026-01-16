using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PTXPromoUI_FullScreenView : MonoBehaviour, IEndDragHandler, IBeginDragHandler, IEventSystemHandler
{
	[SerializeField]
	[Tooltip("The left page of the three")]
	private Image m_ImagePrev;

	[SerializeField]
	[Tooltip("The center page of the three")]
	private Image m_Image;

	[SerializeField]
	[Tooltip("The right page of the three")]
	private Image m_ImageNext;

	[SerializeField]
	[Tooltip("The Horizontal Layout Group of the Pips.")]
	private RectTransform m_pipHorizontalGroup;

	[SerializeField]
	[Tooltip("The empty pip sprite.")]
	private Sprite m_emptyPip;

	[SerializeField]
	[Tooltip("The full pip sprite.")]
	private Sprite m_fullPip;

	[SerializeField]
	[Tooltip("The rect transform for the Scrolled Content")]
	private RectTransform m_scrolledContent;

	[SerializeField]
	[Tooltip("The left navigation button")]
	private GameObject m_previousAdButton;

	[SerializeField]
	[Tooltip("The right navigation button")]
	private GameObject m_nextAdButton;

	[SerializeField]
	[Tooltip("Array of button text fields - Order is unimportant")]
	private Text[] m_buttonTextField = new Text[3];

	private const int m_pageCount = 3;

	private const float m_snapThreshold = 0.3333f;

	private const float accuracy = 0.0001f;

	private const float m_transitionDuration = 0.25f;

	private const float m_paginator = 2f;

	private const float m_spacing = 0.5f;

	private const float m_snapDistance = 0.16665f;

	private const string m_defualtButtonLocalisation = "PLAY FOR FREE";

	private ScrollRect m_contentScroller;

	private float m_endPosition;

	private float m_startPosition;

	private float m_startDragPostion;

	private Coroutine m_positionAnimator;

	private int m_pageNumber;

	private PTXPromoAd[] m_ads;

	private Image[] m_pips;

	private int currentAd { get; set; }

	private int PreviousAd
	{
		get
		{
			if (currentAd == 0)
			{
				return m_ads.Length - 1;
			}
			return currentAd - 1;
		}
	}

	private int NextAd
	{
		get
		{
			if (currentAd == m_ads.Length - 1)
			{
				return 0;
			}
			return currentAd + 1;
		}
	}

	public void WillShow(PTXPromoAd[] ads, int indexFirstAdToShow, string localisedText)
	{
		m_ads = ads;
		currentAd = indexFirstAdToShow;
		m_contentScroller = GetComponent<ScrollRect>();
		ManageAdScrollingUiAndFunctionality(m_ads.Length);
		PrepareButtonText(localisedText);
		SetupAdPips();
		RefreshContent(currentAd);
	}

	private void ManageAdScrollingUiAndFunctionality(int numOfAds)
	{
		if (numOfAds <= 1)
		{
			m_previousAdButton.SetActive(false);
			m_nextAdButton.SetActive(false);
			m_pipHorizontalGroup.gameObject.SetActive(false);
			base.gameObject.GetComponent<ScrollRect>().horizontal = false;
		}
		else
		{
			m_previousAdButton.SetActive(true);
			m_nextAdButton.SetActive(true);
			m_pipHorizontalGroup.gameObject.SetActive(true);
			base.gameObject.GetComponent<ScrollRect>().horizontal = true;
		}
	}

	public void Start()
	{
		float size = GetComponent<RectTransform>().rect.width * 3f;
		m_scrolledContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
	}

	public void OnDisable()
	{
		Image[] array = new Image[3] { m_ImagePrev, m_Image, m_ImageNext };
		for (int i = 0; i < 3; i++)
		{
			Sprite sprite = array[i].sprite;
			array[i].sprite = null;
			PTXPromo.ReleaseFullScreenTexture(sprite);
		}
	}

	private void SetupAdPips()
	{
		int num = m_ads.Length;
		m_pips = new Image[num];
		foreach (Transform item in m_pipHorizontalGroup.transform)
		{
			Object.Destroy(item.gameObject);
		}
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = new GameObject("Ad Pip " + i);
			gameObject.transform.SetParent(m_pipHorizontalGroup.transform);
			m_pips[i] = gameObject.AddComponent<Image>();
			gameObject.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			m_pips[i].sprite = m_emptyPip;
		}
		float spacing = m_pipHorizontalGroup.GetComponent<HorizontalLayoutGroup>().spacing;
		m_pipHorizontalGroup.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float)(m_emptyPip.texture.width * num) + spacing * (float)(num - 1));
	}

	private void RefreshContent(int indexOfAdToShow)
	{
		m_pips[currentAd].sprite = m_emptyPip;
		currentAd = indexOfAdToShow;
		m_pips[currentAd].sprite = m_fullPip;
		int[] array = new int[3] { PreviousAd, currentAd, NextAd };
		Image[] array2 = new Image[3] { m_ImagePrev, m_Image, m_ImageNext };
		for (int i = 0; i < 3; i++)
		{
			Sprite sprite = array2[i].sprite;
			array2[i].sprite = null;
			PTXPromo.ReleaseFullScreenTexture(sprite);
			sprite = PTXPromo.RequestFullScreenTexture(m_ads[array[i]].FullScreenTexture);
			array2[i].sprite = sprite;
		}
		m_contentScroller.horizontalNormalizedPosition = 0.5f;
		m_startPosition = (m_endPosition = 0.5f);
		m_pageNumber = 2;
		PTXPromo.OnShowFullScreenView(m_ads[currentAd]);
	}

	[HideInInspector]
	public void OnBeginDrag(PointerEventData data)
	{
		m_startDragPostion = m_contentScroller.horizontalNormalizedPosition;
	}

	[HideInInspector]
	public void OnEndDrag(PointerEventData data)
	{
		int num = DockedToPageNumber();
		if (num > 0)
		{
			m_pageNumber = num;
			return;
		}
		float horizontalNormalizedPosition = m_contentScroller.horizontalNormalizedPosition;
		float num2 = Mathf.Sign(horizontalNormalizedPosition - m_startDragPostion);
		float num3 = Mathf.Abs(m_startDragPostion - horizontalNormalizedPosition);
		if (num3 >= 0.16665f)
		{
			int pageNumber = m_pageNumber + (int)num2;
			MoveToPage(pageNumber);
			return;
		}
		m_startPosition = horizontalNormalizedPosition;
		for (int i = 0; i < 3; i++)
		{
			float num4 = (float)i / 2f;
			if (num2 > 0f && horizontalNormalizedPosition >= num4 - 0.5f + 0.16665f && horizontalNormalizedPosition <= num4 + 0.16665f)
			{
				m_endPosition = num4;
				break;
			}
			if (num2 < 0f && horizontalNormalizedPosition <= num4 + 0.5f - 0.16665f && horizontalNormalizedPosition >= num4 - 0.16665f)
			{
				m_endPosition = num4;
				break;
			}
		}
		if (!CloseEnough(m_startPosition, m_endPosition))
		{
			if (m_positionAnimator != null)
			{
				StopCoroutine(m_positionAnimator);
			}
			m_positionAnimator = StartCoroutine(MoveScrollRect());
		}
	}

	private IEnumerator MoveScrollRect()
	{
		float progress = 0f;
		float durationDelta = Mathf.Abs(m_startPosition - m_endPosition) * 0.25f;
		do
		{
			float t = progress / durationDelta;
			t = ApplyEasingStyle(t);
			m_contentScroller.horizontalNormalizedPosition = Mathf.Lerp(m_startPosition, m_endPosition, t);
			yield return null;
			progress += Time.deltaTime;
		}
		while (progress <= durationDelta);
		m_contentScroller.horizontalNormalizedPosition = m_endPosition;
		m_pageNumber = DockedToPageNumber();
		if (m_pageNumber == 1)
		{
			RefreshContent(PreviousAd);
		}
		else if (m_pageNumber == 3)
		{
			RefreshContent(NextAd);
		}
	}

	private float ApplyEasingStyle(float t)
	{
		t *= 2f;
		if (t < 1f)
		{
			return 0.5f * t * t * t;
		}
		t -= 2f;
		return 0.5f * (t * t * t + 2f);
	}

	private int DockedToPageNumber()
	{
		float num = 0f;
		float horizontalNormalizedPosition = m_contentScroller.horizontalNormalizedPosition;
		int result = 0;
		for (int i = 0; i < 3; i++)
		{
			num = (float)i / 2f;
			if (CloseEnough(horizontalNormalizedPosition, num))
			{
				m_contentScroller.horizontalNormalizedPosition = num;
				result = i + 1;
				break;
			}
		}
		return result;
	}

	private void StartScrollAnimation(float targetPosition)
	{
		m_endPosition = targetPosition;
		m_startPosition = m_contentScroller.horizontalNormalizedPosition;
		if (m_positionAnimator != null)
		{
			StopCoroutine(m_positionAnimator);
		}
		m_positionAnimator = StartCoroutine(MoveScrollRect());
	}

	private bool CloseEnough(float a, float b)
	{
		if (Mathf.Abs(a - b) < 0.0001f)
		{
			return true;
		}
		return false;
	}

	private void MoveToPage(int pageNumber)
	{
		if (pageNumber != m_pageNumber && pageNumber > 0 && pageNumber <= 3)
		{
			StartScrollAnimation((float)(pageNumber - 1) / 2f);
		}
	}

	public void LeftButtonClicked()
	{
		StartScrollAnimation(0f);
	}

	public void RightButtonClicked()
	{
		StartScrollAnimation(1f);
	}

	public void PlayForFreeButtonClicked()
	{
		PTXPromo.PlayForFreeButtonClicked(m_ads[currentAd]);
	}

	public void PrepareButtonText(string localisedText)
	{
		if (localisedText != null)
		{
			for (int i = 0; i < m_buttonTextField.Length; i++)
			{
				m_buttonTextField[i].text = localisedText;
			}
		}
		else
		{
			for (int j = 0; j < m_buttonTextField.Length; j++)
			{
				m_buttonTextField[j].text = "PLAY FOR FREE";
			}
		}
	}
}
