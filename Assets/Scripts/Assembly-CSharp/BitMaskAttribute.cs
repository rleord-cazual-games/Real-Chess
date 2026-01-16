using System;
using UnityEngine;

public class BitMaskAttribute : PropertyAttribute
{
	public Type m_propType;

	public BitMaskAttribute(Type aType)
	{
		m_propType = aType;
	}
}
