using System.Runtime.InteropServices;

namespace SonicDash
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[PlayerStateStruct]
	public struct CharacterState
	{
		public int UpgradableLevel { get; private set; }

		public void IncreaseUpgradeLevel()
		{
			UpgradableLevel++;
		}

		public void DecreaseUpgradeLevel()
		{
			UpgradableLevel--;
		}

		public void SetUpgradeLevel(int level)
		{
			UpgradableLevel = level;
		}
	}
}
