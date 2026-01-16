namespace SonicDash.UI
{
	public class RateUsDialog : DialogPage
	{
		public void Rate_Yes()
		{
			MonoSingleton<RateUs>.Instance.UserRequest_Rate();
			Close();
		}

		public void Rate_No()
		{
			MonoSingleton<RateUs>.Instance.UserRequest_DontRate();
			Close();
		}

		public void Rate_Later()
		{
			MonoSingleton<RateUs>.Instance.UserRequest_RateLater();
			Close();
		}
	}
}
