using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Hardlight.UI
{
	[AddComponentMenu("UI/Effects/Better Outline", 16)]
	public class BetterOutline : Shadow
	{
		[Tooltip("Higher values incur a performance hit, use sparingly")]
		[SerializeField]
		private int m_vertexMultiplier = 4;

		public Color betterEffectColor
		{
			get
			{
				return base.effectColor;
			}
			set
			{
				if (!(base.effectColor == value))
				{
					base.effectColor = value;
				}
			}
		}

		protected BetterOutline()
		{
		}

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
			int num = 0;
			int num2 = 0;
			float num3 = (float)Math.PI * 2f / (float)m_vertexMultiplier;
			float num4 = (float)Math.PI / (float)m_vertexMultiplier;
			for (int i = 0; i < m_vertexMultiplier; i++)
			{
				float f = (float)i * num3 + num4;
				float x = Mathf.Sin(f) * base.effectDistance.x;
				float y = Mathf.Cos(f) * base.effectDistance.y;
				num = num2;
				num2 = verts.Count;
				ApplyShadow(verts, base.effectColor, num, num2, x, y);
			}
		}
	}
}
