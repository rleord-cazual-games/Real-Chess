using System;
using System.Collections.Generic;
using System.Reflection;

public class HLEventDispatch
{
	public enum Priority
	{
		Highest = 0,
		High = 1,
		Normal = 2,
		Low = 3,
		Lowest = 4
	}

	private class ObjectProperties
	{
		public object m_interestedObject;

		public MethodInfo m_eventMethod;

		public Priority m_priority = Priority.Normal;

		public ObjectProperties(object interestedObject, MethodInfo eventMethod, Priority priority)
		{
			m_interestedObject = interestedObject;
			m_eventMethod = eventMethod;
			m_priority = priority;
		}
	}

	private class ObjectList
	{
		public List<ObjectProperties> m_interestedObjects = new List<ObjectProperties>();

		public List<ObjectProperties> m_pendingInterestedObjects = new List<ObjectProperties>();

		public List<object> m_pendingUninterestedObjects = new List<object>();
	}

	private static Dictionary<int, ObjectList> s_eventObjects;

	private static int[] s_parametersStackDepth;

	private static object[][][] s_parameterLists;

	static HLEventDispatch()
	{
		s_eventObjects = new Dictionary<int, ObjectList>();
		s_parametersStackDepth = new int[3];
		s_parameterLists = new object[3][][];
		for (int i = 0; i < 3; i++)
		{
			s_parameterLists[i] = new object[5][];
			for (int j = 0; j < 5; j++)
			{
				s_parameterLists[i][j] = new object[i + 1];
			}
		}
	}

	public static void GenerateEvent(string eventName)
	{
		GenerateEvent(eventName, null);
	}

	public static void GenerateEvent(string eventName, object parameter)
	{
		int num = s_parametersStackDepth[0];
		s_parameterLists[0][num][0] = parameter;
		s_parametersStackDepth[0]++;
		GenerateEvent(eventName, s_parameterLists[0][num]);
		s_parametersStackDepth[0]--;
	}

	public static void GenerateEvent(string eventName, object parameter1, object parameter2)
	{
		int num = s_parametersStackDepth[1];
		s_parameterLists[1][num][0] = parameter1;
		s_parameterLists[1][num][1] = parameter2;
		s_parametersStackDepth[1]++;
		GenerateEvent(eventName, s_parameterLists[1][num]);
		s_parametersStackDepth[1]--;
	}

	public static void GenerateEvent(string eventName, object parameter1, object parameter2, object parameter3)
	{
		int num = s_parametersStackDepth[2];
		s_parameterLists[2][num][0] = parameter1;
		s_parameterLists[2][num][1] = parameter2;
		s_parameterLists[2][num][2] = parameter3;
		s_parametersStackDepth[2]++;
		GenerateEvent(eventName, s_parameterLists[2][num]);
		s_parametersStackDepth[2]--;
	}

	public static void GenerateEvent(string eventName, object[] parameters)
	{
		ObjectList objectList = FindObjectList(eventName, false);
		if (objectList != null)
		{
			ProcessPendingObjects(objectList);
			SendEventToObjectList(objectList.m_interestedObjects, parameters);
		}
	}

	public static void RegisterInterest(string eventName, object interestedObject)
	{
		RegisterInterest(eventName, interestedObject, Priority.Normal);
	}

	public static void RegisterInterest(string eventName, object interestedObject, Priority priority)
	{
		ObjectList objectList = FindObjectList(eventName, true);
		objectList.m_pendingUninterestedObjects.RemoveAll((object thisElement) => interestedObject == thisElement);
		bool flag = objectList.m_interestedObjects.Exists((ObjectProperties thisElement) => interestedObject == thisElement.m_interestedObject);
		if (!flag)
		{
			flag = objectList.m_pendingInterestedObjects.Exists((ObjectProperties thisElement) => interestedObject == thisElement.m_interestedObject);
		}
		if (!flag)
		{
			MethodInfo methodInfo = GetMethodInfo(interestedObject, eventName);
			objectList.m_pendingInterestedObjects.Add(new ObjectProperties(interestedObject, methodInfo, priority));
		}
	}

	public static void UnregisterInterest(string eventName, object uninterestedObject)
	{
		ObjectList objectList = FindObjectList(eventName, false);
		if (objectList != null)
		{
			objectList.m_pendingInterestedObjects.RemoveAll((ObjectProperties thisElement) => uninterestedObject == thisElement.m_interestedObject);
			objectList.m_pendingUninterestedObjects.Add(uninterestedObject);
		}
	}

	public static void UnregisterAllInterests(object uninterestedObject)
	{
		foreach (ObjectList value in s_eventObjects.Values)
		{
			value.m_pendingInterestedObjects.RemoveAll((ObjectProperties listenerPair) => uninterestedObject == listenerPair.m_interestedObject);
			value.m_pendingUninterestedObjects.Add(uninterestedObject);
		}
	}

	private static ObjectList FindObjectList(string eventName, bool createIfInvalid)
	{
		int hashCode = eventName.GetHashCode();
		ObjectList value = null;
		s_eventObjects.TryGetValue(hashCode, out value);
		if (value == null && createIfInvalid)
		{
			value = new ObjectList();
			s_eventObjects.Add(hashCode, value);
		}
		return value;
	}

	private static void SendEventToObjectList(List<ObjectProperties> objectList, object[] parameters)
	{
		foreach (ObjectProperties @object in objectList)
		{
			if (@object.m_interestedObject != null && @object.m_eventMethod != null)
			{
				try
				{
					@object.m_eventMethod.Invoke(@object.m_interestedObject, parameters);
				}
				catch (TargetParameterCountException)
				{
					string text = @object.m_interestedObject.ToString();
				}
			}
		}
	}

	private static MethodInfo GetMethodInfo(object interestedObject, string eventName)
	{
		string eventMethodName = GetEventMethodName(eventName);
		Type type = interestedObject.GetType();
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		return type.GetMethod(eventMethodName, bindingAttr);
	}

	private static string GetEventMethodName(string eventName)
	{
		return string.Format("Event_{0}", eventName);
	}

	private static void ProcessPendingObjects(ObjectList objectList)
	{
		if (objectList.m_pendingInterestedObjects.Count > 0)
		{
			objectList.m_interestedObjects.AddRange(objectList.m_pendingInterestedObjects);
			objectList.m_pendingInterestedObjects.Clear();
		}
		if (objectList.m_interestedObjects.Count > 0)
		{
			for (int i = 0; i < objectList.m_pendingUninterestedObjects.Count; i++)
			{
				object removeThis = objectList.m_pendingUninterestedObjects[i];
				objectList.m_interestedObjects.RemoveAll((ObjectProperties x) => x.m_interestedObject == removeThis);
			}
			objectList.m_interestedObjects.RemoveAll((ObjectProperties x) => x == null);
		}
		objectList.m_pendingUninterestedObjects.Clear();
		if (objectList.m_interestedObjects.Count > 0)
		{
			objectList.m_interestedObjects.Sort((ObjectProperties first, ObjectProperties second) => first.m_priority.CompareTo(second.m_priority));
		}
	}
}
