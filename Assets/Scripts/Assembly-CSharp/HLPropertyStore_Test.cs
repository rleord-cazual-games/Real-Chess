using UnityEngine;

public class HLPropertyStore_Test : MonoBehaviour
{
	private enum LoadState
	{
		Load = 0,
		Reset = 1
	}

	private const string SaveProperty_Int = "Save Property Int";

	private const string SaveProperty_Long = "Save Property Long";

	private const string SaveProperty_Float = "Save Property Float";

	private const string SaveProperty_Double = "Save Property Double";

	private const string SaveProperty_String = "Save Property String";

	private const string SaveProperty_Bool = "Save Property Bool";

	private const int SaveValue_Int = 56;

	private const long SaveValue_Long = 999999999999999999L;

	private const float SaveValue_Float = 2.3f;

	private const double SaveValue_Double = 99.99;

	private const string SaveValue_String = "String Value";

	private const bool SaveValue_Bool = true;

	private LoadState m_loadState;

	private void Start()
	{
		HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
		HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
		HLPropertyStore.Save();
		m_loadState = LoadState.Load;
		HLPropertyStore.Load();
		m_loadState = LoadState.Reset;
		HLPropertyStore.Reset();
	}

	private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
	{
		Debug.Log("PropertyStore save event called");
		propertyList.AddProperty("Save Property Int", 56);
		propertyList.AddProperty("Save Property Long", 999999999999999999L);
		propertyList.AddProperty("Save Property Float", 2.3f);
		propertyList.AddProperty("Save Property Double", 99.99);
		propertyList.AddProperty("Save Property String", "String Value");
		propertyList.AddProperty("Save Property Bool", true);
	}

	private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
	{
		if (m_loadState == LoadState.Load)
		{
			Debug.Log("PropertyStore load event called for a load");
			bool flag = propertyList.PropertyValid("Save Property Int");
			bool flag2 = propertyList.PropertyValid("Save Property Long");
			bool flag3 = propertyList.PropertyValid("Save Property Float");
			bool flag4 = propertyList.PropertyValid("Save Property Double");
			bool flag5 = propertyList.PropertyValid("Save Property String");
			bool flag6 = propertyList.PropertyValid("Save Property Bool");
			int num = propertyList.AsInt("Save Property Int");
			long num2 = propertyList.AsLong("Save Property Long");
			float num3 = propertyList.AsFloat("Save Property Float");
			double num4 = propertyList.AsDouble("Save Property Double");
			string text = propertyList.AsString("Save Property String");
			bool flag7 = propertyList.AsBool("Save Property Bool");
		}
		else if (m_loadState == LoadState.Reset)
		{
			Debug.Log("PropertyStore load event called for a reset");
			if (propertyList.Properties.Count != 0)
			{
				Debug.Log("Fail: Reset did not return a clean property list");
			}
		}
		else
		{
			Debug.Log("Fail: PropertyStore load event called for an unknown reason");
		}
	}
}
