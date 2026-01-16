using UnityEngine;

public class HLEventDispatch_Test : MonoBehaviour
{
	private int m_frameCount;

	private bool m_eventsCalled;

	private void Start()
	{
		HLEventDispatch.RegisterInterest("NoParams", this);
		HLEventDispatch.RegisterInterest("OneParams", this);
		HLEventDispatch.RegisterInterest("TwoParams", this);
		HLEventDispatch.RegisterInterest("ThreeParams", this);
		HLEventDispatch.RegisterInterest("ArrayParams", this);
	}

	private void Update()
	{
		m_frameCount++;
		if (m_frameCount >= 10 && !m_eventsCalled)
		{
			Debug.Log("Calling Event - Event_NoParams");
			HLEventDispatch.GenerateEvent("NoParams");
			Debug.Log("Calling Event - Event_OneParams with 'Elephant'");
			HLEventDispatch.GenerateEvent("OneParams", "Elephant");
			Debug.Log("Calling Event - Event_TwoParams with 'Monkey' and 'Apple'");
			HLEventDispatch.GenerateEvent("TwoParams", "Monkey", "Apple");
			Debug.Log("Calling Event - Event_ThreeParams with 'Car', 'Bus' and 'Bike'");
			HLEventDispatch.GenerateEvent("ThreeParams", "Car", "Bus", "Bike");
			Debug.Log("Calling Event - Event_ArrayParams with 'a', 'b', 'c', 'd', and 'e'");
			object[] parameters = new object[5] { "a", "b", "c", "d", "e" };
			HLEventDispatch.GenerateEvent("ArrayParams", parameters);
			m_eventsCalled = true;
		}
	}

	private void Event_NoParams()
	{
		Debug.Log("Event Called - Event_NoParams");
	}

	private void Event_OneParams(string paramMessage)
	{
		Debug.Log(string.Format("Event Called - Event_OneParams '{0}'", paramMessage));
	}

	private void Event_TwoParams(string paramMessage1, string paramMessage2)
	{
		Debug.Log(string.Format("Event Called - Event_TwoParams '{0} {1}'", paramMessage1, paramMessage2));
	}

	private void Event_ThreeParams(string paramMessage1, string paramMessage2, string paramMessage3)
	{
		Debug.Log(string.Format("Event Called - Event_ThreeParams '{0} {1} {2}'", paramMessage1, paramMessage2, paramMessage3));
	}

	private void Event_ArrayParams(string paramMessage1, string paramMessage2, string paramMessage3, string paramMessage4, string paramMessage5)
	{
		Debug.Log(string.Format("Event Called - Event_ArrayParams '{0} {1} {2} {3} {4}'", paramMessage1, paramMessage2, paramMessage3, paramMessage4, paramMessage5));
	}
}
