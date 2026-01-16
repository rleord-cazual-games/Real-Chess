using System;

namespace SonicDash.Templates
{
	public static class TemplateGroups
	{
		public enum Group
		{
			Main = 0,
			Boss = 1,
			Enerbeam = 2,
			Rails = 3,
			Junctions = 4,
			ShadowEvent = 5,
			SticksEvent = 6,
			TailsEvent = 7,
			AmyEvent = 8,
			KnucklesEvent = 9
		}

		private static readonly string[] GroupNames = Enum.GetNames(typeof(Group));

		public static string GetNameForGroup(Group group)
		{
			return GroupNames[(int)group];
		}

		public static bool TryGetGroupForParameter(string parameter, out Group group)
		{
			if (parameter != null)
			{
				for (int i = 0; i < GroupNames.Length; i++)
				{
					if (GroupNames[i].Equals(parameter, StringComparison.OrdinalIgnoreCase))
					{
						group = (Group)i;
						return true;
					}
				}
			}
			group = Group.Main;
			return false;
		}
	}
}
