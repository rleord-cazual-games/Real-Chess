using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class ABTesting : MonoBehaviour
{
	public class PropertyOverride
	{
		public string m_property;

		public string m_value;

		public DateTime? m_endTime;

		public string m_expiredValue;

		public PropertyOverride(string property, string propertyValue, DateTime? endTime, string expiredValue)
		{
			m_property = property;
			m_value = propertyValue;
			m_endTime = endTime;
			m_expiredValue = expiredValue;
		}
	}

	public class ABComponent
	{
		public string m_componentType;

		public int m_componentIndex;

		public List<PropertyOverride> m_properties = new List<PropertyOverride>();

		public ABComponent()
		{
		}

		public ABComponent(string componentId, int componentIndex)
		{
			m_componentType = componentId;
			m_componentIndex = componentIndex;
		}

		public PropertyOverride FindProperty(string propertyName)
		{
			for (int i = 0; i < m_properties.Count; i++)
			{
				if (m_properties[i].m_property == propertyName)
				{
					return m_properties[i];
				}
			}
			return null;
		}
	}

	public class ABObject
	{
		public string m_objectIdentifier;

		public List<ABComponent> m_components = new List<ABComponent>();

		public ABObject(string objectId)
		{
			m_objectIdentifier = objectId;
		}

		public ABComponent FindComponent(string typeName, int index)
		{
			for (int i = 0; i < m_components.Count; i++)
			{
				if (m_components[i].m_componentType == typeName && m_components[i].m_componentIndex == index)
				{
					return m_components[i];
				}
			}
			return null;
		}
	}

	public static Action OnOverridesApplied;

	private static List<ABTesting> s_objects = new List<ABTesting>();

	private static ABObject[] s_overrides = null;

	[SerializeField]
	private string[] m_propertiesToExpose = new string[0];

	[SerializeField]
	private string m_objectIdentifier;

	private MonoBehaviour[] m_cachedComponents;

	public string ObjectIdentifier
	{
		get
		{
			return m_objectIdentifier;
		}
		set
		{
			m_objectIdentifier = value;
		}
	}

	public string[] ExposedProperties
	{
		get
		{
			return m_propertiesToExpose;
		}
	}

	public string[] PropertiesToExpose
	{
		get
		{
			return m_propertiesToExpose;
		}
	}

	public static DateTime? ApplyAllOverrides()
	{
		if (s_objects != null && s_overrides != null)
		{
			foreach (ABTesting s_object in s_objects)
			{
				ABObject aBObject = FindObjectOverrides(s_object.ObjectIdentifier);
				if (aBObject != null)
				{
					s_object.ApplyOverrides(aBObject);
				}
			}
		}
		if (OnOverridesApplied != null)
		{
			OnOverridesApplied();
		}
		return GetSoonestExpiryTime();
	}

	public static DateTime? SetOverrides(ABObject[] overrides)
	{
		s_overrides = overrides;
		if (s_overrides == null)
		{
			return null;
		}
		return ApplyAllOverrides();
	}

	public void RegisterObject()
	{
		ValidateIdentifier();
		m_cachedComponents = base.transform.GetComponents<MonoBehaviour>();
		if (s_overrides != null)
		{
			ABObject aBObject = FindObjectOverrides(ObjectIdentifier);
			if (aBObject != null)
			{
				ApplyOverrides(aBObject);
			}
		}
		s_objects.Add(this);
	}

	public static void RegisterABTests<T>(T[] components) where T : MonoBehaviour
	{
		for (int i = 0; i < components.Length; i++)
		{
			ABTesting component = components[i].GetComponent<ABTesting>();
			if (component != null)
			{
				component.RegisterObject();
			}
		}
	}

	private static DateTime? GetSoonestExpiryTime()
	{
		DateTime? result = null;
		ABObject[] array = s_overrides;
		foreach (ABObject aBObject in array)
		{
			foreach (ABComponent component in aBObject.m_components)
			{
				foreach (PropertyOverride property in component.m_properties)
				{
					DateTime? endTime = property.m_endTime;
					if (!endTime.HasValue)
					{
						continue;
					}
					if (HLTime.IsTrustedTime)
					{
						DateTime? endTime2 = property.m_endTime;
						TimeSpan timeSpan = endTime2.Value - HLTime.GetCurrentTime().CurrentTime;
						if (result.HasValue)
						{
							TimeSpan timeSpan2 = result.Value - HLTime.GetCurrentTime().CurrentTime;
							if (timeSpan.TotalSeconds > 0.0 && timeSpan.TotalSeconds < timeSpan2.TotalSeconds)
							{
								result = property.m_endTime;
							}
						}
						else if (timeSpan.TotalSeconds > 0.0)
						{
							result = property.m_endTime;
						}
					}
					else
					{
						result = null;
					}
				}
			}
		}
		return result;
	}

	private void ValidateIdentifier()
	{
		if (string.IsNullOrEmpty(m_objectIdentifier))
		{
			m_objectIdentifier = Utilities.GetGameObjectPath(base.gameObject, "_");
		}
	}

	private void Awake()
	{
		if (m_propertiesToExpose == null)
		{
			m_propertiesToExpose = new string[0];
		}
		RegisterObject();
	}

	private void OnDestroy()
	{
		s_objects.Remove(this);
	}

	private int GetComponentIndex(MonoBehaviour component, MonoBehaviour[] components)
	{
		int num = 0;
		foreach (MonoBehaviour monoBehaviour in components)
		{
			if (monoBehaviour == component)
			{
				return num;
			}
			if (monoBehaviour.GetType() == component.GetType())
			{
				num++;
			}
		}
		return num;
	}

	public ABObject SnapshotAllFields()
	{
		ValidateIdentifier();
		ABObject aBObject = new ABObject(m_objectIdentifier);
		MonoBehaviour[] components = GetComponents<MonoBehaviour>();
		MonoBehaviour[] array = components;
		foreach (MonoBehaviour monoBehaviour in array)
		{
			if (!(monoBehaviour == this))
			{
				ABComponent aBComponent = new ABComponent(monoBehaviour.GetType().Name, GetComponentIndex(monoBehaviour, components));
				SnapshotAllFieldsForObject(monoBehaviour, aBComponent.m_properties, string.Empty);
				aBObject.m_components.Add(aBComponent);
			}
		}
		return aBObject;
	}

	public static bool IsValidObject(Type typeToCheck)
	{
		return typeToCheck.BaseType == typeof(object) && typeToCheck != typeof(string);
	}

	public static bool TypeIsValid(Type typeToCheck)
	{
		return typeToCheck == typeof(string[]) || typeToCheck == typeof(string) || typeToCheck == typeof(int[]) || typeToCheck == typeof(int) || typeToCheck == typeof(float[]) || typeToCheck == typeof(float) || typeToCheck == typeof(bool[]) || typeToCheck == typeof(bool) || typeToCheck.BaseType == typeof(Enum) || typeToCheck.BaseType == typeof(Array) || typeToCheck.BaseType == typeof(object[]) || typeToCheck.BaseType == typeof(object);
	}

	private static void SnapshotArray<T>(string scopedArrayName, T[] arrayValues, List<PropertyOverride> validFields)
	{
		if (arrayValues != null)
		{
			for (int i = 0; i < arrayValues.Length; i++)
			{
				validFields.Add(new PropertyOverride(string.Format("{0}[{1}]", scopedArrayName, i), arrayValues[i].ToString(), null, arrayValues[i].ToString()));
			}
		}
	}

	private static void SnapshotObjectArray(string scopedArrayName, Array array, List<PropertyOverride> validFields)
	{
		if (array == null)
		{
			return;
		}
		object[] array2 = array as object[];
		if (array2 != null)
		{
			for (int i = 0; i < array2.Length; i++)
			{
				SnapshotAllFieldsForObject(array2[i], validFields, string.Format("{0}[{1}].", scopedArrayName, i));
			}
			return;
		}
		for (int j = 0; j < array.Length; j++)
		{
			object value = array.GetValue(j);
			if (value != null && TypeIsValid(value.GetType()))
			{
				string text = ((value.GetType().BaseType != typeof(Enum)) ? value.ToString() : ((int)value/*cast due to .constrained prefix*/).ToString());
				validFields.Add(new PropertyOverride(string.Format("{0}[{1}]", scopedArrayName, j), text, null, text));
			}
		}
	}

	private static void SnapshotAllFieldsForObject(object obj, List<PropertyOverride> validFields, string scope)
	{
		if (obj == null)
		{
			Debug.LogWarning("NULL at " + scope);
			return;
		}
		FieldInfo[] fields = obj.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!TypeIsValid(fieldInfo.FieldType))
			{
				continue;
			}
			if (fieldInfo.FieldType.IsArray)
			{
				if (fieldInfo.FieldType == typeof(string[]))
				{
					SnapshotArray(scope + fieldInfo.Name, fieldInfo.GetValue(obj) as string[], validFields);
				}
				else if (fieldInfo.FieldType == typeof(float[]))
				{
					SnapshotArray(scope + fieldInfo.Name, fieldInfo.GetValue(obj) as float[], validFields);
				}
				else if (fieldInfo.FieldType == typeof(int[]))
				{
					SnapshotArray(scope + fieldInfo.Name, fieldInfo.GetValue(obj) as int[], validFields);
				}
				else if (fieldInfo.FieldType == typeof(bool[]))
				{
					SnapshotArray(scope + fieldInfo.Name, fieldInfo.GetValue(obj) as bool[], validFields);
				}
				else if (fieldInfo.FieldType.BaseType == typeof(Array))
				{
					SnapshotObjectArray(scope + fieldInfo.Name, fieldInfo.GetValue(obj) as Array, validFields);
				}
			}
			else if (IsValidObject(fieldInfo.FieldType))
			{
				SnapshotAllFieldsForObject(fieldInfo.GetValue(obj), validFields, scope + fieldInfo.Name + ".");
			}
			else if (obj == null)
			{
				Debug.LogWarning("NULL at " + scope);
			}
			else
			{
				object value = fieldInfo.GetValue(obj);
				string text = ((value == null) ? string.Empty : ((fieldInfo.FieldType.BaseType != typeof(Enum)) ? value.ToString() : ((int)value/*cast due to .constrained prefix*/).ToString()));
				validFields.Add(new PropertyOverride(scope + fieldInfo.Name, text, null, text));
			}
		}
	}

	private bool ApplyComponentOverrides(MonoBehaviour component, ABComponent abComponent)
	{
		bool flag = false;
		for (int i = 0; i < abComponent.m_properties.Count; i++)
		{
			PropertyOverride propertyOverride = abComponent.m_properties[i];
			flag |= ApplyOverrideToObject(component, propertyOverride.m_property, HasOverrideExpired(propertyOverride) ? propertyOverride.m_expiredValue : propertyOverride.m_value);
		}
		return flag;
	}

	private static ABObject FindObjectOverrides(string objectId)
	{
		for (int i = 0; i < s_overrides.Length; i++)
		{
			if (s_overrides[i].m_objectIdentifier == objectId)
			{
				return s_overrides[i];
			}
		}
		return null;
	}

	private void ApplyOverrides(ABObject abObject)
	{
		bool flag = false;
		for (int i = 0; i < abObject.m_components.Count; i++)
		{
			ABComponent aBComponent = abObject.m_components[i];
			MonoBehaviour monoBehaviour = GetCachedComponent(aBComponent.m_componentType, aBComponent.m_componentIndex);
			if (monoBehaviour == null)
			{
				Type type = Type.GetType(aBComponent.m_componentType);
				monoBehaviour = base.gameObject.AddComponent(type) as MonoBehaviour;
				m_cachedComponents = base.transform.GetComponents<MonoBehaviour>();
			}
			if (monoBehaviour != null)
			{
				flag |= ApplyComponentOverrides(monoBehaviour, abObject.m_components[i]);
			}
		}
		if (flag)
		{
			base.gameObject.SendMessage("OnABOverrideSet", SendMessageOptions.DontRequireReceiver);
		}
	}

	private MonoBehaviour GetCachedComponent(string componentName, int index)
	{
		for (int i = 0; i < m_cachedComponents.Length; i++)
		{
			if (!(m_cachedComponents[i] == this) && m_cachedComponents[i].GetType().Name == componentName)
			{
				if (index == 0)
				{
					return m_cachedComponents[i];
				}
				index--;
			}
		}
		return null;
	}

	private static bool GetNameAndIndex(string nameAndIndex, ref string name, ref int index)
	{
		string[] array = nameAndIndex.Split(new char[1] { '[' }, 2);
		name = array[0];
		if (array.Length > 1)
		{
			index = Convert.ToInt32(array[1].Replace("]", string.Empty));
			return true;
		}
		index = -1;
		return false;
	}

	private static void ResizeArray(ref Array array, int newSize)
	{
		Type elementType = array.GetType().GetElementType();
		Array array2 = Array.CreateInstance(elementType, newSize);
		Array.Copy(array, array2, Math.Min(array.Length, array2.Length));
		array = array2;
	}

	private bool ApplyOverrideToObject(object obj, string propertyName, string newValue)
	{
		bool flag = false;
		string empty = string.Empty;
		int index = -1;
		bool flag2 = false;
		FieldInfo[] fields = obj.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
		if (propertyName.Contains("."))
		{
			string[] array = propertyName.Split(new char[1] { '.' }, 2);
			flag2 = GetNameAndIndex(array[0], ref empty, ref index);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!(fieldInfo.Name == empty))
				{
					continue;
				}
				if (flag2)
				{
					if (fieldInfo.FieldType.BaseType == typeof(object[]) || fieldInfo.FieldType.BaseType == typeof(Array))
					{
						IList list = (IList)fieldInfo.GetValue(obj);
						if (index >= 0 && index < list.Count)
						{
							flag |= ApplyOverrideToObject(list[index], array[1], newValue);
						}
					}
				}
				else if (fieldInfo.FieldType.BaseType == typeof(object))
				{
					flag |= ApplyOverrideToObject(fieldInfo.GetValue(obj), array[1], newValue);
				}
			}
			return flag;
		}
		flag2 = GetNameAndIndex(propertyName, ref empty, ref index);
		foreach (FieldInfo fieldInfo2 in fields)
		{
			if (!(fieldInfo2.Name == empty))
			{
				continue;
			}
			flag = true;
			if (fieldInfo2.FieldType.IsArray)
			{
				if (index < 0)
				{
					continue;
				}
				IList list2 = (IList)fieldInfo2.GetValue(obj);
				if (index >= list2.Count)
				{
					int newSize = index + 1;
					Array array2 = (Array)list2;
					ResizeArray(ref array2, newSize);
					list2 = array2;
					fieldInfo2.SetValue(obj, list2);
				}
				try
				{
					if (fieldInfo2.FieldType == typeof(string[]))
					{
						list2[index] = newValue;
					}
					else if (fieldInfo2.FieldType == typeof(int[]))
					{
						list2[index] = Convert.ToInt32(newValue);
					}
					else if (fieldInfo2.FieldType == typeof(float[]))
					{
						list2[index] = Convert.ToSingle(newValue);
					}
					else if (fieldInfo2.FieldType == typeof(double[]))
					{
						list2[index] = Convert.ToDouble(newValue);
					}
					else if (fieldInfo2.FieldType == typeof(bool[]))
					{
						list2[index] = Convert.ToBoolean(newValue);
					}
					else if (list2[index].GetType().BaseType == typeof(Enum))
					{
						list2[index] = Convert.ToInt32(newValue);
					}
				}
				catch (Exception)
				{
				}
				continue;
			}
			try
			{
				if (fieldInfo2.FieldType.BaseType == typeof(Enum))
				{
					fieldInfo2.SetValue(obj, Convert.ToInt32(newValue));
				}
				else if (fieldInfo2.FieldType == typeof(string))
				{
					fieldInfo2.SetValue(obj, newValue);
				}
				else if (fieldInfo2.FieldType == typeof(int))
				{
					fieldInfo2.SetValue(obj, Convert.ToInt32(newValue));
				}
				else if (fieldInfo2.FieldType == typeof(float))
				{
					fieldInfo2.SetValue(obj, Convert.ToSingle(newValue));
				}
				else if (fieldInfo2.FieldType == typeof(double))
				{
					fieldInfo2.SetValue(obj, Convert.ToDouble(newValue));
				}
				else if (fieldInfo2.FieldType == typeof(bool))
				{
					fieldInfo2.SetValue(obj, Convert.ToBoolean(newValue));
				}
			}
			catch (Exception)
			{
			}
		}
		return flag;
	}

	private bool HasOverrideExpired(PropertyOverride propOverride)
	{
		DateTime? endTime = propOverride.m_endTime;
		if (endTime.HasValue)
		{
			if (!HLTime.IsTrustedTime)
			{
				return true;
			}
			DateTime? endTime2 = propOverride.m_endTime;
			if ((endTime2.Value - HLTime.GetCurrentTime().CurrentTime).TotalSeconds <= 0.0)
			{
				return true;
			}
		}
		return false;
	}
}
