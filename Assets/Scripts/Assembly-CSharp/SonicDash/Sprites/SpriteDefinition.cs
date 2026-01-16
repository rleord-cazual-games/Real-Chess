using System;
using SonicDash.Constants;

namespace SonicDash.Sprites
{
	[Serializable]
	[PlayerStateStruct]
	public struct SpriteDefinition
	{
		private SpriteDefines.SpriteType m_type;

		private string m_name;

		public SpriteDefines.SpriteType Type
		{
			get
			{
				return m_type;
			}
			private set
			{
				m_type = value;
			}
		}

		public string Name
		{
			get
			{
				return m_name;
			}
			private set
			{
				m_name = value;
			}
		}

		public static SpriteDefinition Create(SpriteDefines.SpriteType type, string name)
		{
			return new SpriteDefinition
			{
				m_type = type,
				m_name = name
			};
		}

		public static SpriteDefinition CreateEmpty()
		{
			SpriteDefinition result = default(SpriteDefinition);
			result.Reset();
			return result;
		}

		public void Reset()
		{
			m_type = SpriteDefines.SpriteType.None;
			m_name = string.Empty;
		}

		public bool IsValid()
		{
			return Type != SpriteDefines.SpriteType.None;
		}

		public override bool Equals(object obj)
		{
			return obj is SpriteDefinition && this == (SpriteDefinition)obj;
		}

		public override int GetHashCode()
		{
			int num = 17;
			num = num * 23 + m_type.GetHashCode();
			return num * 23 + m_name.GetHashCode();
		}

		public static bool operator ==(SpriteDefinition a, SpriteDefinition b)
		{
			return a.m_type == b.m_type && a.m_name == b.m_name;
		}

		public static bool operator !=(SpriteDefinition a, SpriteDefinition b)
		{
			return !(a == b);
		}
	}
}
