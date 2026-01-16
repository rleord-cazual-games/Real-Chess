using System.Collections;
using System.Collections.Generic;
using SonicDash.Inventory;
using SonicDash.Objects;
using SonicDash.Player;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Templates;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Track
{
	public class TrackSegment : MonoBehaviour
	{
		public enum Type
		{
			Normal = 0,
			TurnLeft = 1,
			TurnRight = 2,
			ForkLeft = 3,
			ForkRight = 4,
			ForkSplit = 5,
			Fork3 = 6,
			Tunnel = 7,
			Rail = 8,
			Energy = 9,
			VariableGap = 10
		}

		private class SpawnVisitor : Visitor
		{
			public TemplateSegment TemplateSegment { get; set; }
		}

		public const int LanesPerSegment = 3;

		private const int MaxValidPieces = 5;

		private static List<TrackPiece> s_validPieces = new List<TrackPiece>(5);

		private static List<TrackPiece> s_finalValidPieces = new List<TrackPiece>(5);

		private const int MaxValidObstacles = 10;

		private static List<TrackObstacle> s_validObstacles = new List<TrackObstacle>(10);

		private static List<TrackObstacle> s_finalValidObstacles = new List<TrackObstacle>(10);

		private Type m_type;

		private TrackPiece[] m_pieces = new TrackPiece[3];

		private LightweightTransform[] m_endPoints = new LightweightTransform[3];

		private List<TrackObstacle> m_obstacles = new List<TrackObstacle>();

		private List<TrackObject> m_objects = new List<TrackObject>();

		private bool[] m_goingToTunnel = new bool[3];

		private bool m_suppressScoring;

		private SpawnVisitor m_spawnVisitor;

		public Type SegmentType
		{
			get
			{
				return m_type;
			}
		}

		public int SegmentNumber { get; set; }

		public TrackSection Section { get; set; }

		public bool SuppressScoring
		{
			get
			{
				return m_suppressScoring;
			}
		}

		public TrackPiece[] Pieces
		{
			get
			{
				return m_pieces;
			}
		}

		public LightweightTransform[] EndPoints
		{
			get
			{
				return m_endPoints;
			}
		}

		public List<TrackObstacle> TrackObstacles
		{
			get
			{
				return m_obstacles;
			}
		}

		public List<TrackObject> TrackObjects
		{
			get
			{
				return m_objects;
			}
		}

		public bool[] GoingToTunnel
		{
			get
			{
				return m_goingToTunnel;
			}
		}

		public Spring GetSpringGoingOtherTrackInSegment(Track.Type otherTrackType)
		{
			for (int i = 0; i < TrackObjects.Count; i++)
			{
				Spring component = TrackObjects[i].GetComponent<Spring>();
				if (component != null && component.SpringType == Spring.Type.Arcing && component.TargetLevel == otherTrackType)
				{
					return component;
				}
			}
			return null;
		}

		public PowerUp FindPowerupInSegment(PowerUp.Type powerupType)
		{
			for (int i = 0; i < TrackObjects.Count; i++)
			{
				PowerUp component = TrackObjects[i].GetComponent<PowerUp>();
				if (component != null && component.PowerUpType == powerupType)
				{
					return component;
				}
			}
			return null;
		}

		public static void TransferPlaceable(TrackSegment fromSegment, TrackSegment toSegment, TrackPlaceable placeable)
		{
			TrackObject trackObject = placeable as TrackObject;
			if (trackObject != null && fromSegment.TrackObjects.Remove(trackObject))
			{
				toSegment.TrackObjects.Add(trackObject);
				return;
			}
			TrackObstacle trackObstacle = placeable as TrackObstacle;
			if (trackObstacle != null && fromSegment.TrackObstacles.Remove(trackObstacle))
			{
				toSegment.TrackObstacles.Add(trackObstacle);
			}
			placeable.transform.parent = toSegment.transform;
		}

		public void AddObstacleByParametersOnRuntime(TrackObstacle.Type type, TrackObstacle.Placement placement, TrackPiece.Lane lane, Vector3 localPos, TrackPiece templatePiece)
		{
			GenerateListOfValidObstacles(type, placement, lane);
			TrackObstacle item = TrackObstacle.SpawnAndPlaceObstacleLike(SelectObstacleFromValid(type, templatePiece), base.gameObject, localPos, Quaternion.identity);
			m_obstacles.Add(item);
		}

		public bool IsFork()
		{
			if (m_type == Type.ForkLeft || m_type == Type.ForkRight || m_type == Type.ForkSplit || m_type == Type.Fork3)
			{
				return true;
			}
			return false;
		}

		public void DeactivatePlaceables()
		{
			for (int i = 0; i < m_obstacles.Count; i++)
			{
				m_obstacles[i].gameObject.SetActive(false);
			}
			for (int j = 0; j < m_objects.Count; j++)
			{
				m_objects[j].gameObject.SetActive(false);
			}
		}

		public void RemovePlaceables(float placeablesRestrictionsStart, float placeablesRestrictionsEnd)
		{
			for (int i = 0; i < m_obstacles.Count; i++)
			{
				GameObject gameObject = m_obstacles[i].gameObject;
				float num = Vector3.Dot(base.transform.forward, gameObject.transform.position);
				if (num > placeablesRestrictionsStart && num < placeablesRestrictionsEnd)
				{
					gameObject.SetActive(false);
				}
			}
			for (int j = 0; j < m_objects.Count; j++)
			{
				GameObject gameObject2 = m_objects[j].gameObject;
				float num2 = Vector3.Dot(base.transform.forward, gameObject2.transform.position);
				if (num2 > placeablesRestrictionsStart && num2 < placeablesRestrictionsEnd)
				{
					gameObject2.SetActive(false);
				}
			}
		}

		public IEnumerator SetSegmentLike(TemplateSegment template, bool restrictGaps, bool blocking)
		{
			for (int i = 0; i < 3; i++)
			{
				if (!(template.Pieces[i] == null))
				{
					TrackPiece piece = SelectPieceFromValid(template.Pieces[i], (TrackPiece.Lane)i, restrictGaps);
					m_pieces[i] = TrackPiece.SpawnPieceLike(piece);
					m_pieces[i].transform.parent = base.transform;
					m_pieces[i].transform.localPosition = template.Pieces[i].transform.localPosition;
					m_pieces[i].transform.localRotation = template.Pieces[i].transform.localRotation;
					m_pieces[i].PieceLane = (TrackPiece.Lane)i;
					m_pieces[i].Level = template.Pieces[i].Level;
					m_pieces[i].Spline.RecalulatePositions();
					if (!blocking)
					{
						yield return new WaitForFixedUpdate();
					}
				}
			}
			GenerateEndPoints();
			for (int j = 0; j < template.Obstacles.Count; j++)
			{
				TrackObstacle obstacleOriginal = template.Obstacles[j].GetComponent<TrackObstacle>();
				GenerateListOfValidObstacles(obstacleOriginal);
				TrackObstacle obstacle = TrackObstacle.SpawnAndPlaceObstacleLike(SelectObstacleFromValid(obstacleOriginal.m_type, template.Pieces[(int)obstacleOriginal.m_lane]), base.gameObject, obstacleOriginal.transform.localPosition, obstacleOriginal.transform.localRotation);
				m_obstacles.Add(obstacle);
				obstacle.CopyMovability(template.Obstacles[j].GetComponent<TrackMovable>());
				obstacle.SetLaneLike(obstacleOriginal);
				if (!blocking)
				{
					yield return new WaitForFixedUpdate();
				}
			}
			for (int k = 0; k < template.Objects.Count; k++)
			{
				if (!(template.Objects[k] == null))
				{
					m_spawnVisitor.TemplateSegment = template;
					Visitable element = template.Objects[k].GetComponent(typeof(Visitable)) as Visitable;
					if (element != null)
					{
						element.Accept(m_spawnVisitor);
					}
					if (!blocking)
					{
						yield return new WaitForFixedUpdate();
					}
				}
			}
			m_goingToTunnel = template.GoingToTunnels;
			m_type = template.m_type;
			m_suppressScoring = template.m_suppressScoring;
		}

		private IEnumerator SetObstacles(TemplateSegment template)
		{
			for (int i = 0; i < template.Obstacles.Count; i++)
			{
				TrackObstacle obstacleOriginal = template.Obstacles[i].GetComponent<TrackObstacle>();
				GenerateListOfValidObstacles(obstacleOriginal);
				TrackObstacle obstacle = TrackObstacle.SpawnAndPlaceObstacleLike(SelectObstacleFromValid(obstacleOriginal.m_type, template.Pieces[(int)obstacleOriginal.m_lane]), base.gameObject, obstacleOriginal.transform.localPosition, obstacleOriginal.transform.localRotation);
				m_obstacles.Add(obstacle);
				obstacle.CopyMovability(template.Obstacles[i].GetComponent<TrackMovable>());
				obstacle.SetLaneLike(obstacleOriginal);
				yield return new WaitForFixedUpdate();
			}
		}

		private void SpawnSpring(Visitable element, Visitor visitor)
		{
			Spring spring = (Spring)element;
			if (spring.SpringType != Spring.Type.Arcing || spring.TargetLevel != Track.Type.Rails || TracksManager.Instance.CanSpawnRail())
			{
				Spring spring2 = Spring.Spawn(spring, TrackResourcesManager.ObjectPools, base.transform, Section);
				if (spring2.SpringType == Spring.Type.Arcing && spring2.TargetLevel == Track.Type.Rails)
				{
					TracksManager.Instance.SetRailOrEnerbeamHasSpawnedThisSegmentFlag();
				}
				OnSpawnFinish(spring2, (Spring)element, ((SpawnVisitor)visitor).TemplateSegment);
			}
		}

		private void SpawnReference(Visitable element, Visitor visitor)
		{
			Reference newComponent = Reference.Spawn((Reference)element, TrackResourcesManager.ObjectPools, base.transform, Section);
			OnSpawnFinish(newComponent, (Reference)element, ((SpawnVisitor)visitor).TemplateSegment);
		}

		private void SpawnRingStreak(Visitable element, Visitor visitor)
		{
			LightWeightRingStreak newComponent = LightWeightRingStreak.Spawn((LightWeightRingStreak)element, TrackResourcesManager.ObjectPools, base.transform, Section);
			OnSpawnFinish(newComponent, (LightWeightRingStreak)element, ((SpawnVisitor)visitor).TemplateSegment);
		}

		private void SpawnDashpad(Visitable element, Visitor visitor)
		{
			Dashpad newComponent = Dashpad.Spawn((Dashpad)element, TrackResourcesManager.ObjectPools, base.transform);
			OnSpawnFinish(newComponent, (Dashpad)element, ((SpawnVisitor)visitor).TemplateSegment);
		}

		private void SpawnHoop(Visitable element, Visitor visitor)
		{
			Hoop newComponent = Hoop.Spawn((Hoop)element, TrackResourcesManager.ObjectPools, base.transform);
			OnSpawnFinish(newComponent, (Hoop)element, ((SpawnVisitor)visitor).TemplateSegment);
		}

		private void SpawnOverlayTrigger(Visitable element, Visitor visitor)
		{
			OverlayTrigger newComponent = OverlayTrigger.Spawn((OverlayTrigger)element, TrackResourcesManager.ObjectPools, base.transform);
			OnSpawnFinish(newComponent, (OverlayTrigger)element, ((SpawnVisitor)visitor).TemplateSegment);
		}

		private void SpawnRewindCheckpoint(Visitable element, Visitor visitor)
		{
			RewindCheckpoint newComponent = RewindCheckpoint.Spawn((RewindCheckpoint)element, TrackResourcesManager.ObjectPools, base.transform);
			OnSpawnFinish(newComponent, (RewindCheckpoint)element, ((SpawnVisitor)visitor).TemplateSegment);
		}

		private void SpawnSlowdownCheckpoint(Visitable element, Visitor visitor)
		{
			SlowdownCheckpoint newComponent = SlowdownCheckpoint.Spawn((SlowdownCheckpoint)element, TrackResourcesManager.ObjectPools, base.transform);
			OnSpawnFinish(newComponent, (SlowdownCheckpoint)element, ((SpawnVisitor)visitor).TemplateSegment);
		}

		private void SpawnPowerup(Visitable element, Visitor visitor)
		{
			bool isMainTrack = GetComponentInParent<Track>().TrackType == Track.Type.Main;
			PowerUp powerUp = PowerUp.Spawn((PowerUp)element, TrackResourcesManager.ObjectPools, base.transform, isMainTrack);
			if (powerUp != null)
			{
				if (powerUp.PowerUpType == PowerUp.Type.Enerbeam)
				{
					TracksManager.Instance.SetRailOrEnerbeamHasSpawnedThisSegmentFlag();
				}
				OnSpawnFinish(powerUp, (PowerUp)element, ((SpawnVisitor)visitor).TemplateSegment);
			}
		}

		private void SpawnEnemy(Visitable element, Visitor visitor)
		{
			Enemy newComponent = Enemy.Spawn((Enemy)element, TrackResourcesManager.ObjectPools, base.transform);
			OnSpawnFinish(newComponent, (Enemy)element, ((SpawnVisitor)visitor).TemplateSegment);
		}

		private void SpawnSplitter(Visitable element, Visitor visitor)
		{
			Splitter newComponent = Splitter.Spawn((Splitter)element, TrackResourcesManager.ObjectPools, base.transform);
			OnSpawnFinish(newComponent, (Splitter)element, ((SpawnVisitor)visitor).TemplateSegment);
		}

		private void SpawnBossMine(Visitable element, Visitor visitor)
		{
			BossMine newComponent = BossMine.Spawn((BossMine)element, TrackResourcesManager.ObjectPools, base.transform);
			OnSpawnFinish(newComponent, (BossMine)element, ((SpawnVisitor)visitor).TemplateSegment);
		}

		private void OnSpawnFinish(MonoBehaviour newComponent, MonoBehaviour originalComponent, TemplateSegment template)
		{
			if (!(newComponent != null))
			{
				return;
			}
			TrackObject component = newComponent.GetComponent<TrackObject>();
			TrackObject component2 = originalComponent.GetComponent<TrackObject>();
			if (!(component != null))
			{
				return;
			}
			component.m_enerbeamAngle = component2.m_enerbeamAngle;
			m_objects.Add(component);
			component.transform.parent = base.transform;
			component.transform.localPosition = component2.transform.localPosition;
			if (template.m_type == Type.Energy)
			{
				if (MonoSingleton<Team>.Instance != null && MonoSingleton<Team>.Instance.CurrentCharacter != null)
				{
					component.m_enerbeamAngle = Mathf.Clamp(component.m_enerbeamAngle, 0f - MonoSingleton<Team>.Instance.CurrentCharacter.EnerbeamMaxAngle, MonoSingleton<Team>.Instance.CurrentCharacter.EnerbeamMaxAngle);
				}
				float num = ((!(MonoSingleton<Team>.Instance.CurrentCharacter != null)) ? MonoSingleton<CharacterDefaultParameters>.Instance.m_enerbeamControllerParameters.m_enerbeamHangingDistance : MonoSingleton<Team>.Instance.CurrentCharacter.EnerbeamHangingDistance);
				num += 0.75f;
				component.UpdateHangPosition(num);
			}
			else
			{
				component.transform.localRotation = component2.transform.localRotation;
			}
			component.CopyMovability(component2.GetComponent<TrackMovable>());
			component.SetLaneLike(component2.GetComponent<TrackPlaceable>());
		}

		private IEnumerator SetObjects(TemplateSegment template)
		{
			for (int i = 0; i < template.Objects.Count; i++)
			{
				if (!(template.Objects[i] == null))
				{
					m_spawnVisitor.TemplateSegment = template;
					Visitable element = template.Objects[i].GetComponent(typeof(Visitable)) as Visitable;
					if (element != null)
					{
						element.Accept(m_spawnVisitor);
					}
					yield return new WaitForFixedUpdate();
				}
			}
		}

		public void GenerateEndPoints()
		{
			Vector3 vector = new Vector3(0f, 0f, 0f);
			for (int i = 0; i < 3; i++)
			{
				if (m_pieces[i] != null)
				{
					m_pieces[i].Spline.RecalulatePositions();
					m_endPoints[i].Location = m_pieces[i].GetEndOfPiece().Location;
					m_endPoints[i].Orientation = m_pieces[i].GetEndOfPiece().Orientation;
				}
				else if (m_type == Type.VariableGap)
				{
					vector = base.transform.position;
					switch (i)
					{
					case 0:
						vector.x = -1.6f;
						break;
					case 2:
						vector.x = 1.6f;
						break;
					}
					Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
					vector.z += currentCharacter.TrackRunner.CurrentSpeed * currentCharacter.JumpTimeLength * currentCharacter.VariableGapProportionOfTotalJumpDistance;
					m_endPoints[i].Location = vector;
					m_endPoints[i].Orientation = Quaternion.identity;
				}
			}
		}

		public void Despawn()
		{
			PowerUp powerUp = FindPowerupInSegment(PowerUp.Type.Enerbeam);
			if (powerUp != null)
			{
				SpriteInstance instance;
				EnerbeamChanceBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<EnerbeamChanceBehaviour>(out instance);
				if (equippedBehaviour != null && instance != null)
				{
					instance.SetEffectActive(false);
				}
			}
			PowerUp powerUp2 = FindPowerupInSegment(PowerUp.Type.Magnet);
			if (powerUp2 != null)
			{
				SpriteInstance instance2;
				RingMagnetChanceBehaviour equippedBehaviour2 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<RingMagnetChanceBehaviour>(out instance2);
				if (equippedBehaviour2 != null && instance2 != null)
				{
					instance2.SetEffectActive(false);
				}
			}
			PowerUp powerUp3 = FindPowerupInSegment(PowerUp.Type.Shield);
			if (powerUp3 != null)
			{
				SpriteInstance instance3;
				ShieldChanceBehaviour equippedBehaviour3 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<ShieldChanceBehaviour>(out instance3);
				if (equippedBehaviour3 != null && instance3 != null)
				{
					instance3.SetEffectActive(false);
				}
			}
			for (int i = 0; i < 3; i++)
			{
				if (m_pieces[i] != null)
				{
					m_pieces[i].Despawn();
					m_pieces[i] = null;
				}
			}
			for (int num = m_obstacles.Count - 1; num >= 0; num--)
			{
				TrackPlaceable trackPlaceable = m_obstacles[num];
				m_obstacles.RemoveAt(num);
				trackPlaceable.Despawn();
			}
			for (int num2 = m_objects.Count - 1; num2 >= 0; num2--)
			{
				TrackPlaceable trackPlaceable = m_objects[num2];
				m_objects.RemoveAt(num2);
				trackPlaceable.Despawn();
			}
			TrackResourcesManager.TrackPools.Despawn(base.gameObject);
		}

		public TrackPiece GetPiece(TrackPiece.Lane lane)
		{
			return m_pieces[(int)lane];
		}

		public TrackPiece FindNearestPiece(Vector3 position)
		{
			TrackPiece trackPiece = null;
			float num = float.MaxValue;
			for (int i = 0; i < m_pieces.Length; i++)
			{
				if (trackPiece == null)
				{
					trackPiece = m_pieces[i];
					continue;
				}
				Vector3 position2 = m_pieces[i].transform.position;
				float sqrMagnitude = (position2 - position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					trackPiece = m_pieces[i];
					num = sqrMagnitude;
				}
			}
			return trackPiece;
		}

		public int DiffLevelWithPrevious(TrackSegment previous, int laneIndex)
		{
			int num = 0;
			switch (previous.Pieces[laneIndex].PieceType)
			{
			case TrackPiece.Type.Down:
			case TrackPiece.Type.SteepDown:
				num = -2;
				break;
			case TrackPiece.Type.HalfDown:
			case TrackPiece.Type.SteepHalfDown:
				num = -1;
				break;
			case TrackPiece.Type.Up:
			case TrackPiece.Type.SteepUp:
				num = 2;
				break;
			case TrackPiece.Type.HalfUp:
			case TrackPiece.Type.SteepHalfUp:
				num = 1;
				break;
			}
			return num + (previous.Pieces[laneIndex].Level - m_pieces[laneIndex].Level);
		}

		public static void RemoveReferenceToTrackPrefabs()
		{
			s_validPieces.Clear();
			s_finalValidPieces.Clear();
			s_validObstacles.Clear();
			s_finalValidObstacles.Clear();
		}

		private void Awake()
		{
			m_spawnVisitor = new SpawnVisitor();
			m_spawnVisitor.AddVisitor(typeof(Spring), SpawnSpring);
			m_spawnVisitor.AddVisitor(typeof(Reference), SpawnReference);
			m_spawnVisitor.AddVisitor(typeof(LightWeightRingStreak), SpawnRingStreak);
			m_spawnVisitor.AddVisitor(typeof(Dashpad), SpawnDashpad);
			m_spawnVisitor.AddVisitor(typeof(Hoop), SpawnHoop);
			m_spawnVisitor.AddVisitor(typeof(OverlayTrigger), SpawnOverlayTrigger);
			m_spawnVisitor.AddVisitor(typeof(RewindCheckpoint), SpawnRewindCheckpoint);
			m_spawnVisitor.AddVisitor(typeof(SlowdownCheckpoint), SpawnSlowdownCheckpoint);
			m_spawnVisitor.AddVisitor(typeof(PowerUp), SpawnPowerup);
			m_spawnVisitor.AddVisitor(typeof(Enemy), SpawnEnemy);
			m_spawnVisitor.AddVisitor(typeof(Splitter), SpawnSplitter);
			m_spawnVisitor.AddVisitor(typeof(BossMine), SpawnBossMine);
		}

		private TrackPiece SelectPieceFromValid(TrackPiece templatePiece, TrackPiece.Lane lane, bool restrictGaps)
		{
			s_finalValidPieces.Clear();
			s_validPieces.Clear();
			TrackPiece.Type type = ((!restrictGaps) ? TrackPiece.Type.Gap : TrackPiece.Type.Straight);
			TrackPiece.Type type2 = ((templatePiece.PieceType != TrackPiece.Type.Gap) ? templatePiece.PieceType : type);
			bool overGroundNeeded;
			bool secondLevelNeeded;
			IsOverGroundNeeded(templatePiece, out overGroundNeeded, out secondLevelNeeded);
			bool flag = IsTransitionGroundNeeded(templatePiece);
			for (int i = 0; i < TrackResourcesManager.Instance.Pieces.Count; i++)
			{
				TrackPiece trackPiece = TrackResourcesManager.Instance.Pieces[i];
				if (trackPiece.PieceType == type2 && trackPiece.IsRail == templatePiece.IsRail && trackPiece.IsEnerbeam == templatePiece.IsEnerbeam && (trackPiece.PieceLane == TrackPiece.Lane.Any || trackPiece.PieceLane == templatePiece.PieceLane))
				{
					s_validPieces.Add(trackPiece);
					if (trackPiece.IsOnlyOverGround == overGroundNeeded && trackPiece.IsOnlySecondLvel == secondLevelNeeded && trackPiece.IsTransitionGround == flag)
					{
						s_finalValidPieces.Add(trackPiece);
					}
				}
			}
			if (s_finalValidPieces.Count > 0)
			{
				return s_finalValidPieces[Random.Range(0, s_finalValidPieces.Count)];
			}
			return s_validPieces[Random.Range(0, s_validPieces.Count)];
		}

		private void IsOverGroundNeeded(TrackPiece templatePiece, out bool overGroundNeeded, out bool secondLevelNeeded)
		{
			overGroundNeeded = false;
			secondLevelNeeded = false;
			switch (templatePiece.Level)
			{
			case 2:
				secondLevelNeeded = true;
				break;
			case 1:
				if (templatePiece.PieceType == TrackPiece.Type.Up || templatePiece.PieceType == TrackPiece.Type.SteepUp || templatePiece.PieceType == TrackPiece.Type.HalfUp || templatePiece.PieceType == TrackPiece.Type.SteepHalfUp)
				{
					secondLevelNeeded = true;
				}
				else if (templatePiece.PieceType != TrackPiece.Type.Down && templatePiece.PieceType != TrackPiece.Type.SteepDown)
				{
					overGroundNeeded = true;
				}
				break;
			case 0:
				if (templatePiece.PieceType == TrackPiece.Type.Up || templatePiece.PieceType == TrackPiece.Type.SteepUp)
				{
					secondLevelNeeded = true;
				}
				else if (templatePiece.PieceType == TrackPiece.Type.HalfUp || templatePiece.PieceType == TrackPiece.Type.SteepHalfUp)
				{
					overGroundNeeded = true;
				}
				break;
			case -2:
			case -1:
				break;
			}
		}

		private bool IsTransitionGroundNeeded(TrackPiece templatePiece)
		{
			switch (templatePiece.Level)
			{
			case 2:
				return false;
			case 1:
				if (templatePiece.PieceType == TrackPiece.Type.Down || templatePiece.PieceType == TrackPiece.Type.SteepDown)
				{
					return true;
				}
				return false;
			case 0:
				return false;
			case -1:
				if (templatePiece.PieceType == TrackPiece.Type.Up || templatePiece.PieceType == TrackPiece.Type.SteepUp)
				{
					return true;
				}
				return false;
			default:
				return false;
			}
		}

		private void IsOverGroundNeeded(TrackObstacle.Type templateObstacleType, TrackPiece templatePiece, out bool overGroundNeeded, out bool secondLevelNeeded)
		{
			overGroundNeeded = false;
			secondLevelNeeded = false;
			switch (templatePiece.Level)
			{
			case 2:
				if (templateObstacleType != TrackObstacle.Type.HalfHeightGapBlocker)
				{
					secondLevelNeeded = true;
				}
				else
				{
					overGroundNeeded = true;
				}
				break;
			case 1:
				switch (templateObstacleType)
				{
				case TrackObstacle.Type.DecorationNormalToRail:
				case TrackObstacle.Type.DecorationRailToNormal:
					overGroundNeeded = true;
					break;
				case TrackObstacle.Type.HalfHeightGapBlocker:
					overGroundNeeded = true;
					break;
				default:
					if (templateObstacleType != TrackObstacle.Type.DecorationNormalToRail && templateObstacleType != TrackObstacle.Type.DecorationRailToNormal)
					{
						break;
					}
					goto case TrackObstacle.Type.DecorationNormalEndFall;
				case TrackObstacle.Type.DecorationNormalEndFall:
					if (templatePiece.PieceType != TrackPiece.Type.Down && templatePiece.PieceType != TrackPiece.Type.SteepDown)
					{
						overGroundNeeded = true;
					}
					break;
				}
				break;
			case 0:
				if ((templatePiece.PieceType == TrackPiece.Type.Up || templatePiece.PieceType == TrackPiece.Type.SteepUp || templatePiece.PieceType == TrackPiece.Type.HalfUp || templatePiece.PieceType == TrackPiece.Type.SteepHalfUp) && templateObstacleType != TrackObstacle.Type.DecorationRailToNormal && templateObstacleType != TrackObstacle.Type.DecorationNormalToRail)
				{
					overGroundNeeded = true;
				}
				break;
			case -1:
				if ((templatePiece.PieceType == TrackPiece.Type.Up || templatePiece.PieceType == TrackPiece.Type.SteepUp) && templateObstacleType != TrackObstacle.Type.DecorationRailToNormal && templateObstacleType != TrackObstacle.Type.DecorationNormalToRail)
				{
					overGroundNeeded = true;
				}
				break;
			case -2:
				break;
			}
		}

		private bool IsTransitionGroundNeeded(TrackObstacle.Type templateObstacleType, TrackPiece templatePiece)
		{
			switch (templatePiece.Level)
			{
			case 2:
				return false;
			case 1:
				if (templateObstacleType == TrackObstacle.Type.HeightGapBlocker)
				{
					return true;
				}
				return false;
			default:
				return false;
			}
		}

		private void GenerateListOfValidObstacles(TrackObstacle template)
		{
			s_validObstacles.Clear();
			s_finalValidObstacles.Clear();
			for (int i = 0; i < TrackResourcesManager.Instance.Obstacles.Count; i++)
			{
				if (TrackResourcesManager.Instance.Obstacles[i].m_type == template.m_type && TrackResourcesManager.Instance.Obstacles[i].m_placement == template.m_placement && (TrackResourcesManager.Instance.Obstacles[i].m_lane == template.m_lane || TrackResourcesManager.Instance.Obstacles[i].m_lane == TrackPiece.Lane.Any))
				{
					s_validObstacles.Add(TrackResourcesManager.Instance.Obstacles[i]);
				}
			}
		}

		private void GenerateListOfValidObstacles(TrackObstacle.Type type, TrackObstacle.Placement placement, TrackPiece.Lane lane)
		{
			s_validObstacles.Clear();
			s_finalValidObstacles.Clear();
			for (int i = 0; i < TrackResourcesManager.Instance.Obstacles.Count; i++)
			{
				if (TrackResourcesManager.Instance.Obstacles[i].m_type == type && TrackResourcesManager.Instance.Obstacles[i].m_placement == placement && (TrackResourcesManager.Instance.Obstacles[i].m_lane == lane || TrackResourcesManager.Instance.Obstacles[i].m_lane == TrackPiece.Lane.Any))
				{
					s_validObstacles.Add(TrackResourcesManager.Instance.Obstacles[i]);
				}
			}
		}

		private TrackObstacle SelectObstacleFromValid(TrackObstacle.Type templateObstacleType, TrackPiece templatePiece)
		{
			bool overGroundNeeded;
			bool secondLevelNeeded;
			IsOverGroundNeeded(templateObstacleType, templatePiece, out overGroundNeeded, out secondLevelNeeded);
			bool flag = IsTransitionGroundNeeded(templateObstacleType, templatePiece);
			for (int i = 0; i < s_validObstacles.Count; i++)
			{
				if (s_validObstacles[i].m_isOnlyOverGround == overGroundNeeded && s_validObstacles[i].m_isOnlySecondLevel == secondLevelNeeded && s_validObstacles[i].m_isTransitionGround == flag)
				{
					s_finalValidObstacles.Add(s_validObstacles[i]);
				}
			}
			if (s_finalValidObstacles.Count > 0)
			{
				return s_finalValidObstacles[Random.Range(0, s_finalValidObstacles.Count)];
			}
			return s_validObstacles[Random.Range(0, s_validObstacles.Count)];
		}
	}
}
