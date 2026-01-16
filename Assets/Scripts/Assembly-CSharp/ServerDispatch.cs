using System;
using System.Collections;
using System.Collections.Generic;
using CTNetTypes;
using HLPlugin;
using Hardlight;
using Hardlight.Localisation;
using SonicDash;
using SonicDash.AgeRangeLimit;
using SonicDash.UI;
using UnityEngine;

public class ServerDispatch : MonoSingleton<ServerDispatch>
{
	public enum SynchState
	{
		Idle = 0,
		Login = 1,
		LoginPendingAccountChange = 2,
		SyncKeepAliveInProgress = 3,
		SyncPlayerStateInProgress = 4,
		SyncFriendsInProgress = 5,
		InConflict = 6,
		InError = 7,
		InErrorLogin = 8,
		Terminated = 9
	}

	public enum ConnectionState
	{
		Connected = 0,
		NoInternet = 1,
		Connecting = 2,
		ServerBusy = 3,
		WrongVersion = 4
	}

	private class LoginEntry
	{
		public string m_fbID;

		public string m_gcID;
	}

	private HLLiveStrings m_liveStrings;

	[SerializeField]
	private string m_getStateOverrideFile;

	[SerializeField]
	private int[] m_errorTimeouts = new int[4] { 5, 30, 60, 120 };

	[SerializeField]
	private int m_errorFreeReset = 120;

	[SerializeField]
	private int m_serverBusyTimeout = 300;

	[SerializeField]
	private int m_maxTransactionsToSendWIFI = 50;

	[SerializeField]
	private int m_maxTransactionsToSendNonWIFI = 10;

	private bool m_serverBusy;

	private bool m_serverConnectedThisSession;

	private const int TimeToKeepAlive = 40;

	private const int TimeToLoginExpire = 55;

	private const string SaveProperty_SessionsSinceLastLogin = "ServerDispatch_SessionsSinceLastLogin";

	private const string SaveProperty_LastPlayerID = "ServerDispatch_LastUsedPlayerID";

	private const string SaveProperty_LastUsedDeviceID = "ServerDispatch_LastUsedDeviceID";

	private const string SaveProperty_LastUsedFBID = "ServerDispatch_LastUsedFBID";

	private const string SaveProperty_LastUsedGCID = "ServerDispatch_LastUsedGCID";

	private const string SaveProperty_CohortData = "ServerDispatch_CohortData";

	private const string SaveProperty_LastPostPlayerStateHash = "ServerDispatch_LastPostPlayerStateHash";

	private const string SaveProperty_LastPostPlayerStateTranactionCount = "ServerDispatch_LastPostPlayerStateTranactionCount";

	private const string SaveProperty_FriendCode = "ServerDispatch_FriendCode";

	private const string SaveProperty_CustomName = "ServerDispatch_CustomName";

	private const string SaveProperty_PhoneAdUnit = "ServerDispatch_PhoneAdUnit";

	private const string SaveProperty_TabletAdUnit = "ServerDispatch_TabletAdUnit";

	private const string SaveProperty_LiveStrings = "ServerDispatch_LiveStrings";

	private long m_lastPostPlayerStateHash = -1L;

	private int m_lastPostPlayerStateTranactionCount;

	private const float ServerSyncWaitTime = 5f;

	private float m_serverSyncTimer;

	private long m_lastUsedPlayerID = -1L;

	private string m_lastUsedDeviceID = string.Empty;

	private string m_lastUsedFbID = string.Empty;

	private string m_lastUsedGcID = string.Empty;

	private string m_cohortData = string.Empty;

	private ServerDispatchFriends m_friendsDispatch;

	private string m_phoneAdUnit;

	private string m_tabletAdUnit;

	private bool m_forceKeepAlive;

	private long m_localPlayerID = -1L;

	private string m_cachedAuthToken;

	private string m_friendCode;

	private string m_localCustomName;

	private string m_previousCustomName;

	private DateTime m_lastTokenStamp;

	private bool m_triggerRestorePurchases;

	private SynchState m_synchState;

	private SynchState m_asynchRequestError;

	private DateTime m_lastErrorTime = new DateTime(0L);

	private int m_errorIndex;

	private bool m_friendsUpdated;

	private LoginEntry m_pendingLoginRequest;

	private LoginEntry m_processingLoginRequest;

	private LoginEntry m_loggedInAs;

	private bool m_PushTokenSent;

	private bool m_playerStateFetchRequired;

	private bool m_primePromptForFoundAccount;

	private bool m_promptForFoundAccount;

	private bool m_pendingAddFriend;

	private bool m_friendLimitReached;

	private bool m_pendingChangeName;

	private string m_pendingAddFriendCode = string.Empty;

	private UpdateFriendsRequest m_updateFriendsRequest;

	private int m_sessionsSinceLastLogin;

	private int m_gameTimeBeforeThisSession;

	private bool m_debugAutoAcceptClient;

	public string GetStateOverrideFile
	{
		get
		{
			return m_getStateOverrideFile;
		}
	}

	public static ServerDispatchFriends FriendsDispatch
	{
		get
		{
			return MonoSingleton<ServerDispatch>.Instance.m_friendsDispatch;
		}
	}

	public static bool IsOnline { get; private set; }

	public static bool ShouldPromptFacebook { get; set; }

	public static string CohortID
	{
		get
		{
			return MonoSingleton<ServerDispatch>.Instance.m_cohortData;
		}
	}

	public static long LocalPlayerID
	{
		get
		{
			return MonoSingleton<ServerDispatch>.Instance.m_localPlayerID;
		}
	}

	public static long SafeLocalPlayerID
	{
		get
		{
			if (MonoSingleton<ServerDispatch>.Instance == null)
			{
				return -1L;
			}
			if (MonoSingleton<ServerDispatch>.Instance.m_localPlayerID >= 0)
			{
				return MonoSingleton<ServerDispatch>.Instance.m_localPlayerID;
			}
			return MonoSingleton<ServerDispatch>.Instance.m_lastUsedPlayerID;
		}
	}

	public static string FriendCode
	{
		get
		{
			return MonoSingleton<ServerDispatch>.Instance.m_friendCode;
		}
	}

	public static string CustomName
	{
		get
		{
			return MonoSingleton<ServerDispatch>.Instance.m_localCustomName;
		}
	}

	public static int GameTimeBeforeThisSession
	{
		get
		{
			return MonoSingleton<ServerDispatch>.Instance.m_gameTimeBeforeThisSession;
		}
	}

	public static bool IsServerBusy()
	{
		if (MonoSingleton<ServerDispatch>.Instance == null)
		{
			return false;
		}
		return MonoSingleton<ServerDispatch>.Instance.m_serverBusy;
	}

	public static bool IsServerOnline()
	{
		if (MonoSingleton<ServerDispatch>.Instance == null)
		{
			return false;
		}
		if (!IsOnline)
		{
			return false;
		}
		if (MonoSingleton<ServerDispatch>.Instance.m_synchState == SynchState.InError || MonoSingleton<ServerDispatch>.Instance.m_synchState == SynchState.InErrorLogin)
		{
			return false;
		}
		return true;
	}

	public void TriggerRestorePurchases()
	{
		m_triggerRestorePurchases = true;
	}

	public static ConnectionState GetConnectionState()
	{
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			return ConnectionState.NoInternet;
		}
		if (MonoSingleton<ServerDispatch>.Instance != null)
		{
			if (MonoSingleton<ServerDispatch>.Instance.m_synchState == SynchState.InError || MonoSingleton<ServerDispatch>.Instance.m_synchState == SynchState.InErrorLogin)
			{
				if (MonoSingleton<ServerDispatch>.Instance.m_serverBusy)
				{
					return ConnectionState.ServerBusy;
				}
				return ConnectionState.Connecting;
			}
			if (!MonoSingleton<ServerDispatch>.Instance.m_serverConnectedThisSession)
			{
				return ConnectionState.Connecting;
			}
			if (MonoSingleton<ServerDispatch>.Instance.m_synchState == SynchState.Terminated)
			{
				return ConnectionState.WrongVersion;
			}
		}
		return ConnectionState.Connected;
	}

	public static bool EnsureConnectionNotifyUser(DialogGeneralInformation.DialogOperation confirmationCallback)
	{
		ConnectionState connectionState = GetConnectionState();
		if (connectionState == ConnectionState.Connected)
		{
			return true;
		}
		if (MonoSingleton<GameFlow>.Instance != null && !MonoSingleton<GameFlow>.Instance.RunInProgress)
		{
			DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
			if (confirmationCallback != null)
			{
				displayProperties.m_confirmationCallback = confirmationCallback;
			}
			displayProperties.m_titleID = LanguageStringIdentifier.NO_INTERNET_TITLE;
			displayProperties.m_informationLabelID = LanguageStringIdentifier.NO_INTERNET_BODY;
			displayProperties.m_confirmationLabelID = LanguageStringIdentifier.None;
			displayProperties.m_negativeButtonLabelID = LanguageStringIdentifier.ACTION_OK;
			displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
			displayProperties.m_negativeButtonEnabled = false;
			displayProperties.m_closeButtonEnabled = false;
			switch (connectionState)
			{
			case ConnectionState.NoInternet:
				displayProperties.m_titleID = LanguageStringIdentifier.NO_INTERNET_TITLE;
				break;
			case ConnectionState.Connecting:
				displayProperties.m_titleID = LanguageStringIdentifier.NO_SERVER_TITLE;
				break;
			case ConnectionState.ServerBusy:
				displayProperties.m_titleID = LanguageStringIdentifier.SERVER_BUSY_TITLE;
				break;
			}
			DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties, true);
		}
		return false;
	}

	public static bool IsServerContactable()
	{
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			return false;
		}
		if (MonoSingleton<ServerDispatch>.Instance == null)
		{
			return true;
		}
		if (MonoSingleton<ServerDispatch>.Instance.m_synchState == SynchState.InError || MonoSingleton<ServerDispatch>.Instance.m_synchState == SynchState.InErrorLogin)
		{
			return false;
		}
		return true;
	}

	public SynchState GetSynchState()
	{
		return m_synchState;
	}

	public static string GetDebugStatusString()
	{
		if (MonoSingleton<ServerDispatch>.Instance != null)
		{
			string text = MonoSingleton<ServerDispatch>.Instance.GetSynchState().ToString();
			if (MonoSingleton<ServerDispatch>.Instance.GetSynchState() == SynchState.InError || MonoSingleton<ServerDispatch>.Instance.GetSynchState() == SynchState.InErrorLogin)
			{
				int errorTimeout = MonoSingleton<ServerDispatch>.Instance.GetErrorTimeout();
				int num = (int)(DateTime.Now - MonoSingleton<ServerDispatch>.Instance.m_lastErrorTime).TotalSeconds;
				text += errorTimeout - num;
			}
			return string.Format("{0} - pid:{1} T:{2}", text, MonoSingleton<ServerDispatch>.Instance.m_localPlayerID.ToString(), MonoSingleton<PlayerStateManager>.Instance.PlayerStateDataTransactions.Length.ToString());
		}
		return "Server Dispatch Not Loaded";
	}

	public static void ForceKeepAlive()
	{
		if (MonoSingleton<ServerDispatch>.Instance != null)
		{
			MonoSingleton<ServerDispatch>.Instance.m_forceKeepAlive = true;
		}
	}

	protected override void Awake()
	{
		CTNet.InitLogJSON();
		HLEventDispatch.RegisterInterest("InitialGameLoadComplete", this);
		HLEventDispatch.RegisterInterest("OnSocialLoginComplete", this);
		HLEventDispatch.RegisterInterest("OnSocialLogoutSuccess", this);
		HLEventDispatch.RegisterInterest("OnSocialGetFriends", this);
		HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
		HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
		m_friendsDispatch = new ServerDispatchFriends();
		m_pendingLoginRequest = null;
		m_processingLoginRequest = null;
		IsOnline = false;
		m_errorIndex = 0;
		m_sessionsSinceLastLogin = 1;
		m_friendsUpdated = false;
		m_serverSyncTimer = 0f;
		m_tabletAdUnit = "2b1667807751405fba82d19e76102532";
		m_phoneAdUnit = "6f02c3a4d737441a96f7fe34f59dee02";
		base.Awake();
	}

	public void DebugAutoSelectDeviceInConflict()
	{
		m_debugAutoAcceptClient = true;
	}

	public static void SesstionTimeStart()
	{
	}

	public static void RegisterSession()
	{
		if (MonoSingleton<ServerDispatch>.Instance != null)
		{
			SesstionTimeStart();
			MonoSingleton<ServerDispatch>.Instance.m_sessionsSinceLastLogin++;
		}
	}

	private bool CheckDuplicateLoginRequest(LoginEntry entry)
	{
		if (m_processingLoginRequest != null)
		{
			if (entry.m_fbID != m_processingLoginRequest.m_fbID)
			{
				return false;
			}
			if (entry.m_gcID != m_processingLoginRequest.m_gcID)
			{
				return false;
			}
			return true;
		}
		if (m_loggedInAs != null)
		{
			if (entry.m_fbID != m_loggedInAs.m_fbID)
			{
				return false;
			}
			if (entry.m_gcID != m_loggedInAs.m_gcID)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private int GetErrorTimeout()
	{
		if (m_serverBusy)
		{
			return m_serverBusyTimeout;
		}
		int num = Math.Min(m_errorIndex, m_errorTimeouts.Length - 1);
		return m_errorTimeouts[num];
	}

	private void HandleServerErrorState(int status)
	{
		int num = (int)(DateTime.Now - m_lastErrorTime).TotalSeconds;
		m_errorIndex = ((num <= m_errorFreeReset) ? (m_errorIndex + 1) : 0);
		m_lastErrorTime = DateTime.Now;
		CTNet.LogJSON("Error: ", status.ToString());
		if (m_synchState == SynchState.Login)
		{
			OnSBLoggedIn(null, false);
			if (status == 3)
			{
				SetSynchState(SynchState.Terminated);
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.update_game);
			}
			else
			{
				SetSynchState(SynchState.InErrorLogin);
			}
		}
		else if (m_synchState == SynchState.LoginPendingAccountChange)
		{
			SetSynchState(SynchState.InErrorLogin);
		}
		else if (status == 536871313)
		{
			SetSynchState(SynchState.InErrorLogin);
		}
		else if (m_synchState == SynchState.Login)
		{
			SetSynchState(SynchState.InErrorLogin);
		}
		else
		{
			SetSynchState(SynchState.InError);
		}
	}

	private void RequestSocialFriends()
	{
		if (SLPluginSocial.LocalLoggedIn(SLSocialNetworkType.Facebook))
		{
			SLPluginSocial.RequestFriendsList(SLSocialNetworkType.Facebook);
		}
		if (SLPluginSocial.LocalLoggedIn(SLSocialNetworkType.GameCenter))
		{
			SLPluginSocial.RequestFriendsList(SLSocialNetworkType.GameCenter);
		}
	}

	public void RequestLogin()
	{
		string id = SLPluginSocial.LocalUser(SLSocialNetworkType.Facebook).id;
		string id2 = SLPluginSocial.LocalUser(SLSocialNetworkType.GameCenter).id;
		LoginEntry loginEntry = new LoginEntry();
		loginEntry.m_fbID = ((!string.IsNullOrEmpty(id)) ? id : m_lastUsedFbID);
		loginEntry.m_gcID = ((!string.IsNullOrEmpty(id2)) ? id2 : m_lastUsedGcID);
		if (!CheckDuplicateLoginRequest(loginEntry))
		{
			m_pendingLoginRequest = loginEntry;
		}
	}

	public static string GetPlatform()
	{
		return "android";
	}

	private void DoLoginProcess()
	{
		HLEventDispatch.GenerateEvent("CTNETLoginStarted");
		LoginRequest loginRequest = new LoginRequest();
		loginRequest.Hshake = 0L;
		loginRequest.DeviceId = Utils.GetDeviceId();
		loginRequest.DeviceIdBackup = Utils.GetDeviceIdBackup();
		loginRequest.FacebookId = m_processingLoginRequest.m_fbID;
		loginRequest.GamecenterId = m_processingLoginRequest.m_gcID;
		loginRequest.OldDeviceId = ((!string.IsNullOrEmpty(m_lastUsedDeviceID)) ? m_lastUsedDeviceID : loginRequest.DeviceId);
		loginRequest.OldFacebookId = m_lastUsedFbID;
		loginRequest.OldGamecenterId = m_lastUsedGcID;
		loginRequest.OldPlayerId = m_lastUsedPlayerID;
		loginRequest.Version = 23;
		loginRequest.SessionsSince = m_sessionsSinceLastLogin;
		loginRequest.Platform = GetPlatform();
		loginRequest.Locale = Utils.GetDeviceLocale();
		loginRequest.DeviceOS = Utils.GetDeviceOS();
		loginRequest.ClientVersion = "1.7.14";
		loginRequest.ClientBuild = "1811822973";
		loginRequest.ClientCode = Utils.GetClientCode();
		string text = string.Format("Log in request sent with current device ID : {0}, current fb: {1}, current gc: {2}. It also sent the last logged in device: {3}, fb: {4}, and gc: {5}", loginRequest.DeviceId, loginRequest.FacebookId, loginRequest.GamecenterId, loginRequest.OldDeviceId, loginRequest.OldFacebookId, loginRequest.OldGamecenterId);
		StartCoroutine(CTNetLogin.send(loginRequest, LoginCallback));
	}

	private bool SetLoginPlayerData(long playerID, string authenticationToken, string friendCode, string customName)
	{
		bool result = false;
		if (m_cachedAuthToken != null)
		{
			if (m_localPlayerID != playerID)
			{
				m_localPlayerID = playerID;
				m_cachedAuthToken = authenticationToken;
				m_friendCode = friendCode;
				m_localCustomName = customName;
				m_previousCustomName = customName;
				result = true;
				m_friendsUpdated = false;
			}
		}
		else
		{
			m_localPlayerID = playerID;
			m_cachedAuthToken = authenticationToken;
			m_friendCode = friendCode;
			m_localCustomName = customName;
			m_previousCustomName = customName;
			if (m_lastUsedPlayerID != m_localPlayerID)
			{
				result = true;
			}
		}
		return result;
	}

	private void LoginCallback(int status, object value)
	{
		bool flag = false;
		if (status == 0)
		{
			UpdateTokenStamp();
			m_serverConnectedThisSession = true;
			m_serverBusy = false;
			m_sessionsSinceLastLogin = 0;
			m_loggedInAs = m_processingLoginRequest;
			m_processingLoginRequest = null;
			LoginResponse loginResponse = value as LoginResponse;
			CTNet.UseClientCompression = loginResponse.UseClientCompression;
			MonoSingleton<ServerDispatchMessages>.Instance.OnLogin(loginResponse);
			MonoSingleton<ServerDispatchEvents>.Instance.OnLogin(loginResponse);
			ServerURLs.ABTestServer = loginResponse.UrlAB;
			ServerURLs.BundleAddress = loginResponse.UrlBundle;
			ShouldPromptFacebook = loginResponse.AccountOptionsCount > 1;
			flag = SetLoginPlayerData(loginResponse.PlayerId, loginResponse.AuthenticationToken, loginResponse.FriendCode, loginResponse.PlayerName);
			if (SLPluginSocial.LocalLoggedIn(SLSocialNetworkType.Facebook))
			{
				SLPluginSocial.RequestFriendsList(SLSocialNetworkType.Facebook);
			}
			if (SLPluginSocial.LocalLoggedIn(SLSocialNetworkType.GameCenter))
			{
				SLPluginSocial.RequestFriendsList(SLSocialNetworkType.GameCenter);
			}
			if (flag)
			{
				bool flag2 = loginResponse.PlayerStateVersion == 0;
				if (m_lastUsedPlayerID == -1)
				{
					m_playerStateFetchRequired = !flag2;
					m_primePromptForFoundAccount = !flag2;
					OnSBLoggedIn(loginResponse, true);
				}
				else
				{
					StartCoroutine(HandlePendingAccountChange(flag2));
				}
			}
			else
			{
				if (loginResponse.PlayerStateVersion != MonoSingleton<PlayerStateManager>.Instance.GetInitialStateVersion())
				{
					if (MonoSingleton<PlayerStateManager>.Instance.HasTransactionsPending)
					{
						if (loginResponse.PlayerStateMarker == m_lastPostPlayerStateHash && m_lastPostPlayerStateTranactionCount > 0)
						{
							MonoSingleton<PlayerStateManager>.Instance.OnSeverTransactionUploadComplete(m_lastPostPlayerStateTranactionCount, loginResponse.PlayerStateVersion);
						}
					}
					else
					{
						m_playerStateFetchRequired = true;
					}
				}
				OnSBLoggedIn(loginResponse, true);
			}
			HLTime.UpdateTimeFromTrustedSource(loginResponse.ServerTime, true);
			m_cohortData = loginResponse.CohortData;
			StartCoroutine(ABFileUpdater.RequestFileFromServer(loginResponse.UrlAB, m_cohortData));
			if (loginResponse.Mopub != null && (m_phoneAdUnit != loginResponse.Mopub.Phone || m_tabletAdUnit != loginResponse.Mopub.Tablet))
			{
				m_phoneAdUnit = loginResponse.Mopub.Phone;
				m_tabletAdUnit = loginResponse.Mopub.Tablet;
				if (m_phoneAdUnit == string.Empty && m_tabletAdUnit == string.Empty)
				{
					Ads.IsPlayerPurchaseMade = true;
				}
			}
			string text = string.Empty;
			if (m_liveStrings != null)
			{
				text = m_liveStrings.Hash;
			}
			if (loginResponse.LiveStringsHash != text)
			{
				if (loginResponse.LiveStringsHash == string.Empty)
				{
					m_liveStrings = null;
					HLLanguage.Strings.SetLiveStrings(null);
				}
				else
				{
					FetchLiveStrings();
				}
			}
		}
		else
		{
			if (status == 9)
			{
				m_serverBusy = true;
			}
			else
			{
				m_serverBusy = false;
			}
			HLTime.UpdateTimeFromTrustedSource(0L, false);
			ShouldPromptFacebook = false;
			HandleServerErrorState(status);
		}
		StartCoroutine(SendLoginTrackEventWhenPossible());
	}

	private IEnumerator SendLoginTrackEventWhenPossible()
	{
		while (!TrackingEvent.Inited)
		{
			yield return null;
		}
		TrackingEvent.Send("af_login", new Dictionary<string, string>
		{
			{
				"deviceID",
				Utils.GetDeviceId().ToLowerInvariant()
			},
			{
				"deviceOS",
				Utils.GetDeviceOS().ToLowerInvariant()
			},
			{
				"countryID",
				Utils.GetDeviceLocale().ToLowerInvariant()
			},
			{ "gameVersion", "1.7.14" },
			{
				"playerID",
				SafeLocalPlayerID.ToString()
			},
			{
				"playerAge",
				PlayerState.Instance.PlayersAge.ToString()
			},
			{
				"playerAgeRange",
				MonoSingleton<AgeLimitManager>.Instance.AgeRangeLabel
			}
		});
	}

	private IEnumerator HandlePendingAccountChange(bool newAccount)
	{
		SetSynchState(SynchState.LoginPendingAccountChange);
		GetPlayerStateResponse response = null;
		if (!newAccount)
		{
			yield return StartCoroutine(SBNetGetPlayerState.send(null, delegate(int status, GetPlayerStateResponse value)
			{
				if (status == 0)
				{
					response = value;
				}
			}));
			while (!CanShowDialog())
			{
				yield return null;
			}
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.account_changed);
			OnSBLoggedIn(null, true);
			PlayerStateDictionary downloadedDictionary = PlayerStateDictionary.FromPlayerStateDataDictionary(response.CurrentPlayerState);
			MonoSingleton<PlayerStateManager>.Instance.OnDownloadedNewState(downloadedDictionary, response.StateVersion);
		}
		else
		{
			while (!CanShowDialog())
			{
				yield return null;
			}
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.account_changed);
			OnSBLoggedIn(null, true);
			MonoSingleton<PlayerStateManager>.Instance.ResetPlayerState();
		}
	}

	private void OnSBLoggedIn(LoginResponse loginResponse, bool success)
	{
		IsOnline = success;
		HLEventDispatch.GenerateEvent("CTNETLoginComplete", IsOnline);
		if (success)
		{
			if (loginResponse != null)
			{
				m_cohortData = loginResponse.CohortData;
			}
			m_lastUsedPlayerID = m_localPlayerID;
			SetSynchState(SynchState.Idle);
			m_PushTokenSent = false;
			SendPushToken();
			LoginEntry loggedInAs = m_loggedInAs;
			m_lastUsedDeviceID = Utils.GetDeviceId();
			m_lastUsedFbID = ((loggedInAs != null) ? loggedInAs.m_fbID : m_lastUsedFbID);
			m_lastUsedGcID = ((loggedInAs != null) ? loggedInAs.m_gcID : m_lastUsedGcID);
			m_serverSyncTimer = 5f;
			m_triggerRestorePurchases = false;
		}
	}

	private long GenerateUniqueID()
	{
		string text = string.Format("{0}{1}", CTNet.AuthenticationToken.ToString(), DateTime.UtcNow.ToBinary().ToString());
		return text.GetHashCode();
	}

	private bool DoPostPlayerState()
	{
		if (MonoSingleton<PlayerStateManager>.Instance.HasTransactionsPending)
		{
			SetSynchState(SynchState.SyncPlayerStateInProgress);
			int maxTransactions = ((Application.internetReachability != NetworkReachability.ReachableViaLocalAreaNetwork) ? m_maxTransactionsToSendNonWIFI : m_maxTransactionsToSendWIFI);
			PostPlayerStateRequest postPlayerStateRequest = new PostPlayerStateRequest();
			postPlayerStateRequest.RequestMarker = GenerateUniqueID();
			postPlayerStateRequest.LastFetchedMessageId = ServerDispatchMessages.LastFetchedMessageId;
			postPlayerStateRequest.TransactionList = MonoSingleton<PlayerStateManager>.Instance.GetPlayerStateDataTransactions(maxTransactions);
			postPlayerStateRequest.BaseStateVersion = MonoSingleton<PlayerStateManager>.Instance.GetInitialStateVersion();
			m_lastPostPlayerStateHash = postPlayerStateRequest.RequestMarker;
			m_lastPostPlayerStateTranactionCount = postPlayerStateRequest.TransactionList.Length;
			HLPropertyStore.Save();
			StartCoroutine(SBNetPostPlayerState.send(postPlayerStateRequest, PostPlayerStateCallback));
			return true;
		}
		return false;
	}

	private void PostPlayerStateCallback(int status, PostPlayerStateResponse response, PostPlayerStateRequest originalRequest)
	{
		switch (status)
		{
		case 4:
		{
			m_lastPostPlayerStateHash = -1L;
			m_lastPostPlayerStateTranactionCount = 0;
			SetSynchState(SynchState.InConflict);
			PlayerStateDictionary conflictDictionary = PlayerStateDictionary.FromPlayerStateDataDictionary(response.CurrentPlayerState);
			MonoSingleton<PlayerStateManager>.Instance.OnConflict(conflictDictionary, response.StateVersion);
			break;
		}
		case 0:
			m_lastPostPlayerStateHash = -1L;
			m_lastPostPlayerStateTranactionCount = 0;
			MonoSingleton<PlayerStateManager>.Instance.OnSeverTransactionUploadComplete(originalRequest.TransactionList.Length, response.StateVersion);
			SetSynchState(SynchState.Idle);
			if (response.NewMessage)
			{
				ServerDispatchMessages.RefreshMessageInbox();
			}
			if (response.Events != null)
			{
				MonoSingleton<ServerDispatchEvents>.Instance.EventsDataFetch(response.Events);
			}
			break;
		default:
			HandleServerErrorState(status);
			break;
		}
		m_serverSyncTimer = 0f;
	}

	private bool DoGetPlayerState()
	{
		SetSynchState(SynchState.SyncPlayerStateInProgress);
		StartCoroutine(SBNetGetPlayerState.send(null, GetPlayerStateCallback));
		return true;
	}

	private void GetPlayerStateCallback(int status, GetPlayerStateResponse response)
	{
		m_playerStateFetchRequired = false;
		if (status == 0)
		{
			if (MonoSingleton<PlayerStateManager>.Instance.GetInitialStateVersion() != response.StateVersion)
			{
				if (MonoSingleton<PlayerStateManager>.Instance.HasTransactionsPending)
				{
					SetSynchState(SynchState.InConflict);
					PlayerStateDictionary conflictDictionary = PlayerStateDictionary.FromPlayerStateDataDictionary(response.CurrentPlayerState);
					MonoSingleton<PlayerStateManager>.Instance.OnConflict(conflictDictionary, response.StateVersion);
				}
				else
				{
					SetSynchState(SynchState.Idle);
					PlayerStateDictionary newPlayerState = PlayerStateDictionary.FromPlayerStateDataDictionary(response.CurrentPlayerState);
					MonoSingleton<PlayerStateManager>.Instance.OnDownloadedNewState(newPlayerState, response.StateVersion);
					m_promptForFoundAccount = m_primePromptForFoundAccount;
				}
			}
			else
			{
				SetSynchState(SynchState.Idle);
			}
		}
		else
		{
			HandleServerErrorState(status);
		}
		m_primePromptForFoundAccount = false;
		m_serverSyncTimer = 0f;
	}

	private void SendPushToken()
	{
		if (IsServerOnline() && !m_PushTokenSent && NotificationManager.IsDevicePushNotificationTokenAvailable())
		{
			string devicePushNotificationToken = NotificationManager.GetDevicePushNotificationToken();
			DoPostPNSToken(devicePushNotificationToken);
			m_PushTokenSent = true;
		}
	}

	public void RequestResendPushToken()
	{
		m_PushTokenSent = false;
	}

	private void Logout()
	{
		CTNet.AuthenticationToken = null;
	}

	private void DoKeepAlive()
	{
		m_forceKeepAlive = false;
		SetSynchState(SynchState.SyncKeepAliveInProgress);
		KeepAliveRequest keepAliveRequest = new KeepAliveRequest();
		keepAliveRequest.SessionsSince = m_sessionsSinceLastLogin;
		keepAliveRequest.CheckForEventRewards = false;
		StartCoroutine(CTNetKeepAlive.send(keepAliveRequest, KeepAliveCallback));
	}

	public void KeepAliveCallback(int status, object value)
	{
		if (status == 0)
		{
			KeepAliveResponse keepAliveResponse = value as KeepAliveResponse;
			m_sessionsSinceLastLogin = 0;
			HLTime.UpdateTimeFromTrustedSource(keepAliveResponse.ServerTime, true);
			m_cachedAuthToken = keepAliveResponse.AuthenticationToken;
			MonoSingleton<ServerDispatchMessages>.Instance.OnKeepAlive(keepAliveResponse);
			MonoSingleton<ServerDispatchEvents>.Instance.OnKeepAlive(keepAliveResponse);
			UpdateTokenStamp();
			SetSynchState(SynchState.Idle);
		}
		else
		{
			HandleServerErrorState(status);
		}
	}

	private void UpdateFriends(List<SLSocialUser> friends)
	{
		if (!m_friendsUpdated)
		{
			m_friendsUpdated = true;
			m_friendsDispatch.UpdateFriends(friends);
			UpdateFriendsRequest updateFriendsRequest = new UpdateFriendsRequest();
			updateFriendsRequest.SocialFriends = new FriendEntry[friends.Count];
			for (int i = 0; i < friends.Count; i++)
			{
				FriendEntry friendEntry = new FriendEntry();
				friendEntry.Type = ((friends[i].network != SLSocialNetworkType.Facebook) ? 1 : 0);
				friendEntry.FriendId = friends[i].id;
				updateFriendsRequest.SocialFriends[i] = friendEntry;
			}
			m_updateFriendsRequest = updateFriendsRequest;
		}
	}

	private void DoUpdateFriends()
	{
		SetSynchState(SynchState.SyncFriendsInProgress);
		StartCoroutine(CTNetUpdateFriends.send(m_updateFriendsRequest, UpdateFriendsCallback));
		m_updateFriendsRequest = null;
	}

	private void UpdateFriendsCallback(int status, object value)
	{
		if (status == 0)
		{
			UpdateFriendsResponse updateFriendsResponse = value as UpdateFriendsResponse;
			m_friendsDispatch.PopulateActiveInactiveFriendsList(updateFriendsResponse.ActiveFriends);
			SetSynchState(SynchState.Idle);
		}
		else
		{
			HandleServerErrorState(status);
		}
	}

	private void UpdateTokenStamp()
	{
		m_lastTokenStamp = DateTime.UtcNow;
	}

	private bool NeedsNewToken()
	{
		return (DateTime.UtcNow - m_lastTokenStamp).TotalMinutes > 40.0 || m_forceKeepAlive;
	}

	public void Update()
	{
		switch (m_synchState)
		{
		case SynchState.Idle:
			UpdateIdle();
			break;
		case SynchState.InError:
		case SynchState.InErrorLogin:
			UpdateInError();
			break;
		case SynchState.InConflict:
			UpdateInConflict();
			break;
		}
	}

	private void UpdateIdle()
	{
		if (MonoSingleton<GameFlow>.Instance != null && MonoSingleton<GameFlow>.Instance.RunInProgress)
		{
			return;
		}
		if (m_pendingLoginRequest != null)
		{
			m_processingLoginRequest = m_pendingLoginRequest;
			m_pendingLoginRequest = null;
			SetSynchState(SynchState.Login);
			DoLoginProcess();
		}
		else if (IsServerOnline())
		{
			if (m_promptForFoundAccount && CanShowDialog())
			{
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.account_found);
				m_promptForFoundAccount = false;
			}
			if (m_asynchRequestError != SynchState.Idle)
			{
				SetSynchState(m_asynchRequestError);
				m_asynchRequestError = SynchState.Idle;
				return;
			}
			if (NeedsNewToken())
			{
				if ((DateTime.UtcNow - m_lastTokenStamp).TotalMinutes > 55.0)
				{
					m_loggedInAs = null;
					m_processingLoginRequest = null;
					RequestLogin();
				}
				else
				{
					DoKeepAlive();
				}
			}
			else if (m_serverSyncTimer >= 5f)
			{
				SendPushToken();
				if (MonoSingleton<FriendRequestManager>.Instance != null && MonoSingleton<FriendRequestManager>.Instance.NumPendingRequests > 0 && IsAddFriendAvailable())
				{
					RequestAddCustomFriend(MonoSingleton<FriendRequestManager>.Instance.GetFirstPendingRequestCode());
				}
				if (!UpdateSyncPlayerState())
				{
					if (m_updateFriendsRequest != null)
					{
						DoUpdateFriends();
					}
					if (!m_triggerRestorePurchases)
					{
						m_triggerRestorePurchases = true;
						MonoSingleton<Vendor>.Instance.RestorePurchases();
					}
				}
			}
		}
		m_serverSyncTimer += TimeDelta.Independent;
	}

	private bool UpdateSyncPlayerState()
	{
		if (m_playerStateFetchRequired)
		{
			return DoGetPlayerState();
		}
		return DoPostPlayerState();
	}

	private void UpdateInError()
	{
		int errorTimeout = GetErrorTimeout();
		int num = (int)(DateTime.Now - m_lastErrorTime).TotalSeconds;
		if (num >= errorTimeout)
		{
			m_loggedInAs = null;
			m_processingLoginRequest = null;
			RequestLogin();
			SetSynchState(SynchState.Idle);
		}
	}

	private void UpdateInConflict()
	{
		if (m_debugAutoAcceptClient)
		{
			MonoSingleton<PlayerStateManager>.Instance.ResolveConflictAcceptLocalVersion();
			m_debugAutoAcceptClient = false;
			m_serverSyncTimer = 5f;
		}
		else if (CanShowDialog() && !MonoSingleton<PlayerStateManager>.Instance.AutoResolveConflict())
		{
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.cloud_conflict);
		}
		if (!MonoSingleton<PlayerStateManager>.Instance.IsInConflict)
		{
			SetSynchState(SynchState.Idle);
		}
	}

	private void SetSynchState(SynchState state)
	{
		m_synchState = state;
		CTNet.LogJSON("Synch State:", state.ToString());
	}

	private bool CanShowDialog()
	{
		if (MonoSingleton<GameFlow>.Instance == null || MonoSingleton<GameFlow>.Instance.RunIniting || MonoSingleton<GameFlow>.Instance.RunInProgress)
		{
			return false;
		}
		if (DialogSystem.Instance.CurrentPage != null)
		{
			return false;
		}
		if (MenuSystem.Instance.CurrentPage == null)
		{
			return false;
		}
		if (MenuSystem.Instance.CurrentPage.Identifier != "landing" && MenuSystem.Instance.CurrentPage.Identifier != "splash")
		{
			return false;
		}
		if (MenuSystem.Instance.CurrentState != PageStackSystem<MenuPage>.State.Open)
		{
			return false;
		}
		return true;
	}

	private void Event_InitialGameLoadComplete()
	{
		RequestLogin();
		SLPluginSocial.InitialAutoLogin();
	}

	private void Event_OnSocialLogoutSuccess(SLSocialUser user)
	{
		m_friendsDispatch.OnSocialLogout();
	}

	private void Event_OnSocialLoginComplete()
	{
		m_friendsUpdated = false;
		if (SLPluginSocial.LocalLoggedIn(SLSocialNetworkType.Facebook))
		{
			SLPluginSocial.RequestFriendsList(SLSocialNetworkType.Facebook);
		}
		if (SLPluginSocial.LocalLoggedIn(SLSocialNetworkType.GameCenter))
		{
			SLPluginSocial.RequestFriendsList(SLSocialNetworkType.GameCenter);
		}
		if (SLPluginSocial.IsFriendsComplete())
		{
			UpdateFriends(SLPluginSocial.Friends());
		}
		RequestLogin();
	}

	private void Event_OnSocialGetFriends(List<SLSocialUser> friends)
	{
		if (SLPluginSocial.IsFriendsComplete())
		{
			UpdateFriends(friends);
		}
	}

	private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
	{
		propertyList.AddProperty("ServerDispatch_LastUsedPlayerID", m_lastUsedPlayerID);
		propertyList.AddProperty("ServerDispatch_LastUsedDeviceID", m_lastUsedDeviceID);
		propertyList.AddProperty("ServerDispatch_LastUsedFBID", m_lastUsedFbID);
		propertyList.AddProperty("ServerDispatch_LastUsedGCID", m_lastUsedGcID);
		propertyList.AddProperty("ServerDispatch_CohortData", m_cohortData);
		propertyList.AddProperty("ServerDispatch_SessionsSinceLastLogin", m_sessionsSinceLastLogin);
		propertyList.AddProperty("ServerDispatch_LastPostPlayerStateHash", m_lastPostPlayerStateHash);
		propertyList.AddProperty("ServerDispatch_LastPostPlayerStateTranactionCount", m_lastPostPlayerStateTranactionCount);
		if (!string.IsNullOrEmpty(m_friendCode))
		{
			propertyList.AddProperty("ServerDispatch_FriendCode", m_friendCode);
		}
		if (!string.IsNullOrEmpty(m_localCustomName))
		{
			propertyList.AddProperty("ServerDispatch_CustomName", m_localCustomName);
		}
		propertyList.AddProperty("ServerDispatch_PhoneAdUnit", m_phoneAdUnit);
		propertyList.AddProperty("ServerDispatch_TabletAdUnit", m_tabletAdUnit);
		if (m_liveStrings != null)
		{
			propertyList.AddProperty("ServerDispatch_LiveStrings", m_liveStrings.SaveToSaveData());
		}
	}

	private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
	{
		if (GetSynchState() == SynchState.LoginPendingAccountChange)
		{
			return;
		}
		if (propertyList.PropertyValid("ServerDispatch_SessionsSinceLastLogin"))
		{
			m_sessionsSinceLastLogin = propertyList.AsInt("ServerDispatch_SessionsSinceLastLogin");
			m_sessionsSinceLastLogin++;
		}
		if (propertyList.PropertyValid("ServerDispatch_LastUsedPlayerID"))
		{
			m_lastUsedPlayerID = propertyList.AsLong("ServerDispatch_LastUsedPlayerID");
		}
		if (propertyList.PropertyValid("ServerDispatch_LastUsedDeviceID"))
		{
			m_lastUsedDeviceID = propertyList.AsString("ServerDispatch_LastUsedDeviceID");
		}
		if (propertyList.PropertyValid("ServerDispatch_LastUsedFBID"))
		{
			m_lastUsedFbID = propertyList.AsString("ServerDispatch_LastUsedFBID");
		}
		if (propertyList.PropertyValid("ServerDispatch_LastUsedGCID"))
		{
			m_lastUsedGcID = propertyList.AsString("ServerDispatch_LastUsedGCID");
		}
		if (propertyList.PropertyValid("ServerDispatch_CohortData"))
		{
			m_cohortData = propertyList.AsString("ServerDispatch_CohortData");
		}
		if (propertyList.PropertyValid("ServerDispatch_LastPostPlayerStateHash"))
		{
			m_lastPostPlayerStateHash = propertyList.AsInt("ServerDispatch_LastPostPlayerStateHash");
		}
		if (propertyList.PropertyValid("ServerDispatch_LastPostPlayerStateTranactionCount"))
		{
			m_lastPostPlayerStateTranactionCount = propertyList.AsInt("ServerDispatch_LastPostPlayerStateTranactionCount");
		}
		if (propertyList.PropertyValid("ServerDispatch_FriendCode"))
		{
			m_friendCode = propertyList.AsString("ServerDispatch_FriendCode");
		}
		if (propertyList.PropertyValid("ServerDispatch_CustomName"))
		{
			m_localCustomName = propertyList.AsString("ServerDispatch_CustomName");
			m_previousCustomName = m_localCustomName;
		}
		if (propertyList.PropertyValid("ServerDispatch_PhoneAdUnit"))
		{
			m_phoneAdUnit = propertyList.AsString("ServerDispatch_PhoneAdUnit");
		}
		if (propertyList.PropertyValid("ServerDispatch_TabletAdUnit"))
		{
			m_tabletAdUnit = propertyList.AsString("ServerDispatch_TabletAdUnit");
		}
		if (m_phoneAdUnit == string.Empty && m_tabletAdUnit == string.Empty)
		{
			Ads.IsPlayerPurchaseMade = true;
		}
		m_liveStrings = null;
		if (propertyList.PropertyValid("ServerDispatch_LiveStrings"))
		{
			string jsonData = propertyList.AsString("ServerDispatch_LiveStrings");
			m_liveStrings = new HLLiveStrings();
			m_liveStrings.LoadFromSaveData(jsonData);
			if (!m_liveStrings.IsValid())
			{
				m_liveStrings = null;
			}
		}
		HLLanguage.Strings.SetLiveStrings(m_liveStrings);
	}

	public bool RequestAddCustomFriend(string friendCode)
	{
		if (IsOnline)
		{
			CustomFriendRequest customFriendRequest = new CustomFriendRequest();
			customFriendRequest.FriendCode = friendCode;
			customFriendRequest.Action = 1;
			m_pendingAddFriend = true;
			m_pendingAddFriendCode = friendCode;
			MonoSingleton<ServerDispatch>.Instance.StartCoroutine(CTNetPostCustomFriend.send(customFriendRequest, MonoSingleton<ServerDispatch>.Instance.AddCustomFriendCallback));
			MonoSingleton<FriendRequestManager>.Instance.ChangeRequestStatus(friendCode, FriendRequestManager.RequestStatus.Sent);
			return true;
		}
		return false;
	}

	private void AddCustomFriendCallback(int status, object value)
	{
		m_pendingAddFriend = false;
		if (status == 0)
		{
			CustomFriendResponse customFriendResponse = value as CustomFriendResponse;
			HLEventDispatch.GenerateEvent("AddCustomFriendResponse", customFriendResponse, m_pendingAddFriendCode);
			if (customFriendResponse.Result == 3)
			{
				m_friendLimitReached = true;
			}
			if (customFriendResponse.ActiveFriends != null)
			{
				m_friendsDispatch.PopulateActiveInactiveFriendsList(customFriendResponse.ActiveFriends);
			}
		}
		else
		{
			HLEventDispatch.GenerateEvent("AddCustomFriendResponse", null, null);
		}
	}

	public bool RequestRemoveCustomFriend(long friendId)
	{
		if (IsOnline)
		{
			m_friendLimitReached = false;
			CustomFriendRequest customFriendRequest = new CustomFriendRequest();
			customFriendRequest.FriendId = friendId;
			customFriendRequest.FriendCode = string.Empty;
			customFriendRequest.Action = 2;
			MonoSingleton<ServerDispatch>.Instance.StartCoroutine(CTNetPostCustomFriend.send(customFriendRequest, MonoSingleton<ServerDispatch>.Instance.RemoveCustomFriendCallback));
			return true;
		}
		return false;
	}

	private void RemoveCustomFriendCallback(int status, object value)
	{
		if (status == 0)
		{
			CustomFriendResponse customFriendResponse = value as CustomFriendResponse;
			HLEventDispatch.GenerateEvent("RemoveCustomFriendResponse", customFriendResponse);
			if (customFriendResponse.ActiveFriends != null)
			{
				m_friendsDispatch.PopulateActiveInactiveFriendsList(customFriendResponse.ActiveFriends);
			}
		}
		else
		{
			CustomFriendResponse parameter = new CustomFriendResponse();
			HLEventDispatch.GenerateEvent("RemoveCustomFriendResponse", parameter);
		}
	}

	public static bool IsAddFriendAvailable()
	{
		if (!IsServerOnline())
		{
			return false;
		}
		if (MonoSingleton<ServerDispatch>.Instance.m_pendingAddFriend || MonoSingleton<ServerDispatch>.Instance.m_friendLimitReached)
		{
			return false;
		}
		return true;
	}

	public static bool RequestChangeName(string name)
	{
		if (IsOnline)
		{
			MonoSingleton<ServerDispatch>.Instance.m_pendingChangeName = true;
			CheckNameRequest checkNameRequest = new CheckNameRequest();
			checkNameRequest.Name = name;
			MonoSingleton<ServerDispatch>.Instance.StartCoroutine(CTNetCheckName.send(checkNameRequest, MonoSingleton<ServerDispatch>.Instance.CheckNameCallback));
			MonoSingleton<ServerDispatch>.Instance.m_previousCustomName = MonoSingleton<ServerDispatch>.Instance.m_localCustomName;
			MonoSingleton<ServerDispatch>.Instance.m_localCustomName = name;
			return true;
		}
		return false;
	}

	public void CheckNameCallback(int status, object value)
	{
		m_pendingChangeName = false;
		if (status == 0)
		{
			CheckNameResponse checkNameResponse = value as CheckNameResponse;
			if (checkNameResponse.Result != 0)
			{
				m_localCustomName = m_previousCustomName;
			}
			HLEventDispatch.GenerateEvent("ChangeNameResponse", checkNameResponse);
		}
		else
		{
			HLEventDispatch.GenerateEvent("ChangeNameResponse", null);
		}
	}

	public static bool IsChangeNameAvailable()
	{
		if (!IsServerOnline())
		{
			return false;
		}
		if (MonoSingleton<ServerDispatch>.Instance.m_pendingChangeName)
		{
			return false;
		}
		return true;
	}

	public void FetchFriendsLeaderboard()
	{
		HLEventDispatch.GenerateEvent("LeaderboardRequest");
		MonoSingleton<ServerDispatch>.Instance.StartCoroutine(CTNetGetFriendLeaderboard.send(MonoSingleton<ServerDispatch>.Instance.GetFriendLeaderboardCallback));
	}

	public void GetFriendLeaderboardCallback(int status, object value)
	{
		GetFriendLeaderboardResponse parameter = value as GetFriendLeaderboardResponse;
		if (status != 0)
		{
		}
		HLEventDispatch.GenerateEvent("FriendLeaderboardResponse", parameter);
	}

	private void DoPostPNSToken(string token)
	{
		PostPnsTokenRequest postPnsTokenRequest = new PostPnsTokenRequest();
		postPnsTokenRequest.AppId = "1.7.14";
		postPnsTokenRequest.DeviceId = Utils.GetDeviceId();
		postPnsTokenRequest.DeviceToken = token;
		postPnsTokenRequest.Os = 2;
		postPnsTokenRequest.OsVersion = Utils.GetDeviceOS();
		postPnsTokenRequest.Language = Utils.GetDeviceLanguageCode();
		StartCoroutine(CTNetPostPNSToken.send(postPnsTokenRequest, PostPNSTokenCallback));
	}

	private void PostPNSTokenCallback(int status, object value)
	{
		if (status == 0)
		{
			PostPnsTokenResponse postPnsTokenResponse = value as PostPnsTokenResponse;
		}
	}

	public void DoPostNotification(PostNotificationMessage[] messages, string launch)
	{
		PostNotificationRequest postNotificationRequest = new PostNotificationRequest();
		postNotificationRequest.Messages = messages;
		postNotificationRequest.Launch = launch;
		StartCoroutine(CTNetPostNotification.send(postNotificationRequest, PostNotificaitonCallback));
	}

	private void PostNotificaitonCallback(int status, object value)
	{
		if (status == 0)
		{
			PostNotificationResponse postNotificationResponse = value as PostNotificationResponse;
		}
	}

	public void FetchLiveStrings()
	{
		MonoSingleton<ServerDispatch>.Instance.StartCoroutine(CTNetGetLiveStrings.send(MonoSingleton<ServerDispatch>.Instance.GetLiveStringsCallback));
	}

	public void GetLiveStringsCallback(int status, object value)
	{
		if (status == 0)
		{
			GetLiveStringsResponse response = value as GetLiveStringsResponse;
			m_liveStrings = new HLLiveStrings();
			m_liveStrings.LoadFromServerData(response);
			if (!m_liveStrings.IsValid())
			{
				m_liveStrings = null;
			}
			HLLanguage.Strings.SetLiveStrings(m_liveStrings);
		}
	}
}
