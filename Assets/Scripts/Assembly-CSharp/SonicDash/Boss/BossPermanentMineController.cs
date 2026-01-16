using SonicDash.Utils;

namespace SonicDash.Boss
{
	public class BossPermanentMineController : BossMineController, Visitable
	{
		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}
	}
}
