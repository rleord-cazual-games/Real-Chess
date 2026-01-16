using UnityEngine;

namespace SonicDash.UI.Content
{
	public class GenericTextBox : OverlayPage
	{
		[SerializeField]
		private PropertyReference m_textProperty;

		public void SetText(string text)
		{
			m_textProperty.Set(text);
		}
	}
}
