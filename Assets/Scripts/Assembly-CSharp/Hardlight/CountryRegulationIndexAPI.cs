using System;

namespace Hardlight
{
	[Serializable]
	public sealed class CountryRegulationIndexAPI
	{
		[Serializable]
		public sealed class Country
		{
			public string id = string.Empty;

			public int age;

			public string type = string.Empty;
		}

		public Country[] countries;
	}
}
