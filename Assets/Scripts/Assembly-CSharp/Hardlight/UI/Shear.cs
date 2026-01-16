using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Hardlight.UI
{
	[AddComponentMenu("UI/Effects/Shear", 18)]
	public class Shear : BaseMeshEffect
	{
		[SerializeField]
		private float m_vertical;

		[SerializeField]
		private float m_horizontal;

		public override void ModifyMesh(VertexHelper vh)
		{
			if (IsActive())
			{
				List<UIVertex> list = new List<UIVertex>();
				vh.GetUIVertexStream(list);
				ModifyVertices(list);
				vh.Clear();
				vh.AddUIVertexTriangleStream(list);
			}
		}

		public void ModifyVertices(List<UIVertex> verts)
		{
			Vector3 vector = Vector2.zero;
			for (int i = 0; i < verts.Count; i++)
			{
				vector += verts[i].position / verts.Count;
			}
			for (int j = 0; j < verts.Count; j++)
			{
				UIVertex value = verts[j];
				float num = value.position.x - vector.x;
				float num2 = value.position.y - vector.y;
				value.position.x += num2 * m_horizontal;
				value.position.y += num * m_vertical;
				verts[j] = value;
			}
		}
	}
}
