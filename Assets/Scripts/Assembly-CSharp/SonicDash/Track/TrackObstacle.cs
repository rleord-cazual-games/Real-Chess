using SonicDash.Gameplay;
using UnityEngine;

namespace SonicDash.Track
{
	public class TrackObstacle : TrackPlaceable
	{
		public enum Type
		{
			Block = 0,
			Low = 1,
			Medium = 2,
			High = 3,
			Trap = 4,
			HeightGapBlocker = 5,
			HalfHeightGapBlocker = 6,
			Mine = 7,
			DecorationNormalToRail = 8,
			DecorationRailToNormal = 9,
			DecorationNormalEndFall = 10
		}

		public enum Placement
		{
			Single = 0,
			DoubleLeft = 1,
			DoubleRight = 2,
			DoubleSides = 3,
			Triple = 4
		}

		public const string HardCollidersObjectName = "hardcolliders";

		public const string SoftCollidersObjectName = "softcolliders";

		public Type m_type;

		public Placement m_placement;

		public bool m_isOnlyOverGround;

		public bool m_isOnlySecondLevel;

		public bool m_isTransitionGround;

		public static TrackObstacle SpawnAndPlaceObstacleLike(TrackObstacle original, GameObject parent, Vector3 localPos, Quaternion localRot)
		{
			nwPrefabPool.PoolIdentifier pool = TrackResourcesManager.TrackPools.GetPool(original.name);
			TrackObstacle component = TrackResourcesManager.TrackPools.Spawn(pool).GetComponent<TrackObstacle>();
			component.transform.parent = parent.transform;
			component.transform.localPosition = localPos;
			component.transform.localRotation = localRot;
			return component;
		}

		public void Kill(bool giveScore)
		{
			int charID = -1;
			if (MonoSingleton<DashAttackController>.Instance.GetCurrentCharacterSetupID(ref charID) && MonoSingleton<DashAttackController>.Instance.IsActiveForCharacter(charID))
			{
				MonoSingleton<DashAttackController>.Instance.AddObstacleScore(charID, 1);
			}
			Banish();
			if (MonoSingleton<Dashing>.Instance.IsDashing)
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.SmashedObjectsDuringDash, 1L);
			}
			if (m_type == Type.Mine)
			{
				if (giveScore)
				{
					MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.Mine, 1f);
				}
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.MinesDestroyed, 1L);
			}
			else if (giveScore)
			{
				MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.Smash, 1f);
			}
		}
	}
}
