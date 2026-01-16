using System.Collections;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	public static T Instance { get; protected set; }

	public Singleton()
	{
		Instance = this as T;
	}

	public static IEnumerator WaitOnInstance()
	{
		while (Instance == null)
		{
			yield return null;
		}
	}
}
