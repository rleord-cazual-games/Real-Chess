using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Hardlight.UI
{
	[AddComponentMenu("UI/Effects/Gradient", 17)]
	public class Gradient : BaseMeshEffect
	{
		[SerializeField]
		private Color m_start = Color.white;

		[SerializeField]
		private Color m_end = Color.white;

		[SerializeField]
		private Vector2 m_direction = Vector2.up;

		[SerializeField]
		private float m_offset;

		[SerializeField]
		private float m_scale = 1f;

		public Color StartColour
		{
			get
			{
				return m_start;
			}
			set
			{
				if (!(m_start == value))
				{
					m_start = value;
					if (base.graphic != null)
					{
						base.graphic.SetVerticesDirty();
					}
				}
			}
		}

		public Color EndColour
		{
			get
			{
				return m_end;
			}
			set
			{
				if (!(m_end == value))
				{
					m_end = value;
					if (base.graphic != null)
					{
						base.graphic.SetVerticesDirty();
					}
				}
			}
		}

		public float Offset
		{
			get
			{
				return m_offset;
			}
			set
			{
				m_offset = value;
				if (base.graphic != null)
				{
					base.graphic.SetVerticesDirty();
				}
			}
		}

		public float Scale
		{
			get
			{
				return m_scale;
			}
			set
			{
				m_scale = value;
				if (base.graphic != null)
				{
					base.graphic.SetVerticesDirty();
				}
			}
		}

		public Vector2 Direction
		{
			get
			{
				return m_direction;
			}
			set
			{
				m_direction = value;
				if (base.graphic != null)
				{
					base.graphic.SetVerticesDirty();
				}
			}
		}

		public override void ModifyMesh(VertexHelper vh)
		{
			if (IsActive())
			{
				List<UIVertex> list = new List<UIVertex>();
				vh.GetUIVertexStream(list);
				ApplyGradient(list);
				vh.Clear();
				vh.AddUIVertexTriangleStream(list);
			}
		}

		protected new void Awake()
		{
			base.Awake();
			if (m_direction == Vector2.zero)
			{
				m_direction = Vector2.up;
			}
			else
			{
				m_direction.Normalize();
			}
			m_scale = Mathf.Max(m_scale, 0f);
		}

		private void ApplyGradient(List<UIVertex> verts)
		{
			if (verts.Count != 0)
			{
				float num = float.MaxValue;
				float num2 = float.MinValue;
				float[] array = new float[verts.Count];
				for (int i = 0; i < verts.Count; i++)
				{
					Vector2 lhs = new Vector2(verts[i].position.x, verts[i].position.y);
					array[i] = Vector2.Dot(lhs, m_direction);
					num = ((!(array[i] < num)) ? num : array[i]);
					num2 = ((!(array[i] > num2)) ? num2 : array[i]);
				}
				for (int j = 0; j < verts.Count; j++)
				{
					float num3 = (array[j] - num) / (num2 - num);
					num3 += m_offset;
					num3 -= 0.5f;
					num3 /= m_scale;
					num3 += 0.5f;
					UIVertex value = verts[j];
					value.color = Color32.Lerp(m_start, m_end, num3);
					verts[j] = value;
				}
			}
		}
	}
}
