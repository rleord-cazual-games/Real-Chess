using System.Collections;
using System.Collections.Generic;
using SonicDash.Objects;
using SonicDash.Templates;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Track
{
	public class Track : MonoBehaviour
	{
		public enum Type
		{
			Main = 0,
			Rails = 1,
			Enerbeam = 2
		}

		private class HideVisitor : Visitor
		{
			public bool Revealing { get; set; }
		}

		public List<TrackSection> m_sections = new List<TrackSection>();

		public List<TrackSegment> m_segments = new List<TrackSegment>();

		private int m_trackLength;

		[SerializeField]
		private Type m_trackType;

		[SerializeField]
		private GameObject m_startDecorator;

		[SerializeField]
		private GameObject m_endDecorator;

		private HideVisitor m_hideVisitor;

		public Type TrackType
		{
			get
			{
				return m_trackType;
			}
		}

		public int TrackLength
		{
			get
			{
				return m_trackLength;
			}
			set
			{
				m_trackLength = value;
			}
		}

		public TrackSegment GetNextSegment(TrackSegment currentSegment)
		{
			int num = m_segments.IndexOf(currentSegment);
			return (num != m_segments.Count - 1) ? m_segments[num + 1] : null;
		}

		public TrackSegment GetPreviousSegment(TrackSegment currentSegment)
		{
			int num = m_segments.IndexOf(currentSegment);
			return (num > 0) ? m_segments[num - 1] : null;
		}

		public TrackSegment GetLastSegment()
		{
			return (m_segments.Count != 0) ? m_segments[m_segments.Count - 1] : null;
		}

		public TrackSegment FindNearestSegment(Vector3 position)
		{
			TrackSegment trackSegment = null;
			float num = float.MaxValue;
			for (int i = 0; i < m_segments.Count; i++)
			{
				Vector3 position2 = m_segments[i].transform.position;
				float sqrMagnitude = (position2 - position).sqrMagnitude;
				if (trackSegment == null)
				{
					trackSegment = m_segments[i];
					num = sqrMagnitude;
				}
				else if (sqrMagnitude < num)
				{
					trackSegment = m_segments[i];
					num = sqrMagnitude;
				}
			}
			return trackSegment;
		}

		public void StartSection(string name, TrackPiece.Lane lane)
		{
			TrackSection component = TrackResourcesManager.TrackPools.Spawn(TrackResourcesManager.TrackPools.GetPool("PooledSection")).GetComponent<TrackSection>();
			component.transform.parent = base.transform;
			TrackSegment lastSegment = GetLastSegment();
			if (lastSegment != null)
			{
				PlaceSectionAfterSegment(component, GetLastSegment(), lane);
			}
			else
			{
				PlaceSection(component.transform, new LightweightTransform(base.transform));
			}
			component.name = string.Format("Section: {0}", name);
			component.OnSpawn();
			m_sections.Add(component);
		}

		public IEnumerator CreateNextSegmentLike(TemplateSection section, TemplateSegment template, TrackPiece.Lane lane, bool restrictGaps, bool blocking)
		{
			TrackSegment newSegment = SpawnSegment(section, template);
			if (m_segments.Count == 0)
			{
				PlaceSegment(newSegment.transform, new LightweightTransform(base.transform));
				if (m_startDecorator != null)
				{
					m_startDecorator.transform.position = newSegment.transform.position;
					m_startDecorator.SetActive(true);
				}
			}
			else
			{
				PlaceSegmentAfter(newSegment, GetLastSegment(), lane);
			}
			yield return StartCoroutine(newSegment.SetSegmentLike(template, restrictGaps, blocking));
			if (m_endDecorator != null)
			{
				m_endDecorator.transform.position = newSegment.EndPoints[1].Location;
				m_endDecorator.SetActive(true);
			}
			m_segments.Add(newSegment);
			m_trackLength++;
			if (m_trackType == Type.Main && AreDecorationsNeeded(newSegment))
			{
				yield return StartCoroutine(AddDecorations(newSegment, blocking));
			}
			Spring.FixUp(newSegment.TrackObjects);
			LightWeightRingStreak.FixUp(newSegment.TrackObjects, m_sections[m_sections.Count - 1]);
			m_sections[m_sections.Count - 1].OnSegmentsMoved();
		}

		public void DespawnSegmentAtIndex(int index)
		{
			TrackSection section = m_segments[index].Section;
			section.Segments.Remove(m_segments[index]);
			if (section.Segments.Count == 0)
			{
				TrackResourcesManager.TrackPools.Despawn(section.gameObject);
				section.OnDespawn();
				m_sections.Remove(section);
			}
			m_segments[index].Despawn();
			m_segments.RemoveAt(index);
			if (index == 0 && m_startDecorator != null)
			{
				m_startDecorator.SetActive(false);
			}
			if (m_segments.Count == 0 && m_endDecorator != null)
			{
				m_endDecorator.SetActive(false);
			}
		}

		public void RemoveTunnelSegmentsUntil(int remaining, TrackSegment startSegment)
		{
			for (int i = 0; i < m_segments.Count; i++)
			{
				if (m_segments[i] == startSegment)
				{
					remaining += i;
					break;
				}
			}
			int num = m_segments.Count;
			while (num >= remaining && m_segments[num - 1].SegmentType == TrackSegment.Type.Tunnel)
			{
				DespawnSegmentAtIndex(num - 1);
				num--;
			}
		}

		public void PlaceSegmentAfter(TrackSegment segmentToPlace, TrackSegment reference, TrackPiece.Lane lane)
		{
			PlaceSegment(segmentToPlace.transform, reference.EndPoints[(int)lane]);
		}

		public void PlaceSectionAfterSegment(TrackSection sectionToPlace, TrackSegment reference, TrackPiece.Lane lane)
		{
			PlaceSection(sectionToPlace.transform, reference.EndPoints[(int)lane]);
		}

		public void Clear()
		{
			while (m_segments.Count > 0)
			{
				DespawnSegmentAtIndex(0);
			}
			m_trackLength = 0;
		}

		public void DespawnEverythingBeforeTunnel()
		{
			while (m_segments.Count > 0 && m_segments[0].SegmentType != TrackSegment.Type.Tunnel)
			{
				DespawnSegmentAtIndex(0);
			}
		}

		public void BanishPlaceablesAround(TrackSegment segment, Vector3 position, float distance, bool inFront, bool inBack)
		{
			List<TrackObject> objects = new List<TrackObject>();
			List<TrackObstacle> obstacles = new List<TrackObstacle>();
			GetObjectsNear(segment, position, distance, TrackPiece.Lane.Any, inFront, inBack, ref objects);
			GetObstaclesNear(segment, position, distance, TrackPiece.Lane.Any, inFront, inBack, ref obstacles);
			for (int i = 0; i < objects.Count; i++)
			{
				Enemy component = objects[i].GetComponent<Enemy>();
				if ((bool)component)
				{
					objects[i].Banish();
				}
				EnemyAttack component2 = objects[i].GetComponent<EnemyAttack>();
				if ((bool)component2)
				{
					objects[i].Banish();
				}
				BossMine component3 = objects[i].GetComponent<BossMine>();
				if ((bool)component3)
				{
					objects[i].Banish();
				}
			}
			for (int j = 0; j < obstacles.Count; j++)
			{
				if (obstacles[j].m_type != TrackObstacle.Type.HalfHeightGapBlocker && obstacles[j].m_type != TrackObstacle.Type.HeightGapBlocker && obstacles[j].m_type != TrackObstacle.Type.DecorationNormalEndFall && obstacles[j].m_type != TrackObstacle.Type.DecorationNormalToRail && obstacles[j].m_type != TrackObstacle.Type.DecorationRailToNormal)
				{
					obstacles[j].Banish();
				}
			}
		}

		public void GetObjectsNear(TrackSegment currentSegment, Vector3 charPosition, float distance, TrackPiece.Lane lane, bool inFront, bool inBack, ref List<TrackObject> objects)
		{
			objects.Clear();
			float num = distance * distance;
			TrackSegment previousSegment = GetPreviousSegment(currentSegment);
			TrackSegment nextSegment = GetNextSegment(currentSegment);
			if ((bool)previousSegment)
			{
				for (int i = 0; i < previousSegment.TrackObjects.Count; i++)
				{
					Vector3 rhs = previousSegment.TrackObjects[i].transform.position - charPosition;
					if (rhs.sqrMagnitude <= num)
					{
						float num2 = Vector3.Dot(Vector3.forward, rhs);
						if (((num2 < 0f && inBack) || (num2 >= 0f && inFront)) && (previousSegment.TrackObjects[i].m_lane == lane || lane == TrackPiece.Lane.Any))
						{
							objects.Add(previousSegment.TrackObjects[i]);
						}
					}
				}
			}
			for (int j = 0; j < currentSegment.TrackObjects.Count; j++)
			{
				Vector3 rhs = currentSegment.TrackObjects[j].transform.position - charPosition;
				if (rhs.sqrMagnitude <= num)
				{
					float num3 = Vector3.Dot(Vector3.forward, rhs);
					if (((num3 < 0f && inBack) || (num3 >= 0f && inFront)) && (currentSegment.TrackObjects[j].m_lane == lane || lane == TrackPiece.Lane.Any))
					{
						objects.Add(currentSegment.TrackObjects[j]);
					}
				}
			}
			if (!nextSegment)
			{
				return;
			}
			for (int k = 0; k < nextSegment.TrackObjects.Count; k++)
			{
				Vector3 rhs = nextSegment.TrackObjects[k].transform.position - charPosition;
				if (rhs.sqrMagnitude <= num)
				{
					float num4 = Vector3.Dot(Vector3.forward, rhs);
					if (((num4 < 0f && inBack) || (num4 >= 0f && inFront)) && (nextSegment.TrackObjects[k].m_lane == lane || lane == TrackPiece.Lane.Any))
					{
						objects.Add(nextSegment.TrackObjects[k]);
					}
				}
			}
		}

		public TrackObject GetNearestObject(TrackSegment currentSegment, Vector3 charPosition, float distance, TrackPiece.Lane lane, bool inFront, bool inBack)
		{
			float sqrDistance = distance * distance;
			float closestDist = float.MaxValue;
			TrackObject closestObject = null;
			TrackSegment previousSegment = GetPreviousSegment(currentSegment);
			TrackSegment nextSegment = GetNextSegment(currentSegment);
			if ((bool)previousSegment)
			{
				GetNearestObjectSegmentHelper(previousSegment, charPosition, sqrDistance, lane, inFront, inBack, ref closestDist, ref closestObject);
			}
			GetNearestObjectSegmentHelper(currentSegment, charPosition, sqrDistance, lane, inFront, inBack, ref closestDist, ref closestObject);
			if ((bool)nextSegment)
			{
				GetNearestObjectSegmentHelper(nextSegment, charPosition, sqrDistance, lane, inFront, inBack, ref closestDist, ref closestObject);
			}
			return closestObject;
		}

		private void GetNearestObjectSegmentHelper(TrackSegment segment, Vector3 charPosition, float sqrDistance, TrackPiece.Lane lane, bool inFront, bool inBack, ref float closestDist, ref TrackObject closestObject)
		{
			for (int i = 0; i < segment.TrackObjects.Count; i++)
			{
				Vector3 rhs = segment.TrackObjects[i].transform.position - charPosition;
				if (rhs.sqrMagnitude <= sqrDistance && rhs.sqrMagnitude < closestDist)
				{
					float num = Vector3.Dot(Vector3.forward, rhs);
					if (((num < 0f && inBack) || (num >= 0f && inFront)) && (segment.TrackObjects[i].m_lane == lane || lane == TrackPiece.Lane.Any))
					{
						closestDist = rhs.sqrMagnitude;
						closestObject = segment.TrackObjects[i];
					}
				}
			}
		}

		public void GetObstaclesNear(TrackSegment currentSegment, Vector3 charPosition, float distance, TrackPiece.Lane lane, bool inFront, bool inBack, ref List<TrackObstacle> obstacles)
		{
			obstacles.Clear();
			float num = distance * distance;
			TrackSegment previousSegment = GetPreviousSegment(currentSegment);
			TrackSegment nextSegment = GetNextSegment(currentSegment);
			if ((bool)previousSegment)
			{
				for (int i = 0; i < previousSegment.TrackObstacles.Count; i++)
				{
					Vector3 rhs = previousSegment.TrackObstacles[i].transform.position - charPosition;
					if (rhs.sqrMagnitude <= num)
					{
						float num2 = Vector3.Dot(Vector3.forward, rhs);
						if (((num2 < 0f && inBack) || (num2 >= 0f && inFront)) && (previousSegment.TrackObstacles[i].m_lane == lane || lane == TrackPiece.Lane.Any))
						{
							obstacles.Add(previousSegment.TrackObstacles[i]);
						}
					}
				}
			}
			for (int j = 0; j < currentSegment.TrackObstacles.Count; j++)
			{
				Vector3 rhs = currentSegment.TrackObstacles[j].transform.position - charPosition;
				if (rhs.sqrMagnitude <= num)
				{
					float num3 = Vector3.Dot(Vector3.forward, rhs);
					if (((num3 < 0f && inBack) || (num3 >= 0f && inFront)) && (currentSegment.TrackObstacles[j].m_lane == lane || lane == TrackPiece.Lane.Any))
					{
						obstacles.Add(currentSegment.TrackObstacles[j]);
					}
				}
			}
			if (!nextSegment)
			{
				return;
			}
			for (int k = 0; k < nextSegment.TrackObstacles.Count; k++)
			{
				Vector3 rhs = nextSegment.TrackObstacles[k].transform.position - charPosition;
				if (rhs.sqrMagnitude <= num)
				{
					float num4 = Vector3.Dot(Vector3.forward, rhs);
					if (((num4 < 0f && inBack) || (num4 >= 0f && inFront)) && (nextSegment.TrackObstacles[k].m_lane == lane || lane == TrackPiece.Lane.Any))
					{
						obstacles.Add(nextSegment.TrackObstacles[k]);
					}
				}
			}
		}

		public TrackObstacle GetNearestObstacle(TrackSegment currentSegment, Vector3 charPosition, float distance, TrackPiece.Lane lane, BitFlags32 typeFlags, out float closestDistance)
		{
			float sqrDistance = distance * distance;
			float closestDist = float.MaxValue;
			TrackObstacle closestObstacle = null;
			TrackSegment previousSegment = GetPreviousSegment(currentSegment);
			TrackSegment nextSegment = GetNextSegment(currentSegment);
			if ((bool)previousSegment)
			{
				GetNearestObstacleSegmentHelper(previousSegment, charPosition, Vector3.zero, 0f, sqrDistance, lane, typeFlags, ref closestDist, ref closestObstacle);
			}
			GetNearestObstacleSegmentHelper(currentSegment, charPosition, Vector3.zero, 0f, sqrDistance, lane, typeFlags, ref closestDist, ref closestObstacle);
			if ((bool)nextSegment)
			{
				GetNearestObstacleSegmentHelper(nextSegment, charPosition, Vector3.zero, 0f, sqrDistance, lane, typeFlags, ref closestDist, ref closestObstacle);
			}
			closestDistance = Mathf.Sqrt(closestDist);
			return closestObstacle;
		}

		public TrackObstacle GetNearestObstacleInArc(TrackSegment currentSegment, Vector3 charPosition, Vector3 arcDir, float arcAngle, float distance, TrackPiece.Lane lane, BitFlags32 typeFlags, out float closestDistance)
		{
			float sqrDistance = distance * distance;
			float closestDist = float.MaxValue;
			TrackObstacle closestObstacle = null;
			TrackSegment previousSegment = GetPreviousSegment(currentSegment);
			TrackSegment nextSegment = GetNextSegment(currentSegment);
			if ((bool)previousSegment)
			{
				GetNearestObstacleSegmentHelper(previousSegment, charPosition, arcDir, arcAngle, sqrDistance, lane, typeFlags, ref closestDist, ref closestObstacle);
			}
			GetNearestObstacleSegmentHelper(currentSegment, charPosition, arcDir, arcAngle, sqrDistance, lane, typeFlags, ref closestDist, ref closestObstacle);
			if ((bool)nextSegment)
			{
				GetNearestObstacleSegmentHelper(nextSegment, charPosition, arcDir, arcAngle, sqrDistance, lane, typeFlags, ref closestDist, ref closestObstacle);
			}
			closestDistance = Mathf.Sqrt(closestDist);
			return closestObstacle;
		}

		private void GetNearestObstacleSegmentHelper(TrackSegment segment, Vector3 charPosition, Vector3 arcDir, float arcAngle, float sqrDistance, TrackPiece.Lane lane, BitFlags32 typeFlags, ref float closestDist, ref TrackObstacle closestObstacle)
		{
			if (arcDir != Vector3.zero)
			{
				arcDir.Normalize();
			}
			for (int i = 0; i < segment.TrackObstacles.Count; i++)
			{
				if (!segment.TrackObstacles[i].isActiveAndEnabled || !typeFlags.isIndexSet((int)segment.TrackObstacles[i].m_type))
				{
					continue;
				}
				if (lane != TrackPiece.Lane.Any)
				{
					switch (segment.TrackObstacles[i].m_placement)
					{
					case TrackObstacle.Placement.DoubleLeft:
						if (segment.TrackObstacles[i].m_lane == TrackPiece.Lane.Right)
						{
							continue;
						}
						break;
					case TrackObstacle.Placement.DoubleRight:
						if (segment.TrackObstacles[i].m_lane == TrackPiece.Lane.Left)
						{
							continue;
						}
						break;
					case TrackObstacle.Placement.DoubleSides:
						if (segment.TrackObstacles[i].m_lane == TrackPiece.Lane.Middle)
						{
							continue;
						}
						break;
					case TrackObstacle.Placement.Single:
						if (segment.TrackObstacles[i].m_lane != lane)
						{
							continue;
						}
						break;
					}
				}
				Vector3 vector = segment.TrackObstacles[i].transform.position - charPosition;
				vector.y = 0f;
				float sqrMagnitude = vector.sqrMagnitude;
				if (!(sqrMagnitude <= sqrDistance) || !(sqrMagnitude < closestDist))
				{
					continue;
				}
				if (arcDir != Vector3.zero)
				{
					Vector3 vector2 = segment.TrackObstacles[i].transform.position - charPosition;
					float num = Vector3.Angle(vector2, arcDir);
					if (num > arcAngle)
					{
						continue;
					}
				}
				closestObstacle = segment.TrackObstacles[i];
				closestDist = sqrMagnitude;
			}
		}

		public void HideObjectsWhenDashing(bool revealing)
		{
			for (int i = 0; i < m_segments.Count; i++)
			{
				for (int j = 0; j < m_segments[i].TrackObjects.Count; j++)
				{
					GameObject gameObject = m_segments[i].TrackObjects[j].gameObject;
					Visitable visitable = gameObject.GetComponent(typeof(Visitable)) as Visitable;
					if (visitable != null)
					{
						m_hideVisitor.Revealing = revealing;
						visitable.Accept(m_hideVisitor);
					}
				}
			}
		}

		private void Start()
		{
			LoadDecorators();
			m_hideVisitor = new HideVisitor();
			m_hideVisitor.AddVisitor(typeof(Spring), HideSpring);
			m_hideVisitor.AddVisitor(typeof(Dashpad), HideDashpad);
			m_hideVisitor.AddVisitor(typeof(PowerUp), HidePowerup);
		}

		private void LoadDecorators()
		{
			if (m_startDecorator != null)
			{
				m_startDecorator = Object.Instantiate(m_startDecorator.gameObject);
				m_startDecorator.transform.parent = base.transform;
				m_startDecorator.SetActive(false);
			}
			if (m_endDecorator != null)
			{
				m_endDecorator = Object.Instantiate(m_endDecorator.gameObject);
				m_endDecorator.transform.parent = base.transform;
				m_endDecorator.SetActive(false);
			}
		}

		private void HideSpring(Visitable element, Visitor visitor)
		{
			Spring spring = (Spring)element;
			if (spring.TargetLevel != Type.Main)
			{
				spring.gameObject.SetActive(((HideVisitor)visitor).Revealing);
			}
		}

		private void HideDashpad(Visitable element, Visitor visitor)
		{
			((Dashpad)element).gameObject.SetActive(((HideVisitor)visitor).Revealing);
		}

		private void HidePowerup(Visitable element, Visitor visitor)
		{
			if (((PowerUp)element).PowerUpType == PowerUp.Type.Enerbeam)
			{
				((PowerUp)element).gameObject.SetActive(((HideVisitor)visitor).Revealing);
			}
		}

		private TrackSegment SpawnSegment(TemplateSection section, TemplateSegment template)
		{
			TrackSegment component = TrackResourcesManager.TrackPools.Spawn(TrackResourcesManager.TrackPools.GetPool("PooledSegment")).GetComponent<TrackSegment>();
			Transform transform = component.transform;
			transform.position = Vector3.zero;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.parent = base.transform;
			component.name = string.Format("{0}-{1}-{2}", m_trackLength.ToString(), template.name.Substring(0, template.name.IndexOf('-')), section.name);
			component.SegmentNumber = m_trackLength;
			m_sections[m_sections.Count - 1].Segments.Add(component);
			component.Section = m_sections[m_sections.Count - 1];
			return component;
		}

		private void PlaceSection(Transform section, LightweightTransform endPoint)
		{
			Vector3 location = endPoint.Location;
			location.y = base.transform.position.y;
			Transform transform = section.transform;
			transform.position = location;
			transform.rotation = endPoint.Orientation;
		}

		private void PlaceSegment(Transform segment, LightweightTransform endPoint)
		{
			Vector3 location = endPoint.Location;
			location.y = base.transform.position.y;
			segment.transform.position = location;
			segment.transform.rotation = endPoint.Orientation;
		}

		private IEnumerator AddDecorations(TrackSegment segment, bool blocking)
		{
			TrackSegment previous = GetPreviousSegment(segment);
			for (int i = 0; i < 3; i++)
			{
				int diff = 0;
				if (!(previous != null))
				{
					continue;
				}
				diff = segment.DiffLevelWithPrevious(previous, i);
				if (diff > 0 && !previous.Pieces[i].IsRail)
				{
					previous.AddObstacleByParametersOnRuntime(TrackObstacle.Type.DecorationNormalEndFall, TrackObstacle.Placement.Single, (TrackPiece.Lane)i, previous.EndPoints[i].Location - previous.transform.position, previous.Pieces[i]);
					if (!blocking)
					{
						yield return new WaitForFixedUpdate();
					}
				}
				else if (previous.Pieces[i].IsRail && !segment.Pieces[i].IsRail)
				{
					segment.AddObstacleByParametersOnRuntime(TrackObstacle.Type.DecorationRailToNormal, TrackObstacle.Placement.Single, (TrackPiece.Lane)i, segment.Pieces[i].transform.localPosition, segment.Pieces[i]);
					if (!blocking)
					{
						yield return new WaitForFixedUpdate();
					}
				}
				else if (!previous.Pieces[i].IsRail && segment.Pieces[i].IsRail)
				{
					segment.AddObstacleByParametersOnRuntime(TrackObstacle.Type.DecorationNormalToRail, TrackObstacle.Placement.Single, (TrackPiece.Lane)i, segment.Pieces[i].transform.localPosition, segment.Pieces[i]);
					if (!blocking)
					{
						yield return new WaitForFixedUpdate();
					}
				}
			}
		}

		private bool AreDecorationsNeeded(TrackSegment segment)
		{
			TrackSegment previousSegment = GetPreviousSegment(segment);
			for (int i = 0; i < 3; i++)
			{
				int num = 0;
				if (previousSegment != null)
				{
					num = segment.DiffLevelWithPrevious(previousSegment, i);
					if ((num > 0 && !previousSegment.Pieces[i].IsRail) || (previousSegment.Pieces[i].IsRail && !segment.Pieces[i].IsRail) || (!previousSegment.Pieces[i].IsRail && segment.Pieces[i].IsRail))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
