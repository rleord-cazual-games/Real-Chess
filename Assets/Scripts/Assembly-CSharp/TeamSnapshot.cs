using CTNetTypes;
using SonicDash;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Player;
using SonicDash.Progress;
using SonicDash.Sprites;
using SonicDash.Vip;
using UnityEngine;

public class TeamSnapshot
{
	private struct BitPack
	{
		public enum Field
		{
			Version = 0,
			VipFlag = 1,
			Flags = 2,
			Level = 3,
			CharacterSlot0 = 4,
			CharacterSlot1 = 5,
			CharacterSlot2 = 6,
			CharacterSlotLevel0 = 7,
			CharacterSlotLevel1 = 8,
			CharacterSlotLevel2 = 9,
			SpriteSlot0 = 10,
			SpriteSlot1 = 11,
			SpriteSlot2 = 12,
			SpriteSlotLevel0 = 13,
			SpriteSlotLevel1 = 14,
			SpriteSlotLevel2 = 15
		}

		public Field field;

		public int bits;
	}

	private class BitPackBuffer
	{
		private int[] bitShift;

		private int[] dataIndex;

		private BitPack[] format;

		private long[] data;

		public long[] Data
		{
			get
			{
				return data;
			}
		}

		public BitPackBuffer(BitPack[] packFormat, long data0 = 0L, long data1 = 0L)
		{
			bitShift = new int[packFormat.Length];
			dataIndex = new int[packFormat.Length];
			data = new long[2];
			format = packFormat;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < packFormat.Length; i++)
			{
				if (num + packFormat[i].bits > 64)
				{
					num2++;
					num = 0;
				}
				bitShift[i] = num;
				dataIndex[i] = num2;
				num += packFormat[i].bits;
			}
			data[0] = data0;
			data[1] = data1;
		}

		public void write(BitPack.Field field, int value)
		{
			long num = value;
			long num2 = (1 << format[(int)field].bits) - 1;
			num &= num2;
			num <<= bitShift[(int)field];
			data[dataIndex[(int)field]] |= num;
		}

		public int read(BitPack.Field field)
		{
			long num = data[dataIndex[(int)field]];
			num >>= bitShift[(int)field];
			long num2 = (1 << format[(int)field].bits) - 1;
			num &= num2;
			return (int)num;
		}
	}

	private const int MAX_SLOTS = 3;

	private CharacterDefines.Type[] m_characterSlot;

	private int[] m_characterSlotLevel;

	private int[] m_spriteSlot;

	private int[] m_spriteSlotLevel;

	private bool m_hasVIP;

	private float m_level;

	private static readonly BitPack[] format1 = new BitPack[16]
	{
		new BitPack
		{
			field = BitPack.Field.Version,
			bits = 3
		},
		new BitPack
		{
			field = BitPack.Field.VipFlag,
			bits = 1
		},
		new BitPack
		{
			field = BitPack.Field.Flags,
			bits = 4
		},
		new BitPack
		{
			field = BitPack.Field.Level,
			bits = 12
		},
		new BitPack
		{
			field = BitPack.Field.CharacterSlot0,
			bits = 6
		},
		new BitPack
		{
			field = BitPack.Field.CharacterSlot1,
			bits = 6
		},
		new BitPack
		{
			field = BitPack.Field.CharacterSlot2,
			bits = 6
		},
		new BitPack
		{
			field = BitPack.Field.CharacterSlotLevel0,
			bits = 6
		},
		new BitPack
		{
			field = BitPack.Field.CharacterSlotLevel1,
			bits = 6
		},
		new BitPack
		{
			field = BitPack.Field.CharacterSlotLevel2,
			bits = 6
		},
		new BitPack
		{
			field = BitPack.Field.SpriteSlot0,
			bits = 8
		},
		new BitPack
		{
			field = BitPack.Field.SpriteSlot1,
			bits = 8
		},
		new BitPack
		{
			field = BitPack.Field.SpriteSlot2,
			bits = 8
		},
		new BitPack
		{
			field = BitPack.Field.SpriteSlotLevel0,
			bits = 5
		},
		new BitPack
		{
			field = BitPack.Field.SpriteSlotLevel1,
			bits = 5
		},
		new BitPack
		{
			field = BitPack.Field.SpriteSlotLevel2,
			bits = 5
		}
	};

	public bool HasVip
	{
		get
		{
			return m_hasVIP;
		}
	}

	public int XP
	{
		get
		{
			int num = Mathf.FloorToInt(m_level);
			float num2 = m_level - (float)num;
			int xpForLevel = MonoSingleton<ProgressLadderManager>.Instance.GetXpForLevel(num);
			int xpForLevel2 = MonoSingleton<ProgressLadderManager>.Instance.GetXpForLevel(num + 1);
			int num3 = Mathf.FloorToInt(num2 * (float)(xpForLevel2 - xpForLevel));
			return xpForLevel + num3;
		}
	}

	public float XPLevelFloat
	{
		get
		{
			return m_level;
		}
	}

	public int XPLevel
	{
		get
		{
			return Mathf.FloorToInt(m_level);
		}
	}

	public float GlobalMultiplier
	{
		get
		{
			return MonoSingleton<ProgressLadderManager>.Instance.GetGlobalMultiplierForLevel(XPLevel);
		}
	}

	public TeamSnapshot()
	{
		m_characterSlot = new CharacterDefines.Type[3];
		m_characterSlotLevel = new int[3];
		m_spriteSlot = new int[3];
		m_spriteSlotLevel = new int[3];
		for (int i = 0; i < 3; i++)
		{
			m_characterSlot[i] = CharacterDefines.Type.None;
			m_characterSlotLevel[i] = 0;
			m_spriteSlot[i] = 0;
			m_spriteSlotLevel[i] = 0;
		}
		m_hasVIP = false;
		m_level = 1f;
	}

	public CharacterDefines.Type CharacterForSlot(int i)
	{
		return m_characterSlot[i];
	}

	public int CharacterLevelForSlot(int i)
	{
		return m_characterSlotLevel[i];
	}

	public int SpriteForSlot(int i)
	{
		return m_spriteSlot[i];
	}

	public int SpriteLevelForSlot(int i)
	{
		return m_spriteSlotLevel[i];
	}

	public void SnapshotCurrentTeam()
	{
		m_hasVIP = MonoSingleton<VipManager>.Instance.IsVip;
		int xP = PlayerState.Instance.XP;
		int getXPLevel = PlayerState.Instance.GetXPLevel;
		int xpForLevel = MonoSingleton<ProgressLadderManager>.Instance.GetXpForLevel(getXPLevel);
		int xpForLevel2 = MonoSingleton<ProgressLadderManager>.Instance.GetXpForLevel(getXPLevel + 1);
		xP = ((xP < xpForLevel2) ? xP : (xpForLevel2 - 1));
		xP = ((xP >= xpForLevel) ? xP : xpForLevel);
		int num = xP - xpForLevel;
		int num2 = xpForLevel2 - xpForLevel;
		if (num2 <= 0)
		{
			num = 0;
			num2 = 1;
		}
		double num3 = (double)num / (double)num2;
		float num4 = (float)Mathf.FloorToInt((float)(num3 * 10.0)) / 10f;
		m_level = (float)getXPLevel + num4;
		if (m_level < 1f)
		{
			m_level = 1f;
		}
		for (int i = 0; i < 3; i++)
		{
			m_characterSlot[i] = MonoSingleton<Team>.Instance.GetCharacterType(i);
			if (m_characterSlot[i] != CharacterDefines.Type.None)
			{
				m_characterSlotLevel[i] = PlayerState.Instance.GetCharacterState(m_characterSlot[i]).UpgradableLevel;
			}
		}
		for (int j = 0; j < 3; j++)
		{
			SpriteInstance spriteInstance = MonoSingleton<SpriteInventory>.Instance.GetSpriteInSlot(j);
			if (spriteInstance == null)
			{
				spriteInstance = MonoSingleton<SpriteInventory>.Instance.GetRunningSpriteInSlot(j);
			}
			if (spriteInstance != null)
			{
				m_spriteSlot[j] = spriteInstance.Parent.UniqueId;
				m_spriteSlotLevel[j] = spriteInstance.GetAbstractLevel();
			}
		}
	}

	public PlayerSnapshot toServerSnapshot()
	{
		BitPackBuffer bitPackBuffer = new BitPackBuffer(format1, 0L, 0L);
		bitPackBuffer.write(BitPack.Field.Version, 1);
		bitPackBuffer.write(BitPack.Field.VipFlag, m_hasVIP ? 1 : 0);
		bitPackBuffer.write(BitPack.Field.Flags, 0);
		int value = Mathf.RoundToInt((m_level - 1f) * 10f);
		bitPackBuffer.write(BitPack.Field.Level, value);
		for (int i = 0; i < 3; i++)
		{
			bitPackBuffer.write((BitPack.Field)(4 + i), (int)m_characterSlot[i]);
			bitPackBuffer.write((BitPack.Field)(7 + i), m_characterSlotLevel[i]);
			bitPackBuffer.write((BitPack.Field)(10 + i), m_spriteSlot[i]);
			bitPackBuffer.write((BitPack.Field)(13 + i), m_spriteSlotLevel[i]);
		}
		PlayerSnapshot playerSnapshot = new PlayerSnapshot();
		playerSnapshot.PlayerData1 = bitPackBuffer.Data[0];
		playerSnapshot.PlayerData2 = bitPackBuffer.Data[1];
		return playerSnapshot;
	}

	private void fromPackedBuffer(int version, BitPackBuffer buffer)
	{
		m_hasVIP = buffer.read(BitPack.Field.VipFlag) == 1;
		int num = buffer.read(BitPack.Field.Level);
		m_level = 1f + (float)num / 10f;
		for (int i = 0; i < 3; i++)
		{
			m_characterSlot[i] = (CharacterDefines.Type)buffer.read((BitPack.Field)(4 + i));
			m_characterSlotLevel[i] = buffer.read((BitPack.Field)(7 + i));
			m_spriteSlot[i] = buffer.read((BitPack.Field)(10 + i));
			m_spriteSlotLevel[i] = buffer.read((BitPack.Field)(13 + i));
		}
	}

	public static TeamSnapshot fromServerSnapshot(PlayerSnapshot snapshot)
	{
		long playerData = snapshot.PlayerData1;
		int num = (int)(playerData & 7);
		TeamSnapshot teamSnapshot = new TeamSnapshot();
		BitPackBuffer bitPackBuffer = null;
		if (num != 0 && num == 1)
		{
			bitPackBuffer = new BitPackBuffer(format1, snapshot.PlayerData1, snapshot.PlayerData2);
		}
		if (bitPackBuffer != null)
		{
			teamSnapshot.fromPackedBuffer(num, bitPackBuffer);
		}
		return teamSnapshot;
	}
}
