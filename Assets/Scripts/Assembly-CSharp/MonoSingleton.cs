using System.Collections;
using UnityEngine;

public class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
	public static T Instance { get; private set; }

	public static IEnumerator WaitOnInstance()
	{
		while (Instance == null)
		{
			yield return null;
		}
	}

	protected virtual void Awake()
	{
		if (Instance == null)
		{
			Instance = this as T;
		}
		else if (Application.isPlaying)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			Object.DestroyImmediate(base.gameObject);
		}
	}

	public void DestoryInstance()
	{
		T instance = Instance;
		Object.DestroyImmediate(instance.gameObject);
		Instance = (T)null;
	}
}
