using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class EnemyAttack : MonoBehaviour, Visitable
	{
		[SerializeField]
		private float m_attackDuration = float.MaxValue;

		[SerializeField]
		private float m_attackPreLoadTime;

		[SerializeField]
		private GameObject m_attackRepresentation;

		private float m_timer;

		public float PreLoadTime
		{
			get
			{
				return m_attackPreLoadTime;
			}
		}

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public void Spawn()
		{
			m_attackRepresentation.SetActive(true);
			m_timer = m_attackDuration;
		}

		public void Kill()
		{
			m_attackRepresentation.SetActive(false);
		}

		public void Clear()
		{
		}

		private void Update()
		{
			m_timer -= Time.deltaTime;
			if (m_timer < 0f)
			{
				base.gameObject.SetActive(false);
				m_attackRepresentation.SetActive(false);
			}
		}
	}
}
