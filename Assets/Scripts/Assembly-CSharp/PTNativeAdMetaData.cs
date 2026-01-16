using System.Text;
using UnityEngine;

public class PTNativeAdMetaData : MonoBehaviour
{
	[SerializeField]
	private string m_UICameraName;

	[Header("4 & 5 asset")]
	[SerializeField]
	private RectTransform m_advertRect;

	[SerializeField]
	private RectTransform m_iconRect;

	[SerializeField]
	private RectTransform m_titleRect;

	[SerializeField]
	private RectTransform m_textRect;

	[SerializeField]
	private RectTransform m_callToActionRect;

	[SerializeField]
	private RectTransform m_privacyRect;

	[Header("5 asset only")]
	[SerializeField]
	private RectTransform m_imageRect;

	private Camera m_UICamera;

	private Vector2 m_advertSize;

	private Vector2 m_advertTopLeft;

	private Vector2 m_iconSize;

	private Vector2 m_iconTopLeft;

	private Vector2 m_titleSize;

	private Vector2 m_titleTopLeft;

	private Vector2 m_textSize;

	private Vector2 m_textTopLeft;

	private Vector2 m_callToActionSize;

	private Vector2 m_callToActionTopLeft;

	private Vector2 m_privacySize;

	private Vector2 m_privacyTopLeft;

	private Vector2 m_imageSize;

	private Vector2 m_imageTopLeft;

	private void OnEnable()
	{
		if (m_UICamera == null)
		{
			m_UICamera = GameObject.Find(m_UICameraName).GetComponent<Camera>();
		}
	}

	public string CreateMetaData(bool isFiveAssetsAd = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		CalculateParentData(m_advertRect, m_UICamera, out m_advertSize, out m_advertTopLeft);
		CalculateComponentData(m_iconRect, m_advertRect, out m_iconSize, out m_iconTopLeft);
		CalculateComponentData(m_titleRect, m_advertRect, out m_titleSize, out m_titleTopLeft);
		CalculateComponentData(m_textRect, m_advertRect, out m_textSize, out m_textTopLeft);
		CalculateComponentData(m_callToActionRect, m_advertRect, out m_callToActionSize, out m_callToActionTopLeft);
		CalculateComponentData(m_privacyRect, m_advertRect, out m_privacySize, out m_privacyTopLeft);
		if (isFiveAssetsAd)
		{
			CalculateComponentData(m_imageRect, m_advertRect, out m_imageSize, out m_imageTopLeft);
		}
		stringBuilder.Append("advertX=");
		stringBuilder.Append(m_advertTopLeft.x.ToString());
		stringBuilder.Append("|advertY=");
		stringBuilder.Append(m_advertTopLeft.y.ToString());
		stringBuilder.Append("|advertWidth=");
		stringBuilder.Append(m_advertSize.x.ToString());
		stringBuilder.Append("|advertHeight=");
		stringBuilder.Append(m_advertSize.y.ToString());
		stringBuilder.Append("|iconX=");
		stringBuilder.Append(m_iconTopLeft.x.ToString());
		stringBuilder.Append("|iconY=");
		stringBuilder.Append(m_iconTopLeft.y.ToString());
		stringBuilder.Append("|iconWidth=");
		stringBuilder.Append(m_iconSize.x.ToString());
		stringBuilder.Append("|iconHeight=");
		stringBuilder.Append(m_iconSize.y.ToString());
		stringBuilder.Append("|titleX=");
		stringBuilder.Append(m_titleTopLeft.x.ToString());
		stringBuilder.Append("|titleY=");
		stringBuilder.Append(m_titleTopLeft.y.ToString());
		stringBuilder.Append("|titleWidth=");
		stringBuilder.Append(m_titleSize.x.ToString());
		stringBuilder.Append("|titleHeight=");
		stringBuilder.Append(m_titleSize.y.ToString());
		stringBuilder.Append("|textX=");
		stringBuilder.Append(m_textTopLeft.x.ToString());
		stringBuilder.Append("|textY=");
		stringBuilder.Append(m_textTopLeft.y.ToString());
		stringBuilder.Append("|textWidth=");
		stringBuilder.Append(m_textSize.x.ToString());
		stringBuilder.Append("|textHeight=");
		stringBuilder.Append(m_textSize.y.ToString());
		stringBuilder.Append("|callToActionX=");
		stringBuilder.Append(m_callToActionTopLeft.x.ToString());
		stringBuilder.Append("|callToActionY=");
		stringBuilder.Append(m_callToActionTopLeft.y.ToString());
		stringBuilder.Append("|callToActionWidth=");
		stringBuilder.Append(m_callToActionSize.x.ToString());
		stringBuilder.Append("|callToActionHeight=");
		stringBuilder.Append(m_callToActionSize.y.ToString());
		stringBuilder.Append("|privacyX=");
		stringBuilder.Append(m_privacyTopLeft.x.ToString());
		stringBuilder.Append("|privacyY=");
		stringBuilder.Append(m_privacyTopLeft.y.ToString());
		stringBuilder.Append("|privacyWidth=");
		stringBuilder.Append(m_privacySize.x.ToString());
		stringBuilder.Append("|privacyHeight=");
		stringBuilder.Append(m_privacySize.y.ToString());
		if (isFiveAssetsAd)
		{
			stringBuilder.Append("|imageX=");
			stringBuilder.Append(m_imageTopLeft.x.ToString());
			stringBuilder.Append("|imageY=");
			stringBuilder.Append(m_imageTopLeft.y.ToString());
			stringBuilder.Append("|imageWidth=");
			stringBuilder.Append(m_imageSize.x.ToString());
			stringBuilder.Append("|imageHeight=");
			stringBuilder.Append(m_imageSize.y.ToString());
		}
		stringBuilder.Append("|screenWidth=");
		stringBuilder.Append(Screen.width.ToString());
		stringBuilder.Append("|screenHeight=");
		stringBuilder.Append(Screen.height.ToString());
		return stringBuilder.ToString();
	}

	private void CalculateParentData(RectTransform parentRect, Camera cam, out Vector2 parentSize, out Vector2 parentCorner)
	{
		Vector3[] array = new Vector3[4];
		parentRect.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			array[i] = cam.WorldToViewportPoint(array[i]);
		}
		parentCorner = new Vector2(array[1].x, 1f - array[1].y);
		parentSize = new Vector2(array[2].x - array[1].x, array[1].y - array[0].y);
	}

	private void CalculateComponentData(RectTransform componentRect, RectTransform parentRect, out Vector2 componentSize, out Vector2 componentCorner)
	{
		componentCorner = new Vector2(componentRect.anchoredPosition.x / parentRect.rect.size.x, (0f - componentRect.anchoredPosition.y) / parentRect.rect.size.y);
		componentSize = new Vector2(componentRect.rect.size.x / parentRect.rect.size.x, componentRect.rect.size.y / parentRect.rect.size.y);
	}
}
