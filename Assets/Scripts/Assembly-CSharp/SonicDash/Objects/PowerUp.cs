using SonicDash.FTUE;
using SonicDash.Inventory;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class PowerUp : MonoBehaviour, Visitable
	{
		public enum Type
		{
			Enerbeam = 0,
			Magnet = 1,
			SmashMode = 2,
			Shield = 3,
			RingsSmall = 4,
			RingsLarge = 5,
			RandomPowerUp = 6,
			RandomRSRorRingBundles = 7,
			OrbMagnet = 8,
			ScoreDoubler = 9,
			RedStarRing = 10
		}

		public GameObject m_magnetModel;

		public GameObject m_smashModeModel;

		public GameObject m_shieldModel;

		public GameObject m_ringsSmallModel;

		public GameObject m_ringsLargeModel;

		public GameObject m_rsrModel;

		public GameObject m_enerbeamModel;

		public GameObject m_orbMagnetModel;

		public GameObject m_scoreDoublerModel;

		[SerializeField]
		private Type m_powerUpType;

		private static nwPrefabPool.PoolIdentifier s_powerUpPool;

		[SerializeField]
		private bool m_randomIncludesEnerbeam = true;

		[SerializeField]
		private bool m_randomIncludesMagnet = true;

		[SerializeField]
		private bool m_randomIncludesShield = true;

		[SerializeField]
		private bool m_randomIncludesScoreDoubler = true;

		[SerializeField]
		private bool m_alwaysSpawnSuringFTUEIfNotRandom;

		public Type PowerUpType
		{
			get
			{
				return m_powerUpType;
			}
		}

		public bool RandomIncludesEnerbeam
		{
			get
			{
				return m_randomIncludesEnerbeam;
			}
		}

		public bool RandomIncludesMagnet
		{
			get
			{
				return m_randomIncludesMagnet;
			}
		}

		public bool RandomIncludesShield
		{
			get
			{
				return m_randomIncludesShield;
			}
		}

		public bool RandomIncludesScoreDoubler
		{
			get
			{
				return m_randomIncludesScoreDoubler;
			}
		}

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		private void DisableAllModels()
		{
			if (m_magnetModel != null)
			{
				m_magnetModel.SetActive(false);
			}
			if (m_smashModeModel != null)
			{
				m_smashModeModel.SetActive(false);
			}
			if (m_shieldModel != null)
			{
				m_shieldModel.SetActive(false);
			}
			if (m_ringsSmallModel != null)
			{
				m_ringsSmallModel.SetActive(false);
			}
			if (m_ringsLargeModel != null)
			{
				m_ringsLargeModel.SetActive(false);
			}
			if (m_enerbeamModel != null)
			{
				m_enerbeamModel.SetActive(false);
			}
			if (m_rsrModel != null)
			{
				m_rsrModel.SetActive(false);
			}
			if (m_orbMagnetModel != null)
			{
				m_orbMagnetModel.SetActive(false);
			}
			if (m_scoreDoublerModel != null)
			{
				m_scoreDoublerModel.SetActive(false);
			}
		}

		public static PowerUp Spawn(PowerUp source, nwPrefabPool prefabPool, Transform parent, bool isMainTrack)
		{
			Type? type = source.PowerUpType;
			if (!source.m_alwaysSpawnSuringFTUEIfNotRandom || !MonoSingleton<FTUEManager>.Instance.IsFTUEActive() || type == Type.RandomPowerUp)
			{
				if (type == Type.RandomPowerUp)
				{
					type = MonoSingleton<PowerUpManager>.Instance.PickRandomPowerUp(isMainTrack, source);
				}
				else if (type == Type.RandomRSRorRingBundles)
				{
					type = MonoSingleton<PowerUpManager>.Instance.PickRSROrBundles();
				}
				else if (!MonoSingleton<PowerUpManager>.Instance.CanSpawnNoRandomPowerUp(type.GetValueOrDefault(), isMainTrack, source))
				{
					return null;
				}
				if (!type.HasValue)
				{
					return null;
				}
			}
			if (type.GetValueOrDefault() == Type.Enerbeam && type.HasValue && !TracksManager.Instance.CanSpawnEnerbeam())
			{
				return null;
			}
			if (s_powerUpPool == null)
			{
				s_powerUpPool = prefabPool.GetPool("PowerUp");
			}
			PowerUp component = prefabPool.Spawn(s_powerUpPool).GetComponent<PowerUp>();
			component.m_powerUpType = type.GetValueOrDefault();
			if (component.m_powerUpType == Type.RedStarRing)
			{
				MonoSingleton<PowerUpManager>.Instance.RSRSpawned();
			}
			component.transform.parent = parent.transform;
			component.transform.position = Vector3.zero;
			component.transform.rotation = Quaternion.identity;
			component.DisableAllModels();
			if (component.PowerUpType == Type.RedStarRing && component.m_rsrModel != null)
			{
				component.m_rsrModel.SetActive(true);
			}
			else if (component.PowerUpType == Type.Enerbeam && component.m_enerbeamModel != null)
			{
				component.m_enerbeamModel.SetActive(true);
				SpriteInstance instance;
				MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<EnerbeamChanceBehaviour>(out instance);
				if (instance != null)
				{
					instance.SetEffectActive(true);
				}
			}
			else if (component.PowerUpType == Type.Magnet && component.m_magnetModel != null)
			{
				component.m_magnetModel.SetActive(true);
				SpriteInstance instance2;
				RingMagnetChanceBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<RingMagnetChanceBehaviour>(out instance2);
				if (equippedBehaviour != null && instance2 != null)
				{
					instance2.SetEffectActive(true);
				}
			}
			else if (component.PowerUpType == Type.Shield && component.m_shieldModel != null)
			{
				component.m_shieldModel.SetActive(true);
				SpriteInstance instance3;
				ShieldChanceBehaviour equippedBehaviour2 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<ShieldChanceBehaviour>(out instance3);
				if (equippedBehaviour2 != null && instance3 != null)
				{
					instance3.SetEffectActive(true);
				}
			}
			else if (component.PowerUpType == Type.RingsSmall && component.m_ringsSmallModel != null)
			{
				component.m_ringsSmallModel.SetActive(true);
			}
			else if (component.PowerUpType == Type.RingsLarge && component.m_ringsLargeModel != null)
			{
				component.m_ringsLargeModel.SetActive(true);
			}
			else if (component.PowerUpType == Type.ScoreDoubler && component.m_scoreDoublerModel != null)
			{
				component.m_scoreDoublerModel.SetActive(true);
				SpriteInstance instance4;
				TwoTimesMultiplierChanceBehaviour equippedBehaviour3 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<TwoTimesMultiplierChanceBehaviour>(out instance4);
				if (equippedBehaviour3 != null && instance4 != null)
				{
					instance4.SetEffectActive(true);
				}
			}
			return component;
		}

		public void Collect()
		{
			base.gameObject.SetActive(false);
		}
	}
}
