namespace SonicDash.Sprites
{
	public struct DurableSpriteData
	{
		public DurableSprite.Level m_level;

		public void UnpackData(int packedState)
		{
			m_level = (DurableSprite.Level)packedState;
		}
	}
}
