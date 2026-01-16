using SonicDash.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class FloatingScoreLabel : MonoBehaviour
	{
		[SerializeField]
		private Text m_text;

		[SerializeField]
		private Animator m_animator;

		[SerializeField]
		private float m_acceptUpdateTime = 2f;

		private int m_startHash = Animator.StringToHash("Start");

		private float m_lifeTime;

		public int Score { get; private set; }

		public string Description { get; private set; }

		public Color Colour { get; private set; }

		public Scoring.ScoreCriteria Criteria { get; private set; }

		public void NewPowerUpLabel(string description, Color colour)
		{
			Description = description;
			Colour = colour;
			base.gameObject.SetActive(true);
		}

		public void NewScoreLabel(int score, Scoring.ScoreCriteria criteria, Color colour)
		{
			Score = score;
			Criteria = criteria;
			Colour = colour;
			if (m_text != null)
			{
				m_text.color = colour;
				m_text.text = score.ToString();
			}
			if (m_animator != null)
			{
				m_animator.SetTrigger(m_startHash);
			}
			m_lifeTime = 0f;
		}

		private void Update()
		{
			m_lifeTime += Time.deltaTime;
		}

		public void UpdateScoreLabel(int extraScore)
		{
			Score += extraScore;
			if (m_text != null)
			{
				m_text.text = Score.ToString();
			}
		}

		public bool CanAcceptUpdatedScores()
		{
			if (m_text != null)
			{
				return m_text.isActiveAndEnabled && m_lifeTime < m_acceptUpdateTime;
			}
			return false;
		}

		public void Deactivate()
		{
			base.gameObject.SetActive(false);
		}
	}
}
