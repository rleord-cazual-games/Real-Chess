using SonicDash.Gameplay;
using SonicDash.Utils;
using UnityEngine;

public class ScoreModifier : MonoBehaviour
{
	[SerializeField]
	private float[] m_multipliers = new float[EnumUtilities.GetCount<Scoring.ScoreCriteria>()];

	[SerializeField]
	private int m_baseComboDelta;

	[SerializeField]
	private int m_additionalComboDelta;

	[SerializeField]
	[Range(0f, 10f)]
	private float m_comboTimeoutMultiplier = 1f;

	public int BaseComboDelta
	{
		get
		{
			return m_baseComboDelta;
		}
	}

	public int AdditionalComboDelta
	{
		get
		{
			return m_additionalComboDelta;
		}
	}

	public float ComboTimeoutMultiplier
	{
		get
		{
			return m_comboTimeoutMultiplier;
		}
	}

	public ScoreModifier()
	{
		for (int i = 0; i < m_multipliers.Length; i++)
		{
			m_multipliers[i] = 1f;
		}
	}

	public float GetMultiplier(Scoring.ScoreCriteria criteria)
	{
		return ((int)criteria >= m_multipliers.Length) ? 1f : m_multipliers[(int)criteria];
	}
}
