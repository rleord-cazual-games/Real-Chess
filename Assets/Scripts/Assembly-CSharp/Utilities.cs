using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;

public class Utilities
{
	public static T FindObjectOfType<T>() where T : Behaviour
	{
		return UnityEngine.Object.FindObjectOfType(typeof(T)) as T;
	}

	public static T[] FindObjectsOfType<T>() where T : Behaviour
	{
		return UnityEngine.Object.FindObjectsOfType(typeof(T)) as T[];
	}

	public static T[] FindObjectsOfTypeAll<T>() where T : Behaviour
	{
		return Resources.FindObjectsOfTypeAll(typeof(T)) as T[];
	}

	public static T GetComponentInChildren<T>(GameObject source) where T : MonoBehaviour
	{
		T[] componentsInChildren = source.GetComponentsInChildren<T>(true);
		if (componentsInChildren == null)
		{
			return (T)null;
		}
		if (componentsInChildren.Length == 0)
		{
			return (T)null;
		}
		return componentsInChildren[0];
	}

	public static int CalculateFreeAmount(int price, int reward, int conversion)
	{
		return reward - price * conversion;
	}

	public static T GetComponentInParent<T>(GameObject source) where T : MonoBehaviour
	{
		T val = (T)null;
		Transform parent = source.transform.parent;
		if (parent != null)
		{
			do
			{
				val = parent.GetComponent<T>();
				parent = parent.parent;
			}
			while (parent != null && val == null);
		}
		return val;
	}

	public static T GetComponentInSelfOrChildren<T>(GameObject source) where T : MonoBehaviour
	{
		T val = source.GetComponent<T>();
		if (val == null)
		{
			val = source.GetComponentInChildren<T>();
		}
		return val;
	}

	public static T[] GetComponentsInChildrenNonRecursive<T>(GameObject source, bool includeInactive) where T : MonoBehaviour
	{
		List<T> list = new List<T>();
		for (int i = 0; i < source.transform.childCount; i++)
		{
			GameObject gameObject = source.transform.GetChild(i).gameObject;
			if (includeInactive || gameObject.activeSelf)
			{
				T component = gameObject.GetComponent<T>();
				if ((bool)component)
				{
					list.Add(component);
				}
			}
		}
		return list.ToArray();
	}

	public static T FindComponentInTree<T>(MonoBehaviour source) where T : MonoBehaviour
	{
		T val = GetComponentInSelfOrChildren<T>(source.gameObject);
		if (val == null)
		{
			Transform parent = source.transform.parent;
			while (parent != null)
			{
				val = parent.GetComponent<T>();
				if (val != null)
				{
					break;
				}
				parent = parent.transform.parent;
			}
		}
		return val;
	}

	public static T FindComponentInTree<T>(GameObject source) where T : MonoBehaviour
	{
		T val = source.GetComponent<T>();
		if (val == null)
		{
			val = source.GetComponentInChildren<T>();
		}
		if (val == null)
		{
			Transform parent = source.transform.parent;
			while (parent != null)
			{
				val = parent.GetComponent<T>();
				if (val != null)
				{
					break;
				}
				parent = parent.transform.parent;
			}
		}
		return val;
	}

	public static GameObject FindInChildren(GameObject source, string name)
	{
		Transform[] componentsInChildren = source.GetComponentsInChildren<Transform>(true);
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			if (transform.name == name)
			{
				return transform.gameObject;
			}
		}
		return null;
	}

	public static GameObject FindTagInChildren(GameObject source, string tag)
	{
		Transform[] componentsInChildren = source.GetComponentsInChildren<Transform>(true);
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			if (transform.tag == tag)
			{
				return transform.gameObject;
			}
		}
		return null;
	}

	public static void Unused<T>(T unusedVariable)
	{
	}

	public static void Shuffle<T>(List<T> list)
	{
		int num = list.Count;
		while (num > 1)
		{
			num--;
			int index = UnityEngine.Random.Range(0, num + 1);
			T value = list[index];
			list[index] = list[num];
			list[num] = value;
		}
	}

	public static void SetLayerRecursively(GameObject obj, string layerName)
	{
		if (layerName != null)
		{
			int num = LayerMask.NameToLayer(layerName);
			if (num > -1 && num < 32)
			{
				SetLayerRecursively(obj, num);
			}
		}
	}

	public static void SetLayerRecursively(GameObject obj, int newLayer)
	{
		if (null == obj)
		{
			return;
		}
		obj.layer = newLayer;
		for (int i = 0; i < obj.transform.childCount; i++)
		{
			Transform child = obj.transform.GetChild(i);
			if (!(null == child))
			{
				SetLayerRecursively(child.gameObject, newLayer);
			}
		}
	}

	public static bool GetIsLandscape()
	{
		if (Application.isPlaying)
		{
			return Screen.width > Screen.height;
		}
		return Screen.width > Screen.height;
	}

	public static string GetGameObjectPath(GameObject obj)
	{
		string text = obj.name;
		while (obj.transform.parent != null)
		{
			obj = obj.transform.parent.gameObject;
			text = obj.name + "/" + text;
		}
		return text;
	}

	public static string GetGameObjectPath(GameObject obj, string seperator)
	{
		string text = obj.name;
		while (obj.transform.parent != null)
		{
			obj = obj.transform.parent.gameObject;
			text = obj.name + seperator + text;
		}
		return text;
	}

	public static void ResetTransformToIdentity(Transform transform)
	{
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
	}

	public static IEnumerator UnloadUnusedAssetsNextFrame()
	{
		yield return new WaitForFixedUpdate();
		Resources.UnloadUnusedAssets();
	}

	public static void ParentAndRetainLocalTransform(Transform child, Transform parent)
	{
		Vector3 localPosition = child.localPosition;
		Quaternion localRotation = child.localRotation;
		Vector3 localScale = child.localScale;
		child.parent = parent;
		child.localPosition = localPosition;
		child.localRotation = localRotation;
		child.localScale = localScale;
	}

	public static DateTime FromUnixTime(long unixTime)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(unixTime);
	}

	public static long ToUnixTime(DateTime date)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return Convert.ToInt64((date - dateTime).TotalMilliseconds);
	}

	public static bool EnsureComponent<T>(GameObject obj) where T : MonoBehaviour
	{
		if (obj.GetComponent<T>() == null)
		{
			obj.AddComponent<T>();
			return true;
		}
		return false;
	}

	public static bool HasZeroScale(GameObject objectToCheck)
	{
		Transform transform = objectToCheck.transform;
		while (transform != null)
		{
			if (transform.localScale == Vector3.zero)
			{
				return true;
			}
			transform = transform.parent;
		}
		return false;
	}

	public static void ShallowCopy_Slow<T>(T source, T destination)
	{
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		Dictionary<string, FieldInfo> dictionary = typeof(T).GetFields(bindingAttr).ToDictionary((FieldInfo f) => f.Name);
		FieldInfo[] fields = source.GetType().GetFields(bindingAttr);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (dictionary.ContainsKey(fieldInfo.Name))
			{
				dictionary[fieldInfo.Name].SetValue(destination, fieldInfo.GetValue(source));
			}
		}
	}

	public static void DeepCopy_Slow<T>(T original, T destination) where T : Component
	{
		Type type = original.GetType();
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		PropertyInfo[] properties = type.GetProperties(bindingAttr);
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.CanWrite)
			{
				try
				{
					propertyInfo.SetValue(destination, propertyInfo.GetValue(original, null), null);
				}
				catch
				{
				}
			}
		}
		FieldInfo[] fields = type.GetFields(bindingAttr);
		FieldInfo[] array2 = fields;
		foreach (FieldInfo fieldInfo in array2)
		{
			fieldInfo.SetValue(destination, fieldInfo.GetValue(original));
		}
	}

	public static string FormatVariableName(string name)
	{
		string input = Regex.Replace(name, "([a-z])([A-Z])", "$1 $2");
		return Regex.Replace(input, "^[cms]?_([a-z])", (Match m) => (!m.Success) ? string.Empty : m.Groups[1].ToString().ToUpper());
	}

	public static IEnumerator WaitForRealSeconds(float time)
	{
		float start = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup < start + time)
		{
			yield return null;
		}
	}
}
