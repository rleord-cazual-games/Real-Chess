using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HLNetSimpleWWW : MonoBehaviour
{
	private static HLNetSimpleWWW _instance;

	private List<Action> onQuit = new List<Action>();

	public static HLNetSimpleWWW Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("HLNetSimpleWWW", typeof(HLNetSimpleWWW)).GetComponent<HLNetSimpleWWW>();
				_instance.gameObject.hideFlags = HideFlags.HideAndDontSave;
			}
			return _instance;
		}
	}

	public void Send(HLNetHTTPRequest request, Action<HLNetHTTPRequest> requestDelegate)
	{
		StartCoroutine(_Send(request, requestDelegate));
	}

	public void Send(HLNetHTTPRequest request, Action<HLNetHTTPResponse> responseDelegate)
	{
		StartCoroutine(_Send(request, responseDelegate));
	}

	private IEnumerator _Send(HLNetHTTPRequest request, Action<HLNetHTTPResponse> responseDelegate)
	{
		request.Send();
		while (!request.isDone)
		{
			yield return new WaitForEndOfFrame();
		}
		if (request.exception == null)
		{
			responseDelegate(request.response);
		}
	}

	private IEnumerator _Send(HLNetHTTPRequest request, Action<HLNetHTTPRequest> requestDelegate)
	{
		request.Send();
		while (!request.isDone)
		{
			yield return new WaitForEndOfFrame();
		}
		requestDelegate(request);
	}

	public void OnQuit(Action fn)
	{
		onQuit.Add(fn);
	}

	private void OnApplicationQuit()
	{
		foreach (Action item in onQuit)
		{
			try
			{
				item();
			}
			catch (Exception)
			{
			}
		}
	}
}
