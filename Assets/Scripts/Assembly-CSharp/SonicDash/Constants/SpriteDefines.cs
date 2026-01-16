namespace SonicDash.Constants
{
	public class SpriteDefines
	{
		public enum SpriteType
		{
			None = -1,
			Durable = 0,
			Consumable = 1
		}

		public const int MaxLoadedSprites = 3;

		public const string SpriteRootTag = "SpriteRoot";

		public const string SpriteDatabaseTag = "SpriteDatabase";

		public const string SpritePacksTag = "SpritePacks";
	}
}
