using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Hardlight.UI
{
	[AddComponentMenu("UI/Effects/ProgressLadderChevronBar", 19)]
	public class ProgressLadderChevronBar : BaseMeshEffect
	{
		public override void ModifyMesh(VertexHelper vh)
		{
			if (IsActive())
			{
				List<UIVertex> list = new List<UIVertex>();
				vh.GetUIVertexStream(list);
				CalculateUVs(list);
				vh.Clear();
				vh.AddUIVertexTriangleStream(list);
			}
		}

		private void CalculateUVs(List<UIVertex> verts)
		{
			if (verts.Count != 0)
			{
				float num = float.MaxValue;
				float num2 = float.MinValue;
				for (int i = 0; i < verts.Count; i++)
				{
					Vector2 vector = new Vector2(verts[i].position.x, verts[i].position.y);
					num = Mathf.Min(num, vector.x);
					num2 = Mathf.Max(num2, vector.x);
				}
				for (int j = 0; j < verts.Count; j++)
				{
					UIVertex value = verts[j];
					value.uv1 = new Vector2((value.position.x - num) / (num2 - num), 0f);
					verts[j] = value;
				}
			}
		}
	}
}
