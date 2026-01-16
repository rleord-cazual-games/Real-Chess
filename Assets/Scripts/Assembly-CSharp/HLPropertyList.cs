using System;
using System.Collections.Generic;

public class HLPropertyList
{
	public class Property
	{
		public string m_value;

		public uint m_nameCRC;

		public string m_name;

		public Property(string name, uint nameCRC, string val)
		{
			m_value = val;
			m_nameCRC = nameCRC;
			m_name = name;
		}
	}

	public List<Property> Properties { get; private set; }

	public HLPropertyList()
	{
		Properties = new List<Property>();
	}

	public string AsString(string propertyName)
	{
		Property property = GetProperty(propertyName);
		if (property == null)
		{
			return null;
		}
		return property.m_value;
	}

	public int AsInt(string propertyName)
	{
		Property property = GetProperty(propertyName);
		if (property == null)
		{
			return 0;
		}
		return Convert.ToInt32(property.m_value);
	}

	public float AsFloat(string propertyName)
	{
		Property property = GetProperty(propertyName);
		if (property == null)
		{
			return 0f;
		}
		return Convert.ToSingle(property.m_value);
	}

	public double AsDouble(string propertyName)
	{
		Property property = GetProperty(propertyName);
		if (property == null)
		{
			return 0.0;
		}
		return Convert.ToDouble(property.m_value);
	}

	public long AsLong(string propertyName)
	{
		Property property = GetProperty(propertyName);
		if (property == null)
		{
			return 0L;
		}
		return Convert.ToInt64(property.m_value);
	}

	public ulong AsULong(string propertyName)
	{
		Property property = GetProperty(propertyName);
		if (property == null)
		{
			return 0uL;
		}
		return Convert.ToUInt64(property.m_value);
	}

	public bool AsBool(string propertyName)
	{
		Property property = GetProperty(propertyName);
		if (property == null)
		{
			return false;
		}
		return Convert.ToBoolean(property.m_value);
	}

	public bool PropertyValid(string propertyName)
	{
		Property property = GetProperty(propertyName);
		if (property == null)
		{
			return false;
		}
		return true;
	}

	public void AddProperty<T>(string propertyName, T property)
	{
		if (propertyName != null)
		{
			uint propertyNameCRC = HLCRC32.Generate(propertyName, HLCRC32.Case.Lower);
			AddProperty(propertyName, propertyNameCRC, property);
		}
	}

	public void AddProperty<T>(string propertyName, uint propertyNameCRC, T property)
	{
		if (propertyNameCRC == 0 || property == null)
		{
			return;
		}
		string text = property.ToString();
		Property property2 = GetProperty(propertyNameCRC);
		if (property2 == null)
		{
			Properties.Add(new Property(propertyName, propertyNameCRC, text));
			return;
		}
		if (property2.m_name == null)
		{
			property2.m_name = propertyName;
		}
		property2.m_value = text;
	}

	public Property GetProperty(string propertyName)
	{
		if (propertyName == null)
		{
			return null;
		}
		uint propertyNameCRC = HLCRC32.Generate(propertyName, HLCRC32.Case.Lower);
		return GetProperty(propertyNameCRC);
	}

	public Property GetProperty(uint propertyNameCRC)
	{
		if (propertyNameCRC == 0)
		{
			return null;
		}
		if (Properties == null)
		{
			return null;
		}
		if (Properties.Count == 0)
		{
			return null;
		}
		foreach (Property property in Properties)
		{
			if (property.m_nameCRC == propertyNameCRC)
			{
				return property;
			}
		}
		return null;
	}
}
