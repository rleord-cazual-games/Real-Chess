using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class Splitter : MonoBehaviour, Visitable
	{
		private static nwPrefabPool.PoolIdentifier s_splitterPool;

		public TrackPiece.Lane LaneToGo { get; private set; }

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public static Splitter Spawn(Splitter source, nwPrefabPool prefabPool, Transform parent)
		{
			if (s_splitterPool == null)
			{
				s_splitterPool = prefabPool.GetPool("Splitter");
			}
			Splitter component = prefabPool.Spawn(s_splitterPool).GetComponent<Splitter>();
			component.transform.parent = parent.transform;
			component.transform.localPosition = Vector3.zero;
			component.transform.localRotation = Quaternion.identity;
			component.LaneToGo = ((Random.Range(0, 2) != 0) ? TrackPiece.Lane.Right : TrackPiece.Lane.Left);
			return component;
		}
	}
}
