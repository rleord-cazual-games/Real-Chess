using System;
using System.Collections;

public class HLNetObjectMap : Hashtable, HLNetObjectMapInterface
{
	internal static bool isNumeric(object value)
	{
		return value is int || value is long || value is float || value is double;
	}

	public bool serialize(string name, int value, bool optional)
	{
		this[name] = value;
		return true;
	}

	public bool serialize(string name, long value, bool optional)
	{
		this[name] = value;
		return true;
	}

	public bool serialize(string name, float value, bool optional)
	{
		this[name] = value;
		return true;
	}

	public bool serialize(string name, double value, bool optional)
	{
		this[name] = value;
		return true;
	}

	public bool serialize(string name, string value, bool optional)
	{
		if (value == null)
		{
			return optional;
		}
		this[name] = value;
		return true;
	}

	public bool serialize(string name, bool value, bool optional)
	{
		this[name] = value;
		return true;
	}

	public bool serialize<T>(string name, T value, bool optional) where T : HLNetSerializableObject
	{
		if (value == null)
		{
			return optional;
		}
		HLNetObjectMap hLNetObjectMap = new HLNetObjectMap();
		if (!value.serialize(hLNetObjectMap))
		{
			return false;
		}
		this[name] = hLNetObjectMap;
		return true;
	}

	public bool serialize(string name, int[] value, bool optional)
	{
		if (value == null)
		{
			return optional;
		}
		ArrayList arrayList = new ArrayList();
		arrayList.AddRange(value);
		this[name] = arrayList;
		return true;
	}

	public bool serialize(string name, long[] value, bool optional)
	{
		if (value == null)
		{
			return optional;
		}
		ArrayList arrayList = new ArrayList();
		arrayList.AddRange(value);
		this[name] = arrayList;
		return true;
	}

	public bool serialize(string name, float[] value, bool optional)
	{
		if (value == null)
		{
			return optional;
		}
		ArrayList arrayList = new ArrayList();
		arrayList.AddRange(value);
		this[name] = arrayList;
		return true;
	}

	public bool serialize(string name, double[] value, bool optional)
	{
		if (value == null)
		{
			return optional;
		}
		ArrayList arrayList = new ArrayList();
		arrayList.AddRange(value);
		this[name] = arrayList;
		return true;
	}

	public bool serialize(string name, string[] value, bool optional)
	{
		if (value == null)
		{
			return optional;
		}
		ArrayList arrayList = new ArrayList();
		arrayList.AddRange(value);
		this[name] = arrayList;
		return true;
	}

	public bool serialize(string name, bool[] value, bool optional)
	{
		if (value == null)
		{
			return optional;
		}
		ArrayList arrayList = new ArrayList();
		arrayList.AddRange(value);
		this[name] = arrayList;
		return true;
	}

	public bool serialize<T>(string name, T[] value, bool optional) where T : HLNetSerializableObject
	{
		if (value == null)
		{
			return optional;
		}
		ArrayList arrayList = new ArrayList(value.Length);
		for (int i = 0; i < value.Length; i++)
		{
			HLNetObjectMap hLNetObjectMap = new HLNetObjectMap();
			if (value[i] == null || !value[i].serialize(hLNetObjectMap))
			{
				return false;
			}
			arrayList.Add(hLNetObjectMap);
		}
		this[name] = arrayList;
		return true;
	}

	public bool deserialize(string name, out int value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = 0;
			return optional;
		}
		object value2 = this[name];
		if (isNumeric(value2))
		{
			value = Convert.ToInt32(value2);
			return true;
		}
		value = 0;
		return false;
	}

	public bool deserialize(string name, out long value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = 0L;
			return optional;
		}
		object value2 = this[name];
		if (isNumeric(value2))
		{
			value = Convert.ToInt64(value2);
			return true;
		}
		value = 0L;
		return false;
	}

	public bool deserialize(string name, out float value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = 0f;
			return optional;
		}
		object value2 = this[name];
		if (isNumeric(value2))
		{
			value = Convert.ToSingle(value2);
			return true;
		}
		value = 0f;
		return false;
	}

	public bool deserialize(string name, out double value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = 0.0;
			return optional;
		}
		object value2 = this[name];
		if (isNumeric(value2))
		{
			value = Convert.ToDouble(value2);
			return true;
		}
		value = 0.0;
		return false;
	}

	public bool deserialize(string name, out string value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = null;
			return optional;
		}
		object obj = this[name];
		if (obj == null)
		{
			value = null;
			return optional;
		}
		if (obj is string)
		{
			value = obj as string;
			return true;
		}
		value = null;
		return false;
	}

	public bool deserialize(string name, out bool value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = false;
			return optional;
		}
		object obj = this[name];
		if (obj is bool)
		{
			value = (bool)obj;
			return true;
		}
		value = false;
		return false;
	}

	public bool deserialize<T>(string name, out T value, bool optional) where T : HLNetSerializableObject, new()
	{
		if (!ContainsKey(name))
		{
			value = default(T);
			return optional;
		}
		HLNetObjectMap hLNetObjectMap = this[name] as HLNetObjectMap;
		if (hLNetObjectMap != null)
		{
			value = new T();
			return value.deserialize(hLNetObjectMap);
		}
		value = default(T);
		return optional;
	}

	public bool deserialize(string name, out int[] value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = null;
			return optional;
		}
		object obj = this[name];
		if (obj == null)
		{
			value = null;
			return optional;
		}
		if (obj is ArrayList)
		{
			ArrayList arrayList = obj as ArrayList;
			value = new int[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				object value2 = arrayList[i];
				if (!isNumeric(value2))
				{
					value = null;
					return false;
				}
				value[i] = Convert.ToInt32(value2);
			}
			return true;
		}
		value = null;
		return false;
	}

	public bool deserialize(string name, out long[] value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = null;
			return optional;
		}
		object obj = this[name];
		if (obj == null)
		{
			value = null;
			return optional;
		}
		if (obj is ArrayList)
		{
			ArrayList arrayList = obj as ArrayList;
			value = new long[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				object value2 = arrayList[i];
				if (!isNumeric(value2))
				{
					value = null;
					return false;
				}
				value[i] = Convert.ToInt64(value2);
			}
			return true;
		}
		value = null;
		return false;
	}

	public bool deserialize(string name, out float[] value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = null;
			return optional;
		}
		object obj = this[name];
		if (obj == null)
		{
			value = null;
			return optional;
		}
		if (obj is ArrayList)
		{
			ArrayList arrayList = obj as ArrayList;
			value = new float[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				object value2 = arrayList[i];
				if (!isNumeric(value2))
				{
					value = null;
					return false;
				}
				value[i] = Convert.ToSingle(value2);
			}
			return true;
		}
		value = null;
		return false;
	}

	public bool deserialize(string name, out double[] value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = null;
			return optional;
		}
		object obj = this[name];
		if (obj == null)
		{
			value = null;
			return optional;
		}
		if (obj is ArrayList)
		{
			ArrayList arrayList = obj as ArrayList;
			value = new double[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				object value2 = arrayList[i];
				if (!isNumeric(value2))
				{
					value = null;
					return false;
				}
				value[i] = Convert.ToDouble(value2);
			}
			return true;
		}
		value = null;
		return false;
	}

	public bool deserialize(string name, out string[] value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = null;
			return optional;
		}
		object obj = this[name];
		if (obj == null)
		{
			value = null;
			return optional;
		}
		if (obj is ArrayList)
		{
			ArrayList arrayList = obj as ArrayList;
			value = new string[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				object obj2 = arrayList[i];
				if (!(obj2 is string))
				{
					value = null;
					return false;
				}
				value[i] = obj2 as string;
			}
			return true;
		}
		value = null;
		return false;
	}

	public bool deserialize(string name, out bool[] value, bool optional)
	{
		if (!ContainsKey(name))
		{
			value = null;
			return optional;
		}
		object obj = this[name];
		if (obj == null)
		{
			value = null;
			return optional;
		}
		if (obj is ArrayList)
		{
			ArrayList arrayList = obj as ArrayList;
			value = new bool[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				object obj2 = arrayList[i];
				if (!(obj2 is bool))
				{
					value = null;
					return false;
				}
				value[i] = (bool)obj2;
			}
			return true;
		}
		value = null;
		return false;
	}

	public bool deserialize<T>(string name, out T[] value, bool optional) where T : HLNetSerializableObject, new()
	{
		if (!ContainsKey(name))
		{
			value = null;
			return optional;
		}
		object obj = this[name];
		if (obj == null)
		{
			value = null;
			return optional;
		}
		if (obj is ArrayList)
		{
			ArrayList arrayList = obj as ArrayList;
			value = new T[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				object obj2 = arrayList[i];
				if (!(obj2 is HLNetObjectMap))
				{
					value = null;
					return false;
				}
				value[i] = new T();
				if (!value[i].deserialize(obj2 as HLNetObjectMap))
				{
					value = null;
					return false;
				}
			}
			return true;
		}
		value = null;
		return false;
	}
}
