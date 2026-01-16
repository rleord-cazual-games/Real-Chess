using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugUnlockCharsHandler : MonoBehaviour
	{
		public void Click()
		{
			for (int i = 0; i < EnumUtilities.GetCount<CharacterDefines.Type>(); i++)
			{
				CharacterDefines.Type type = (CharacterDefines.Type)i;
				if (type != CharacterDefines.Type.None)
				{
					MonoSingleton<CharacterUnLocks>.Instance.UnLock(type);
				}
			}
		}

		protected void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
