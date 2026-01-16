using System;
using UnityEngine;

namespace SonicDash.Utils
{
	[Serializable]
	public struct BitFlags32
	{
		[SerializeField]
		private int m_flags;

		public static int AllSelectedNonFlags<T>()
		{
			if (!typeof(T).IsEnum)
			{
				throw new ArgumentException("T must be an enumerated type");
			}
			int num = 0;
			foreach (T value2 in Enum.GetValues(typeof(T)))
			{
				Enum value = Enum.Parse(typeof(T), value2.ToString()) as Enum;
				num |= 1 << Convert.ToInt32(value);
			}
			return num;
		}

		public static int AllSelected<T>()
		{
			if (!typeof(T).IsEnum)
			{
				throw new ArgumentException("T must be an enumerated type");
			}
			int num = 0;
			foreach (T value2 in Enum.GetValues(typeof(T)))
			{
				Enum value = Enum.Parse(typeof(T), value2.ToString()) as Enum;
				num |= Convert.ToInt32(value);
			}
			return num;
		}

		public static implicit operator BitFlags32(int val)
		{
			BitFlags32 result = default(BitFlags32);
			result.m_flags = val;
			return result;
		}

		public int numberOfSetBits()
		{
			int flags = m_flags;
			flags -= (flags >> 1) & 0x55555555;
			flags = (flags & 0x33333333) + ((flags >> 2) & 0x33333333);
			return ((flags + (flags >> 4)) & 0xF0F0F0F) * 16843009 >> 24;
		}

		public int getMaskFromNthSetBit(int nthSetBit)
		{
			if (nthSetBit > 0)
			{
				for (int i = 0; i < 32; i++)
				{
					if (isIndexSet(i))
					{
						nthSetBit--;
					}
					if (nthSetBit == 0)
					{
						return 1 << i;
					}
				}
			}
			return 0;
		}

		public bool isSet(int mask)
		{
			return (m_flags & mask) == mask;
		}

		public bool isAnySet(int mask)
		{
			return (m_flags & mask) != 0;
		}

		public void set(int mask, bool val)
		{
			if (val)
			{
				m_flags |= mask;
			}
			else
			{
				m_flags &= ~mask;
			}
		}

		public bool isIndexSet(int index)
		{
			return isSet(1 << index);
		}

		public void setIndex(int index, bool val)
		{
			set(1 << index, val);
		}

		public void clear()
		{
			m_flags = 0;
		}

		public int ToInt()
		{
			return m_flags;
		}
	}
}
