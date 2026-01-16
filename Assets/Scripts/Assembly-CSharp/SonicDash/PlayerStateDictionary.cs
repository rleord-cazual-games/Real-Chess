using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using CTNetTypes;

namespace SonicDash
{
	public class PlayerStateDictionary : ICloneable
	{
		private const BindingFlags m_bindingFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		private Dictionary<string, string> m_dictionary = new Dictionary<string, string>();

		public bool HasContents()
		{
			return m_dictionary.Count > 0;
		}

		public IDictionary getDictionary()
		{
			return m_dictionary;
		}

		public string ExtractData(string keyname)
		{
			string value;
			if (m_dictionary.TryGetValue(keyname, out value))
			{
				return value;
			}
			return string.Empty;
		}

		public object Clone()
		{
			PlayerStateDictionary playerStateDictionary = new PlayerStateDictionary();
			playerStateDictionary.m_dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> item in m_dictionary)
			{
				playerStateDictionary.m_dictionary.Add(item.Key, item.Value);
			}
			return playerStateDictionary;
		}

		public static PlayerStateDataPairArray ToPlayerStateDataDictionary(PlayerStateDictionary dictionary)
		{
			PlayerStateDataPair[] array = new PlayerStateDataPair[dictionary.m_dictionary.Count];
			int num = 0;
			foreach (KeyValuePair<string, string> item in dictionary.m_dictionary)
			{
				array[num] = new PlayerStateDataPair();
				array[num].K = item.Key;
				array[num].V = item.Value;
				num++;
			}
			PlayerStateDataPairArray playerStateDataPairArray = new PlayerStateDataPairArray();
			playerStateDataPairArray.PlayerStateData = array;
			return playerStateDataPairArray;
		}

		public static PlayerStateDictionary FromPlayerStateDataDictionary(PlayerStateDataPairArray pairs)
		{
			PlayerStateDictionary playerStateDictionary = new PlayerStateDictionary();
			if (pairs != null && pairs.PlayerStateData != null)
			{
				for (int i = 0; i < pairs.PlayerStateData.Length; i++)
				{
					playerStateDictionary.m_dictionary.Add(pairs.PlayerStateData[i].K, pairs.PlayerStateData[i].V);
				}
			}
			return playerStateDictionary;
		}

		public static void ToPlayerState(PlayerStateDictionary dictionary, PlayerState playerStateToFill)
		{
			if (playerStateToFill == null || dictionary.m_dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> item in dictionary.m_dictionary)
			{
				DecodePropertyAndSet(playerStateToFill, item.Key, item.Value);
			}
		}

		private static void SetValue(PropertyInfo property, object propertyObject, object value, object[] indexArray)
		{
			if (property.CanWrite)
			{
				Type propertyType = property.PropertyType;
				if (propertyType == typeof(int) || propertyType == typeof(float) || propertyType == typeof(uint) || propertyType == typeof(long) || propertyType == typeof(sbyte) || propertyType == typeof(byte) || propertyType == typeof(short) || propertyType == typeof(ushort) || propertyType == typeof(ulong) || propertyType == typeof(double) || propertyType == typeof(decimal) || propertyType == typeof(bool))
				{
					property.SetValue(propertyObject, Convert.ChangeType(value, property.PropertyType), indexArray);
				}
				else if (propertyType.IsEnum)
				{
					int value2 = (int)Convert.ChangeType(value, typeof(int));
					property.SetValue(propertyObject, Enum.ToObject(propertyType, value2), indexArray);
				}
				else if (propertyType == typeof(DateTime))
				{
					DateTime dateTime = DateTime.FromBinary((long)Convert.ChangeType(value, typeof(long)));
					property.SetValue(propertyObject, dateTime, indexArray);
				}
				else if (propertyType.IsArray)
				{
					Array array = (Array)property.GetValue(propertyObject, null);
					SetValue(array, value, (int)Convert.ChangeType(indexArray[0], typeof(int)));
				}
				else if (propertyType == typeof(string))
				{
					property.SetValue(propertyObject, value, indexArray);
				}
				else if (propertyType == value.GetType())
				{
					property.SetValue(propertyObject, value, indexArray);
				}
			}
		}

		private static void SetValue(Array array, object value, int index)
		{
			Type elementType = array.GetType().GetElementType();
			if (elementType == typeof(int) || elementType == typeof(float) || elementType == typeof(uint) || elementType == typeof(long) || elementType == typeof(sbyte) || elementType == typeof(byte) || elementType == typeof(short) || elementType == typeof(ushort) || elementType == typeof(ulong) || elementType == typeof(double) || elementType == typeof(decimal) || elementType == typeof(bool))
			{
				array.SetValue(Convert.ChangeType(value, elementType), index);
			}
			else if (elementType == typeof(DateTime))
			{
				DateTime dateTime = DateTime.FromBinary((long)Convert.ChangeType(value, typeof(long)));
				array.SetValue(dateTime, index);
			}
			else if (elementType == value.GetType())
			{
				array.SetValue(value, index);
			}
		}

		private static void DecodePropertyAndSet(object startObject, string key, string valueToSet)
		{
			string text = key;
			string text2 = null;
			int num = key.IndexOf('.');
			if (num != -1)
			{
				text = key.Remove(num);
				text2 = key.Substring(num + 1);
			}
			string text3 = null;
			int num2 = text.IndexOf('[');
			if (num2 != -1)
			{
				text3 = text.Substring(num2 + 1, text.IndexOf(']') - (num2 + 1));
				text = text.Remove(num2);
			}
			PropertyInfo property = startObject.GetType().GetProperty(text, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property == null)
			{
				return;
			}
			object[] indexArray = null;
			if (text3 != null)
			{
				if (property.PropertyType.IsArray)
				{
					object obj = Convert.ChangeType(text3, typeof(int));
					indexArray = new object[1] { obj };
				}
				else if (property.GetIndexParameters().Length > 0)
				{
					object obj2 = Convert.ChangeType(text3, property.GetIndexParameters()[0].ParameterType);
					indexArray = new object[1] { obj2 };
				}
			}
			object value = GetValue(property, startObject, indexArray);
			if (text2 != null)
			{
				DecodePropertyAndSet(value, text2, valueToSet);
				if (!value.GetType().IsByRef)
				{
					SetValue(property, startObject, value, indexArray);
				}
			}
			else
			{
				SetValue(property, startObject, valueToSet, indexArray);
			}
		}

		private static object CreateInstance(Type type)
		{
			if (type == typeof(string))
			{
				return new string(string.Empty.ToCharArray());
			}
			return Activator.CreateInstance(type);
		}

		private static object GetValue(PropertyInfo property, object obj, object[] indexArray)
		{
			Type type = obj.GetType();
			Type propertyType = property.PropertyType;
			if (type.IsGenericType)
			{
				if (type.GetGenericTypeDefinition() == typeof(Dictionary<, >))
				{
					IDictionary dictionary = obj as IDictionary;
					if (indexArray.Length > 0 && !dictionary.Contains(indexArray[0]))
					{
						dictionary.Add(indexArray[0], CreateInstance(property.PropertyType));
					}
				}
				else if (type.GetGenericTypeDefinition() == typeof(List<>))
				{
					IList list = obj as IList;
					if (indexArray.Length > 0)
					{
						int num = (int)Convert.ChangeType(indexArray[0], typeof(int));
						while (list.Count <= num)
						{
							list.Add(CreateInstance(propertyType));
						}
					}
				}
			}
			if (propertyType.IsArray)
			{
				int num2 = (int)Convert.ChangeType(indexArray[0], typeof(int));
				int num3 = num2 + 1;
				Array array = (Array)property.GetValue(obj, null);
				if (array == null)
				{
					object value = Activator.CreateInstance(propertyType, num3);
					property.SetValue(obj, value, null);
				}
				else if (array.Length < num3)
				{
					object obj2 = Activator.CreateInstance(propertyType, num3);
					Array.Copy(array, (Array)obj2, array.Length);
					property.SetValue(obj, obj2, null);
				}
				array = (Array)property.GetValue(obj, null);
				return array.GetValue(num2);
			}
			return property.GetValue(obj, indexArray);
		}

		public static PlayerStateDictionary FromPlayerState(PlayerState playerState)
		{
			if (playerState == null)
			{
				return null;
			}
			PlayerStateDictionary playerStateDictionary = new PlayerStateDictionary();
			playerStateDictionary.AddObjectToDictionary(string.Empty, playerState);
			return playerStateDictionary;
		}

		private void AddObjectToDictionary(string basePath, object objectToAdd)
		{
			if (objectToAdd == null)
			{
				return;
			}
			Type type = objectToAdd.GetType();
			if (type.IsDefined(typeof(ObsoleteAttribute), true))
			{
				return;
			}
			bool flag = type.IsDefined(typeof(PlayerStateStruct), true);
			if (type.IsGenericType)
			{
				if (type.GetGenericTypeDefinition() == typeof(Dictionary<, >))
				{
					IDictionary dictionary = (IDictionary)objectToAdd;
					AddDictionaryToDictionary(basePath, dictionary);
				}
				else if (type.GetGenericTypeDefinition() == typeof(List<>))
				{
					IList list = (IList)objectToAdd;
					AddListToDictionary(basePath, list);
				}
			}
			else if (type.IsArray)
			{
				Array array = objectToAdd as Array;
				AddArrayToDictionary(basePath, array);
			}
			else if (type == typeof(string))
			{
				AddBasicTypeToDictionary(basePath, objectToAdd);
			}
			else if (type.IsClass || flag)
			{
				PropertyInfo[] properties = type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				for (int i = 0; i < properties.Length; i++)
				{
					if (properties[i].CanWrite && !properties[i].IsDefined(typeof(ObsoleteAttribute), true))
					{
						string basePath2 = string.Format("{0}.{1}", basePath, properties[i].Name);
						object value = properties[i].GetValue(objectToAdd, null);
						AddObjectToDictionary(basePath2, value);
					}
				}
			}
			else
			{
				AddBasicTypeToDictionary(basePath, objectToAdd);
			}
		}

		private void AddBasicTypeToDictionary(string path, object objectToAdd)
		{
			if (path[0] == '.')
			{
				path = path.Substring(1);
			}
			Type type = objectToAdd.GetType();
			if (type == typeof(string))
			{
				string value = (string)objectToAdd;
				m_dictionary.Add(path, value);
			}
			else if (type == typeof(int))
			{
				int num = (int)objectToAdd;
				m_dictionary.Add(path, num.ToString());
			}
			else if (type == typeof(long))
			{
				long num2 = (long)objectToAdd;
				m_dictionary.Add(path, num2.ToString());
			}
			else if (type == typeof(float))
			{
				float num3 = (float)objectToAdd;
				m_dictionary.Add(path, num3.ToString());
			}
			else if (type == typeof(double))
			{
				double num4 = (double)objectToAdd;
				m_dictionary.Add(path, num4.ToString());
			}
			else if (type == typeof(DateTime))
			{
				DateTime dateTime = (DateTime)objectToAdd;
				m_dictionary.Add(path, dateTime.ToBinary().ToString());
			}
			else if (type.IsEnum)
			{
				int num5 = (int)objectToAdd;
				m_dictionary.Add(path, num5.ToString());
			}
			else if (type == typeof(bool))
			{
				bool flag = (bool)objectToAdd;
				m_dictionary.Add(path, flag.ToString());
			}
		}

		private void AddDictionaryToDictionary(string path, IDictionary dictionary)
		{
			ICollection keys = dictionary.Keys;
			PropertyInfo property = dictionary.GetType().GetProperty("Item");
			foreach (object item in keys)
			{
				string basePath = string.Format("{0}.Item[{1}]", path, item.ToString());
				object value = property.GetValue(dictionary, new object[1] { item });
				AddObjectToDictionary(basePath, value);
			}
		}

		private void AddListToDictionary(string path, IList list)
		{
			PropertyInfo property = list.GetType().GetProperty("Item");
			for (int i = 0; i < list.Count; i++)
			{
				int num = i;
				string basePath = string.Format("{0}.Item[{1}]", path, num.ToString());
				object value = property.GetValue(list, new object[1] { num });
				AddObjectToDictionary(basePath, value);
			}
		}

		private void AddArrayToDictionary(string path, Array array)
		{
			for (int i = 0; i < array.Length; i++)
			{
				string basePath = string.Format("{0}[{1}]", path, i.ToString());
				AddObjectToDictionary(basePath, array.GetValue(i));
			}
		}

		public void ApplyTransaction(PlayerStateDataTransaction transaction)
		{
			PlayerStateDataPairArray removals = transaction.Removals;
			for (int i = 0; i < removals.PlayerStateData.Length; i++)
			{
				if (m_dictionary.ContainsKey(removals.PlayerStateData[i].K))
				{
					m_dictionary.Remove(removals.PlayerStateData[i].K);
				}
			}
			PlayerStateDataPairArray additions = transaction.Additions;
			for (int j = 0; j < additions.PlayerStateData.Length; j++)
			{
				if (!m_dictionary.ContainsKey(additions.PlayerStateData[j].K))
				{
					m_dictionary.Add(additions.PlayerStateData[j].K, additions.PlayerStateData[j].V);
				}
			}
			PlayerStateDataPairArray updates = transaction.Updates;
			for (int k = 0; k < updates.PlayerStateData.Length; k++)
			{
				if (m_dictionary.ContainsKey(updates.PlayerStateData[k].K))
				{
					m_dictionary[updates.PlayerStateData[k].K] = updates.PlayerStateData[k].V;
				}
			}
		}

		public static PlayerStateDictionary GetDifference_Additions(PlayerStateDictionary from, PlayerStateDictionary to)
		{
			PlayerStateDictionary playerStateDictionary = new PlayerStateDictionary();
			foreach (KeyValuePair<string, string> item in to.m_dictionary)
			{
				if (!from.m_dictionary.ContainsKey(item.Key))
				{
					playerStateDictionary.m_dictionary.Add(item.Key, item.Value);
				}
			}
			return playerStateDictionary;
		}

		public static PlayerStateDictionary GetDifference_Removals(PlayerStateDictionary from, PlayerStateDictionary to)
		{
			return GetDifference_Additions(to, from);
		}

		public static PlayerStateDictionary GetDifference_Edits(PlayerStateDictionary from, PlayerStateDictionary to)
		{
			PlayerStateDictionary playerStateDictionary = new PlayerStateDictionary();
			foreach (KeyValuePair<string, string> item in from.m_dictionary)
			{
				if (to.m_dictionary.ContainsKey(item.Key) && !item.Value.Equals(to.m_dictionary[item.Key]))
				{
					playerStateDictionary.m_dictionary.Add(item.Key, to.m_dictionary[item.Key]);
				}
			}
			return playerStateDictionary;
		}
	}
}
