using System.Runtime.InteropServices;
using SonicDash.Sprites;

namespace SonicDash
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[PlayerStateStruct]
	public struct PackedSpriteState
	{
		public SpriteDefinition Sprite { get; set; }

		public int PackedData { get; set; }
	}
}
