using SonicDash.Cameras;
using SonicDash.Gameplay;
using SonicDash.Player;
using SonicDash.Track;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class FloatingScoreManager : MonoSingleton<FloatingScoreManager>
	{
		[SerializeField]
		private Canvas m_canvas;

		[SerializeField]
		private FloatingScoreLabel[] m_floatingScoreLabels;

		[SerializeField]
		private Color m_ringColor = Color.black;

		[SerializeField]
		private Color m_orbColor = Color.black;

		[SerializeField]
		private Color m_enemyColor = Color.black;

		private int m_lastLabelScoreUsedIndex;

		private TrackPiece.Lane m_laneLastLabelShown;

		private GameObject m_ingameOrigin;

		private Vector3 m_sourceOrigin;

		public void ShowScore(int score, Scoring.ScoreCriteria criteria)
		{
			if (criteria != Scoring.ScoreCriteria.EnemiesDestroyed)
			{
				return;
			}
			TrackPiece.Lane valueOrDefault = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentLane.GetValueOrDefault();
			if (m_floatingScoreLabels[m_lastLabelScoreUsedIndex].Criteria == criteria && m_floatingScoreLabels[m_lastLabelScoreUsedIndex].CanAcceptUpdatedScores() && m_laneLastLabelShown == valueOrDefault)
			{
				m_floatingScoreLabels[m_lastLabelScoreUsedIndex].UpdateScoreLabel(score);
				return;
			}
			Color colour = m_ringColor;
			switch (criteria)
			{
			case Scoring.ScoreCriteria.RingsCollected:
				colour = m_ringColor;
				break;
			case Scoring.ScoreCriteria.OrbsCollected:
				colour = m_orbColor;
				break;
			case Scoring.ScoreCriteria.EnemiesDestroyed:
				colour = m_enemyColor;
				break;
			}
			m_lastLabelScoreUsedIndex = ++m_lastLabelScoreUsedIndex % m_floatingScoreLabels.Length;
			m_laneLastLabelShown = valueOrDefault;
			m_floatingScoreLabels[m_lastLabelScoreUsedIndex].transform.position = m_sourceOrigin;
			m_floatingScoreLabels[m_lastLabelScoreUsedIndex].NewScoreLabel(score, criteria, colour);
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("ExitTunnel", this);
		}

		private void Update()
		{
			if (m_ingameOrigin == null && MonoSingleton<Team>.Instance != null && MonoSingleton<Team>.Instance.CurrentCharacter != null)
			{
				m_ingameOrigin = MonoSingleton<Team>.Instance.CurrentCharacter.gameObject;
			}
		}

		private void Event_StartRunning()
		{
			m_ingameOrigin = MonoSingleton<Team>.Instance.CurrentCharacter.gameObject;
		}

		private void Event_ExitTunnel()
		{
			m_ingameOrigin = MonoSingleton<Team>.Instance.CurrentCharacter.gameObject;
		}

		public void LateUpdate()
		{
			m_sourceOrigin = FindFloatingScoreSource(m_ingameOrigin, 0f);
		}

		private Vector3 FindFloatingScoreSource(GameObject sourceObject, float sourceOffset)
		{
			Camera mainCamera = CameraController.Instance.MainCamera;
			if (sourceObject == null || m_canvas.worldCamera == null || mainCamera == null)
			{
				return m_sourceOrigin;
			}
			Vector3 position = sourceObject.transform.position;
			Vector3 zero = Vector3.zero;
			Vector3 sourceOrigin = m_sourceOrigin;
			zero = mainCamera.WorldToViewportPoint(position);
			sourceOrigin = m_canvas.worldCamera.ViewportToWorldPoint(zero);
			sourceOrigin.z = 0f;
			sourceOrigin.y += sourceOffset;
			return sourceOrigin;
		}
	}
}
