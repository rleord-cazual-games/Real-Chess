using UnityEngine;

namespace SonicDash.UI
{
	public class DialogGeneralInformationHelper : MonoBehaviour
	{
		public static void OpenDialogGeneralInformation(DialogGeneralInformation.DisplayProperties displayProperties, bool enqueue = false)
		{
			if (enqueue)
			{
				DialogSystem.Instance.EnqueuePageAfterCurrent(DialogPageIdentifier.general_information, displayProperties);
			}
			else
			{
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.general_information, displayProperties);
			}
		}
	}
}
