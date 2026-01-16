using System;
using Hardlight.Localisation;
using SonicDash.Analytics;
using SonicDash.FTUE;
using UnityEngine;

public class BoomPromoHandler : MonoBehaviour, IPTXPromoHandler
{
	private void Start()
	{
		PTXPromo.Configuration configuration = new PTXPromo.Configuration();
		configuration.AppHandler = this;
		configuration.PersistentDataPath = Application.persistentDataPath;
		HLLanguageState state = HLLanguage.State;
		configuration.LanguageId = state.GetExtension();
		configuration.RouterPropertyName = "boom_router";
		configuration.AppVersion = new System.Version("1.7.14");
		configuration.DevelopmentMode = false;
		configuration.DebugOutput = false;
		PTXPromo.Initialise(configuration);
	}

	public bool CanShowLaunchButton()
	{
		return MonoSingleton<FTUEManager>.Instance.IsEventFTUEComplete();
	}

	public void OnShowLaunchButton(PTXPromoAd ad, int impressionNumber)
	{
		Debug.Log("DashPromoHandler: OnShowLaunchButton: " + ad.Name + " (" + impressionNumber + ")");
	}

	public bool OnFullScreenViewRequestedFromLaunchButton(PTXPromoAd ad)
	{
		Debug.Log("DashPromoHandler: OnFullScreenViewRequestedFromLaunchButton");
		Telemetry.GridLaunchButtonTapped(ad.Name);
		return true;
	}

	public void OnShowFullScreenView(PTXPromoAd ad)
	{
		Debug.Log("DashPromoHandler: OnShowFullScreenView: " + ad.Name);
		Telemetry.GridAdView(ad.Name);
	}

	public void OpenStorePage(PTXPromoAd ad)
	{
		Debug.Log("DashPromoHandler: OpenStorePage: " + ad.Name);
		Telemetry.GridAdTapped(ad.Name);
		Application.OpenURL(ad.StoreURL);
	}

	public void OnCloseFullScreenView()
	{
		Debug.Log("DashPromoHandler: OnCloseFullScreenView");
	}
}
