using System;
using CTNetTypes;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class TriggerPushNotificationDebugHandler : MonoBehaviour
{
	public int[] m_targetIds0 = new int[1] { 10000002 };

	public int[] m_targetIds1 = new int[1] { 10000003 };

	public string m_message;

	public string m_launch;

	private void Awake()
	{
		GetComponent<Button>().onClick.AddListener(Click);
	}

	public void Click()
	{
		PostNotificationMessage[] array = new PostNotificationMessage[2]
		{
			new PostNotificationMessage(),
			null
		};
		array[0].RecipientIds = Array.ConvertAll(m_targetIds0, (Converter<int, long>)((int val) => val));
		array[0].Message = m_message;
		array[1] = new PostNotificationMessage();
		array[1].RecipientIds = Array.ConvertAll(m_targetIds1, (Converter<int, long>)((int val) => val));
		array[1].Message = m_message;
		MonoSingleton<ServerDispatch>.Instance.DoPostNotification(array, m_launch);
	}
}
