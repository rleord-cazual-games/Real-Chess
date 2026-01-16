using System;
using SonicDash;
using SonicDash.Progress;
using UnityEngine;

public class PlayerStateUIQuery : MonoBehaviour
{
	public int CloudGoldRings
	{
		get
		{
			PlayerStateDictionary conflictDictionary = MonoSingleton<PlayerStateManager>.Instance.ConflictDictionary;
			string value = conflictDictionary.ExtractData("Rings");
			if (!string.IsNullOrEmpty(value))
			{
				return Convert.ToInt32(value);
			}
			return 0;
		}
		set
		{
		}
	}

	public int CloudRedStarRings
	{
		get
		{
			PlayerStateDictionary conflictDictionary = MonoSingleton<PlayerStateManager>.Instance.ConflictDictionary;
			string value = conflictDictionary.ExtractData("RedStarRingsPurchased");
			string value2 = conflictDictionary.ExtractData("RedStarRingsFree");
			int num = ((!string.IsNullOrEmpty(value)) ? Convert.ToInt32(value) : 0);
			int num2 = ((!string.IsNullOrEmpty(value2)) ? Convert.ToInt32(value2) : 0);
			return num2 + num;
		}
		set
		{
		}
	}

	public int CloudXPLevel
	{
		get
		{
			PlayerStateDictionary conflictDictionary = MonoSingleton<PlayerStateManager>.Instance.ConflictDictionary;
			string value = conflictDictionary.ExtractData("XP");
			if (!string.IsNullOrEmpty(value))
			{
				int xp = Convert.ToInt32(value);
				return MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(xp) + 1;
			}
			return 0;
		}
		set
		{
		}
	}

	public int DeviceGoldRings
	{
		get
		{
			return PlayerState.Instance.Rings;
		}
		set
		{
		}
	}

	public int DeviceRedStarRings
	{
		get
		{
			return PlayerState.Instance.RedStarRings;
		}
		set
		{
		}
	}

	public int DeviceXPLevel
	{
		get
		{
			return PlayerState.Instance.GetXPLevel + 1;
		}
		set
		{
		}
	}
}
