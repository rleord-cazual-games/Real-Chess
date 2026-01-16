using System;
using System.Collections;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Boss
{
	public class BossInteractableMineController : BossMineController, Visitable
	{
		[SerializeField]
		private float m_returnSpeed = 10f;

		[SerializeField]
		private float m_returnArcHeight = 1f;

		[SerializeField]
		private float m_distanceFromBossToExplode = 1f;

		[SerializeField]
		private EffectsReferences m_explosionEffects;

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public void OnAttackedByCharacter()
		{
			StartCoroutine(ReturnToBoss());
		}

		private IEnumerator ReturnToBoss()
		{
			Transform myTransform = base.transform;
			SetShadowEnabled(false);
			DisableCollider();
			float startDistanceFromBoss = (myTransform.position - base.SourceBoss.position).magnitude;
			float startDistanceFromBossRecip = 1f / startDistanceFromBoss;
			Vector3 virtualPosition = myTransform.position;
			while (true)
			{
				virtualPosition = Vector3.MoveTowards(virtualPosition, base.SourceBoss.position, m_returnSpeed * Time.deltaTime);
				float length = (virtualPosition - base.SourceBoss.position).magnitude;
				float arcProgress = length * startDistanceFromBossRecip;
				Vector3 arc = Vector3.up * Mathf.Sin(arcProgress * (float)Math.PI) * m_returnArcHeight;
				myTransform.position = virtualPosition + arc;
				if (length < m_distanceFromBossToExplode)
				{
					break;
				}
				yield return null;
			}
			base.BossBehaviour.WeaponController.DestroyMineController(this, 5f);
			TriggerEffects(m_explosionEffects);
			m_renderableGameObject.gameObject.SetActive(false);
			base.SourceBoss.SendMessageUpwards("OnMineHit");
		}
	}
}
