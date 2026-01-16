using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Hardlight.UI
{
	[AddComponentMenu("UI/Effects/Arc", 19)]
	public class Arc : BaseMeshEffect
	{
		public enum Mode
		{
			ForceAngle = 0,
			ForceRadius = 1,
			ForceBoth = 2
		}

		[SerializeField]
		private Mode m_mode;

		[SerializeField]
		private float m_angle;

		[SerializeField]
		private float m_radius = 10f;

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
			if (!(base.graphic == null) && !(Mathf.Abs(m_angle) < 1f))
			{
				float num = float.MaxValue;
				float num2 = float.MinValue;
				for (int i = 0; i < verts.Count; i++)
				{
					float x = verts[i].position.x;
					num = ((!(x < num)) ? num : x);
					num2 = ((!(x > num2)) ? num2 : x);
				}
				float num3 = num2 - num;
				Vector2 pivot = base.graphic.rectTransform.pivot;
				float num4;
				float num5;
				if (m_mode == Mode.ForceAngle)
				{
					num4 = m_angle * ((float)Math.PI / 180f);
					num5 = num3 / num4;
				}
				else if (m_mode == Mode.ForceRadius)
				{
					num5 = m_radius;
					num4 = num3 / num5;
				}
				else
				{
					num4 = m_angle * ((float)Math.PI / 180f);
					num5 = m_radius;
				}
				for (int j = 0; j < verts.Count; j++)
				{
					UIVertex value = verts[j];
					float num6 = value.position.x - pivot.x;
					float f = num4 * (num6 / num3);
					float num7 = num5 + value.position.y;
					value.position.x = num7 * Mathf.Sin(f);
					value.position.y = num7 * Mathf.Cos(f) - num5;
					verts[j] = value;
				}
			}
		}
	}
}
