using System;
using UnityEngine;

public class BitMaskNonFlagsAttribute : PropertyAttribute
{
	public Type m_propType;

	public BitMaskNonFlagsAttribute(Type aType)
	{
		m_propType = aType;
	}
}
