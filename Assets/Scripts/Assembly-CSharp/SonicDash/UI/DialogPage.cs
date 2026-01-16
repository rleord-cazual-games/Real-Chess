namespace SonicDash.UI
{
	public class DialogPage : GuiPage
	{
		public override void Close()
		{
			DialogSystem.Instance.CloseCurrentPage();
		}

		protected override string CameraTagForCanvas()
		{
			return "Dialog Camera";
		}

		protected override GuiPageTransition GetTransition()
		{
			return FadeTransition.Instance;
		}
	}
}
