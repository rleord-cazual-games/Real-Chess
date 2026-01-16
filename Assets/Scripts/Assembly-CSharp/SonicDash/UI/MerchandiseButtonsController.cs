using System.Globalization;
using HLPlugin;
using UnityEngine;

namespace SonicDash.UI
{
	public class MerchandiseButtonsController : MonoSingleton<MerchandiseButtonsController>
	{
		[SerializeField]
		private string[] m_countriesActive;

		public bool IsActiveInCurrentCountry()
		{
			string empty = string.Empty;
			if (RegionInfo.CurrentRegion == null)
			{
				string[] array = HLPlugin.Utils.GetDeviceLocale().Split('_');
				if (array.Length != 2)
				{
					return false;
				}
				empty = array[1];
			}
			else
			{
				empty = RegionInfo.CurrentRegion.TwoLetterISORegionName;
			}
			for (int i = 0; i < m_countriesActive.Length; i++)
			{
				if (m_countriesActive[i].ToLower().CompareTo(empty.ToLower()) == 0)
				{
					return true;
				}
			}
			return false;
		}
	}
}
