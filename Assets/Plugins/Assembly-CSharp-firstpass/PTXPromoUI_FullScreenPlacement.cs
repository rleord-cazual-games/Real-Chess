using UnityEngine;

public class PTXPromoUI_FullScreenPlacement : MonoBehaviour
{
	[SerializeField]
	[Tooltip("The Full Screen View visual component")]
	private PTXPromoUI_FullScreenView m_FullScreenView;

	public bool IsShowing
	{
		get
		{
			return m_FullScreenView.gameObject.activeSelf;
		}
	}

	private void Awake()
	{
		PTXPromo.RegisterFullScreenView(this);
	}

	private void OnDestroy()
	{
		PTXPromo.UnregisterFullScreenView(this);
	}

	private void OnEnable()
	{
		m_FullScreenView.gameObject.SetActive(false);
	}

	private void Update()
	{
		if (IsShowing && Input.GetKeyUp(KeyCode.Escape))
		{
			CloseButtonClicked();
		}
	}

	public void Show(PTXPromoAd[] ads, int indexFirstAdToShow, string localisedText)
	{
		m_FullScreenView.WillShow(ads, indexFirstAdToShow, localisedText);
		m_FullScreenView.gameObject.SetActive(true);
	}

	public void CloseButtonClicked()
	{
		m_FullScreenView.gameObject.SetActive(false);
		PTXPromo.CloseFullScreenViewClicked();
	}
}
