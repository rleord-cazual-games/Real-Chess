using UnityEngine;

namespace SonicDash.Boss
{
	public class BossEggmanAnimationController : MonoBehaviour
	{
		private int m_onOutroTaunt = Animator.StringToHash("OnOutroTaunt");

		private int m_onTakeHit = Animator.StringToHash("OnTakeHit");

		private int m_onTakeHitIndex = Animator.StringToHash("OnTakeHitIndex");

		private int m_onFire = Animator.StringToHash("OnFire");

		private int m_introTaunt = Animator.StringToHash("OnIntro");

		private int m_canFire = Animator.StringToHash("CanFire");

		private int m_canFireMultiple = Animator.StringToHash("CanFireMultiple");

		[SerializeField]
		private Animator m_animator;

		[SerializeField]
		private int m_maxTakeHitVariants = 4;

		public void TriggerOutro()
		{
			SetTrigger(m_onOutroTaunt);
		}

		public void TriggerTakeHit(int ramdomValue)
		{
			SetInt(m_onTakeHitIndex, ramdomValue % m_maxTakeHitVariants);
			SetTrigger(m_onTakeHit);
		}

		public void TriggerFire()
		{
			SetTrigger(m_onFire);
		}

		public void TriggerIntro()
		{
			SetTrigger(m_introTaunt);
		}

		public void SetCanFire(bool canFire)
		{
			SetBool(m_canFire, canFire);
		}

		public void SetCanFireMultiple(bool canFireMultiple)
		{
			SetBool(m_canFireMultiple, canFireMultiple);
		}

		private void SetFloat(int hash, float val)
		{
			if (m_animator != null)
			{
				m_animator.SetFloat(hash, val);
			}
		}

		private void SetInt(int hash, int val)
		{
			if (m_animator != null)
			{
				m_animator.SetInteger(hash, val);
			}
		}

		private void SetBool(int hash, bool val)
		{
			if (m_animator != null)
			{
				m_animator.SetBool(hash, val);
			}
		}

		private void SetTrigger(int hash)
		{
			if (m_animator != null)
			{
				m_animator.SetTrigger(hash);
			}
		}
	}
}
