using SonicDash.Objects;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Boss
{
	public class BossController : MonoBehaviour
	{
		private BossEggmanBehaviour m_eggmanBoss;

		public BossEggmanBehaviour EggmanBehaviour
		{
			get
			{
				return m_eggmanBoss;
			}
		}

		public BossEggmanWeaponController EggmanWeaponController
		{
			get
			{
				return m_eggmanBoss.WeaponController;
			}
		}

		public BossMovementController MovementController
		{
			get
			{
				return m_eggmanBoss.MovementController;
			}
		}

		public BossEggmanEffectsController EffectsController
		{
			get
			{
				return m_eggmanBoss.EffectsController;
			}
		}

		public void Initialise(bool startBehaviour)
		{
			m_eggmanBoss = GetComponent<BossEggmanBehaviour>();
			if (startBehaviour)
			{
				m_eggmanBoss.StartBehaviour();
			}
		}

		public TrackGeneratorTemplates GetBossTemplates()
		{
			return GetComponent<TrackGeneratorTemplates>();
		}

		public SpeedDescriptor GetSpeedDescriptor()
		{
			return GetComponent<SpeedDescriptor>();
		}

		public void RemoveMinePosition(BossMine mine)
		{
			if (m_eggmanBoss != null)
			{
				m_eggmanBoss.WeaponController.RemoveMinePosition(mine);
			}
		}

		public void AddMinePosition(BossMine mine)
		{
			if (m_eggmanBoss != null)
			{
				m_eggmanBoss.WeaponController.AddMinePosition(mine);
			}
		}
	}
}
