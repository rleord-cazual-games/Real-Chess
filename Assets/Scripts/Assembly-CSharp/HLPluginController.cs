using System;
using System.Collections;
using System.IO;
using HLPlugin;
using Hardlight;
using SonicDash;
using UnityEngine;

public class HLPluginController : MonoBehaviour
{
	[Flags]
	private enum State
	{
		InitialisedBoot = 1,
		InitialisedGame = 2
	}

	private State m_state;

	public static HLPluginController Instance { get; set; }

	private void Start()
	{
		Instance = this;
		UnityEngine.Object.DontDestroyOnLoad(this);
		SetAPITokens();
		InitialiseOnBoot();
		HLEventDispatch.RegisterInterest("InitialGameLoadComplete", this);
	}

	private void Update()
	{
		Store.Update();
	}

	private void InitialiseOnBoot()
	{
		if ((m_state & State.InitialisedBoot) != State.InitialisedBoot)
		{
			m_state |= State.InitialisedBoot;
			Store.Initalise();
			if (SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.Ads))
			{
				HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
			}
			HLEventDispatch.GenerateEvent("HardlightPlugIns_InitialisedOnBoot");
		}
	}

	private void Event_PlayerStateLoadComplete(PlayerState state)
	{
		StartCoroutine(WaitForAgeGateBeforeInitialisingSystem());
	}

	private IEnumerator WaitForAgeGateBeforeInitialisingSystem()
	{
		while (!MonoSingleton<DashLegalPlugin>.Instance.AccessGranted)
		{
			yield return null;
		}
		TrackingEvent.Initialise();
		Ads.Initialise();
	}

	private void InitialiseOnGame()
	{
		if ((m_state & State.InitialisedGame) != State.InitialisedGame)
		{
			m_state |= State.InitialisedGame;
			Store.Start();
			HLEventDispatch.GenerateEvent("HardlightPlugIns_InitialisedOnGame");
		}
	}

	private void SetAPITokens()
	{
	}

	public static string GetExceptionLogFileAsWholeString()
	{
		string path = Application.persistentDataPath + "/exception_log.txt";
		using (TextReader textReader = File.OpenText(path))
		{
			return textReader.ReadToEnd();
		}
	}

	public void ProductStateChanged(string productID)
	{
		HLEventDispatch.GenerateEvent("ProductStateChanged", productID);
	}

	public void PurchasesUpdated(string data)
	{
		HLEventDispatch.GenerateEvent("PurchasesUpdated");
	}

	public void ProvideContent(string Data)
	{
		string[] array = Data.Split('\n');
		string text = array[0];
		int num = int.Parse(array[1]);
		int num2 = int.Parse(array[2]);
		string text2 = array[3];
		string text3 = array[4];
		string text4 = array[5];
		string text5 = array[6];
		string text6 = array[7];
		long num3 = long.Parse(array[8]);
		string text7 = array[9];
		object[] parameters = new object[10]
		{
			text,
			num,
			(ProvideContentSource)num2,
			text2,
			text3,
			text4,
			text5,
			text6,
			num3,
			text7
		};
		HLEventDispatch.GenerateEvent("ProvideContent", parameters);
	}

	public void FileIAPPurchase(string Data)
	{
		string[] array = Data.Split('\n');
		string text = array[0];
		string text2 = array[1];
		string text3 = array[2];
		string text4 = array[3];
		string text5 = array[4];
		object[] parameters = new object[5] { text, text2, text3, text4, text5 };
		HLEventDispatch.GenerateEvent("OnFileIAPPurchase", parameters);
	}

	public void ReceivedRemoteNotification(string Data)
	{
	}

	public void ReceivedLocalNotification(string Data)
	{
		if (string.IsNullOrEmpty(Data))
		{
		}
	}

	public void ReceivedMemoryWarning(string Data)
	{
		GC.Collect();
	}

	public void UserRegisteredNotificationSettings(string Data)
	{
		if ((bool)MonoSingleton<NotificationScheduler>.Instance)
		{
			int num = int.Parse(Data);
			bool positiveResponse = num > 0;
			MonoSingleton<NotificationManager>.Instance.UserRegisteredNotificationSettings(positiveResponse);
		}
	}

	public void StoreTransactionFailed(string Data)
	{
		string[] array = Data.Split('\n');
		string text = array[0];
		int num = int.Parse(array[1]);
		object[] parameters = new object[2]
		{
			text,
			(PaymentErrorCode)num
		};
		HLEventDispatch.GenerateEvent("PaymentFailed", parameters);
	}

	public void StoreRestoreComplete(string Data)
	{
		string[] array = Data.Split('\n');
		int num = int.Parse(array[0]);
		int num2 = int.Parse(array[1]);
		if (num == 1)
		{
			object[] parameters = new object[1] { num2 };
			HLEventDispatch.GenerateEvent("RestorePurchasesComplete", parameters);
		}
		else
		{
			HLEventDispatch.GenerateEvent("RestorePurchasesFailed");
		}
	}

	public void OfferDisplayed(string slotName)
	{
		object[] parameters = new object[1] { slotName };
		HLEventDispatch.GenerateEvent("OfferDisplayed", parameters);
	}

	public void OfferNoContent(string slotName)
	{
		object[] parameters = new object[1] { slotName };
		HLEventDispatch.GenerateEvent("OfferNoContent", parameters);
	}

	public void AdsZoneImpression(string ZoneIDZoneProvider)
	{
	}

	private void OnApplicationPause(bool paused)
	{
		if (!paused)
		{
			ServerDispatch.ForceKeepAlive();
		}
	}

	private void StoreRestorePurchaseComplete(string data)
	{
	}

	private void Event_InitialGameLoadComplete()
	{
		InitialiseOnGame();
	}
}
