using UnityEngine;
using UnityEngine.UI;

public class ProgressLadderFriendItem : MonoBehaviour
{
	private int m_XP;

	public bool m_isPlayer;

	[SerializeField]
	private GameObject m_userImageObject;

	[SerializeField]
	private GameObject m_userImageFrame;

	[SerializeField]
	private GameObject m_userImageArrow;

	[SerializeField]
	private Text m_userNameText;

	[SerializeField]
	private Vector3 m_offsetFromProgressBar = new Vector3(-50f, 0f, 0f);

	private Transform m_myTransform;

	public RectTransform m_myRectTransform;

	private Image m_userImage;

	private Image m_userImageFrameTexture;

	private Image m_userImageArrowTexture;

	public int XP
	{
		get
		{
			return m_XP;
		}
		set
		{
			m_XP = value;
		}
	}

	public Texture2D UserImage
	{
		get
		{
			return m_userImage.sprite.texture;
		}
		set
		{
			if (value != null)
			{
				RectTransform rectTransform = (RectTransform)m_userImage.transform;
				Rect rect = new Rect(0f, 0f, value.width, value.height);
				Sprite sprite = Sprite.Create(value, rect, rectTransform.anchoredPosition);
				m_userImage.sprite = sprite;
			}
		}
	}

	public void SetUserImageFrameColor(Color newColor)
	{
		if (m_userImageFrameTexture != null && m_userImageArrowTexture != null)
		{
			m_userImageFrameTexture.color = newColor;
			m_userImageArrowTexture.color = newColor;
			return;
		}
		m_userImageFrameTexture = m_userImageFrame.GetComponent<Image>();
		m_userImageArrowTexture = m_userImageArrow.GetComponent<Image>();
		if (m_userImageFrameTexture != null && m_userImageArrowTexture != null)
		{
			m_userImageFrameTexture.color = newColor;
			m_userImageArrowTexture.color = newColor;
		}
	}

	private void Awake()
	{
		m_userImage = m_userImageObject.GetComponent<Image>();
		m_userImageFrameTexture = m_userImageFrame.GetComponent<Image>();
		m_myTransform = base.transform;
		m_myRectTransform = GetComponent<RectTransform>();
	}

	public void SetPositionRelativeToParent(Vector3 newPosition)
	{
		if (m_myTransform == null)
		{
			m_myTransform = base.transform;
		}
		m_myTransform.localPosition = newPosition + m_offsetFromProgressBar;
	}

	public void ChangeParent(GameObject newParent)
	{
		if (m_myTransform == null)
		{
			m_myTransform = base.transform;
		}
		if (newParent != null && (bool)newParent.transform)
		{
			m_myTransform.SetParent(newParent.transform, false);
			m_myTransform.localScale = Vector3.one;
		}
	}

	public void SetUserLabel(string label)
	{
		if (!(m_userNameText == null))
		{
			if (label != null)
			{
				m_userNameText.text = label;
			}
			else
			{
				m_userNameText.text = string.Empty;
			}
		}
	}
}
