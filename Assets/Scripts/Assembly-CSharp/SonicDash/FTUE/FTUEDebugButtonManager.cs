using UnityEngine;

namespace SonicDash.FTUE
{
	public class FTUEDebugButtonManager : MonoBehaviour
	{
		[SerializeField]
		[BitMask(typeof(FTUEManager.Phase))]
		private int m_phaseToReset;

		public void Click()
		{
			MonoSingleton<FTUEManager>.Instance.DebugResetPhases(m_phaseToReset);
		}
	}
}
