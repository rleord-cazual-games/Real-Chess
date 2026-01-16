using SonicDash.Analytics;
using UnityEngine;

namespace SonicDash.UI
{
	public class MerchandiseButton : MonoBehaviour
	{
		[SerializeField]
		private bool m_active = true;

		[SerializeField]
		private bool m_forceActiveInEditor = true;

		[SerializeField]
		private string m_url = string.Empty;

		public void OnEnable()
		{
			bool active = MonoSingleton<MerchandiseButtonsController>.Instance.IsActiveInCurrentCountry() && m_active;
			base.gameObject.SetActive(active);
		}

		public void Click()
		{
			Telemetry.MerchandiseButtonPressed();
			Application.OpenURL(m_url);
		}
	}
}
