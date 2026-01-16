using System;
using SonicDash.Inventory;
using SonicDash.Player;
using UnityEngine;

public class DailyLoginBonus : MonoBehaviour
{
	private int m_order;

	private Reward[] m_rewards;

	public int Order
	{
		get
		{
			return m_order;
		}
		private set
		{
			m_order = value;
		}
	}

	public Reward[] Rewards
	{
		get
		{
			return m_rewards;
		}
		private set
		{
			m_rewards = value;
		}
	}

	public void Start()
	{
		int order = 0;
		if (GetOrderFromName(ref order))
		{
			m_order = order;
			m_rewards = base.gameObject.GetComponents<Reward>();
			if (m_rewards.Length > 0)
			{
				MonoSingleton<DailyLoginBonusManager>.Instance.Add(this);
			}
		}
	}

	private bool GetOrderFromName(ref int order)
	{
		string text = base.gameObject.name;
		int num = text.IndexOf("_");
		if (num > -1 && num + 1 < text.Length)
		{
			string value = text.Substring(num + 1);
			order = Convert.ToInt32(value);
			return true;
		}
		return false;
	}
}
