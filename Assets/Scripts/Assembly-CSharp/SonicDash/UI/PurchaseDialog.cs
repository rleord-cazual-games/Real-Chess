namespace SonicDash.UI
{
	public class PurchaseDialog : DialogPage
	{
		public delegate void PurchaseDelegate(bool confirm);

		private PurchaseDelegate m_callback;

		public void SetPurchase(PurchaseDelegate callback)
		{
			m_callback = callback;
		}

		public void ConfirmPurchase()
		{
			Close();
			m_callback(true);
		}

		public void CancelPurchase()
		{
			Close();
			m_callback(false);
		}
	}
}
