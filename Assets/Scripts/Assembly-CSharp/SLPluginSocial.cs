using System.Collections;
using System.Collections.Generic;
using HLPlugin;
using SonicDash;
using SonicDash.AgeRangeLimit;
using SonicDash.Analytics;
using UnityEngine;

public class SLPluginSocial : MonoBehaviour
{
	public class EventNames
	{
		public const string OnSocialAutoLoginSkip = "OnSocialAutoLoginSkip";

		public const string OnSocialLoginStarted = "OnSocialLoginStarted";

		public const string OnSocialLoginSuccess = "OnSocialLoginSuccess";

		public const string OnSocialLoginFail = "OnSocialLoginFail";

		public const string OnSocialGetFriends = "OnSocialGetFriends";

		public const string OnSocialLoginComplete = "OnSocialLoginComplete";

		public const string OnSocialLogoutSuccess = "OnSocialLogoutSuccess";

		public const string OnSocialLogoutFail = "OnSocialLogoutFail";

		public const string OnSocialImageLoaded = "OnSocialImageLoaded";
	}

	private const string SaveProperty_AutoLogin = "SocialAutoLogin";

	private static SLSocialNetworkType[] m_networkPriority = new SLSocialNetworkType[2]
	{
		SLSocialNetworkType.Facebook,
		SLSocialNetworkType.GameCenter
	};

	private const int MaxDummyCount = 7;

	private const float MaxLoginTimeout = 25f;

	private List<SLSocialUser> m_friends;

	private SLSocialUser[] m_me;

	private bool[] m_loggedIn;

	private bool[] m_logInComplete;

	private bool[] m_friendsRequested;

	private bool[] m_friendsComplete;

	private float m_elapsedLoginWaitTime;

	private bool m_loginStarted;

	private bool m_fullLogin;

	private bool m_sdksInitialised;

	private bool m_autoLoginSocial;

	[SerializeField]
	private Texture2D m_placeholderFriendIcon;

	private static SLPluginSocial m_instance;

	public static Queue<SLSocialUser> m_avatarImageQueue = new Queue<SLSocialUser>();

	private static AndroidJavaClass s_socialInterface = null;

	public static bool FullLogin
	{
		get
		{
			return m_instance.m_fullLogin;
		}
		private set
		{
			m_instance.m_fullLogin = value;
		}
	}

	public static SLSocialUser Me
	{
		get
		{
			for (int i = 0; i < m_networkPriority.Length; i++)
			{
				SLSocialNetworkType type = m_networkPriority[i];
				if (LocalLoggedIn(type))
				{
					return LocalUser(type);
				}
			}
			return null;
		}
	}

	public static bool IsLoggedIn
	{
		get
		{
			for (int i = 0; i < m_networkPriority.Length; i++)
			{
				SLSocialNetworkType type = m_networkPriority[i];
				if (LocalLoggedIn(type))
				{
					return true;
				}
			}
			return false;
		}
	}

	public static List<SLSocialUser> Friends()
	{
		return m_instance.m_friends;
	}

	public static SLSocialUser LocalUser(SLSocialNetworkType type)
	{
		if (m_instance == null)
		{
			return null;
		}
		if (type == SLSocialNetworkType.Max)
		{
			return null;
		}
		return m_instance.m_me[(int)type];
	}

	public static bool LocalLoggedIn(SLSocialNetworkType type)
	{
		return m_instance.m_loggedIn[(int)type];
	}

	private static string NetworkToString(SLSocialNetworkType type)
	{
		if (type == SLSocialNetworkType.GameCenter)
		{
			return "gc";
		}
		return "fb";
	}

	private static SLSocialNetworkType StringToNetwork(string data)
	{
		if (data == "gc")
		{
			return SLSocialNetworkType.GameCenter;
		}
		return SLSocialNetworkType.Facebook;
	}

	private void Awake()
	{
		m_friends = new List<SLSocialUser>();
		m_instance = this;
		m_autoLoginSocial = false;
		m_me = new SLSocialUser[2];
		m_loggedIn = new bool[2];
		m_logInComplete = new bool[2];
		m_friendsRequested = new bool[2];
		m_friendsComplete = new bool[2];
		for (int i = 0; i < 2; i++)
		{
			m_me[i] = new SLSocialUser();
			m_loggedIn[i] = false;
			m_logInComplete[i] = false;
			m_friendsRequested[i] = false;
			m_friendsComplete[i] = false;
		}
		StartCoroutine(ProcessAvatarImageQueue());
	}

	public static bool IsFriendsComplete()
	{
		bool result = true;
		for (int i = 0; i < 2; i++)
		{
			if (m_instance.m_logInComplete[i])
			{
				if (m_instance.m_loggedIn[i] && !m_instance.m_friendsComplete[i])
				{
					result = false;
					break;
				}
				continue;
			}
			result = false;
			break;
		}
		return result;
	}

	private void Start()
	{
		HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
		HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
		HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
	}

	private void Event_PlayerStateLoadComplete(PlayerState state)
	{
		StartCoroutine(WaitToInitialiseSocialSdks());
	}

	private IEnumerator WaitToInitialiseSocialSdks()
	{
		while (!MonoSingleton<DashLegalPlugin>.Instance.AccessGranted)
		{
			yield return null;
		}
		if (!MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Social) && !m_sdksInitialised)
		{
			SocialInitialise();
			m_sdksInitialised = true;
		}
	}

	private void Update()
	{
		if (m_loginStarted && !m_fullLogin)
		{
			m_elapsedLoginWaitTime += Time.deltaTime;
			if (m_elapsedLoginWaitTime > 25f)
			{
				m_elapsedLoginWaitTime = 0f;
				m_fullLogin = true;
				m_logInComplete[0] = true;
				m_logInComplete[1] = true;
				HLEventDispatch.GenerateEvent("OnSocialLoginComplete");
			}
		}
	}

	private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
	{
		propertyList.AddProperty("SocialAutoLogin", m_autoLoginSocial);
	}

	private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
	{
		if (propertyList.PropertyValid("SocialAutoLogin"))
		{
			m_autoLoginSocial = propertyList.AsBool("SocialAutoLogin");
		}
	}

	public static bool IsSocialLoggedIn()
	{
		if (LocalLoggedIn(SLSocialNetworkType.Facebook))
		{
			return true;
		}
		return false;
	}

	public void OnLoginSuccess(string data)
	{
		string[] array = data.Split('\n');
		SLSocialNetworkType sLSocialNetworkType = StringToNetwork(array[0]);
		Telemetry.A18_PlayerIDChange(sLSocialNetworkType.ToString(), m_me[(int)sLSocialNetworkType].id, array[1]);
		StartCoroutine(SendLoginTrackEventWhenPossible(sLSocialNetworkType));
		m_me[(int)sLSocialNetworkType].network = sLSocialNetworkType;
		m_me[(int)sLSocialNetworkType].id = array[1];
		m_me[(int)sLSocialNetworkType].name = array[2];
		m_loggedIn[(int)sLSocialNetworkType] = true;
		HLEventDispatch.GenerateEvent("OnSocialLoginSuccess", m_me[(int)sLSocialNetworkType]);
		if (sLSocialNetworkType == SLSocialNetworkType.Facebook)
		{
			if (!m_autoLoginSocial)
			{
			}
			m_autoLoginSocial = true;
		}
		if (sLSocialNetworkType == SLSocialNetworkType.Facebook)
		{
			RequestAvatarImage(Me);
		}
		NotifyLoginComplete(sLSocialNetworkType);
	}

	private IEnumerator SendLoginTrackEventWhenPossible(SLSocialNetworkType netID)
	{
		while (!TrackingEvent.Inited)
		{
			yield return null;
		}
		TrackingEvent.Send("af_complete_registration", new Dictionary<string, string> { 
		{
			"af_registration_method",
			netID.ToString().ToLowerInvariant()
		} });
	}

	public void OnLoginFail(string data)
	{
		SLSocialNetworkType sLSocialNetworkType = StringToNetwork(data);
		m_loggedIn[(int)sLSocialNetworkType] = false;
		HLEventDispatch.GenerateEvent("OnSocialLoginFail", sLSocialNetworkType);
		if (sLSocialNetworkType != SLSocialNetworkType.Facebook || !m_autoLoginSocial)
		{
		}
		NotifyLoginComplete(sLSocialNetworkType);
	}

	public void NotifyLoginComplete(SLSocialNetworkType networkID)
	{
		m_logInComplete[(int)networkID] = true;
		m_fullLogin = true;
		for (int i = 0; i < m_networkPriority.Length; i++)
		{
			SLSocialNetworkType sLSocialNetworkType = m_networkPriority[i];
			if (!m_logInComplete[(int)sLSocialNetworkType])
			{
				m_fullLogin = false;
			}
		}
		if (m_fullLogin)
		{
			HLEventDispatch.GenerateEvent("OnSocialLoginComplete");
		}
	}

	public void OnFriendInvited(string data)
	{
		string[] array = data.Split('\n');
		for (int i = 1; i < array.Length; i++)
		{
		}
		HLEventDispatch.GenerateEvent("InviteClosed");
	}

	public void OnFriendInviteFailed(string data)
	{
		HLEventDispatch.GenerateEvent("InviteClosed");
	}

	public void OnImageLoadedAndroid(string data)
	{
		string[] array = data.Split('\n');
		StartCoroutine(FetchHTTPImage(array[0], array[1], array[2]));
	}

	public IEnumerator FetchHTTPImage(string netIDToken, string playerIDToken, string addressToken)
	{
		SLSocialNetworkType netID = StringToNetwork(netIDToken);
		Texture2D imageTexture = null;
		if (addressToken.Length > 5)
		{
			WWW www = new WWW(addressToken);
			yield return www;
			imageTexture = www.texture;
		}
		if (m_me[(int)netID].id == playerIDToken)
		{
			m_me[(int)netID].avatarImage = imageTexture;
			HLEventDispatch.GenerateEvent("OnSocialImageLoaded", playerIDToken);
			yield break;
		}
		for (int i = 0; i < m_friends.Count; i++)
		{
			if (m_friends[i].id == playerIDToken)
			{
				m_friends[i].avatarImage = imageTexture;
				HLEventDispatch.GenerateEvent("OnSocialImageLoaded", playerIDToken);
				break;
			}
		}
	}

	public void OnGetFriends(string data)
	{
		string[] array = data.Split('\n');
		SLSocialNetworkType sLSocialNetworkType = StringToNetwork(array[0]);
		int num = int.Parse(array[1]);
		if (num != 0)
		{
			int num2 = 2;
			for (int i = 0; i < num; i++)
			{
				int num3 = 2 + i * num2;
				string text = array[num3];
				bool flag = true;
				for (int j = 0; j < m_friends.Count; j++)
				{
					if (m_friends[j].id == text)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					SLSocialUser sLSocialUser = new SLSocialUser();
					sLSocialUser.network = sLSocialNetworkType;
					sLSocialUser.id = text;
					sLSocialUser.name = array[num3 + 1];
					m_friends.Add(sLSocialUser);
					RequestAvatarImage(sLSocialUser);
				}
			}
		}
		m_friendsComplete[(int)sLSocialNetworkType] = true;
		HLEventDispatch.GenerateEvent("OnSocialGetFriends", m_friends);
	}

	public static void InitialAutoLogin()
	{
		if (!m_instance.m_autoLoginSocial)
		{
			m_instance.m_loginStarted = true;
			m_instance.NotifyLoginComplete(SLSocialNetworkType.Facebook);
		}
		else
		{
			Login();
		}
	}

	public static void RequestAvatarImage(SLSocialUser user)
	{
		if (user != null && user.avatarImage == null && !m_avatarImageQueue.Contains(user))
		{
			m_avatarImageQueue.Enqueue(user);
		}
	}

	private IEnumerator ProcessAvatarImageQueue()
	{
		while (true)
		{
			if (m_avatarImageQueue.Count > 0)
			{
				SLSocialUser sLSocialUser = m_avatarImageQueue.Dequeue();
				if (sLSocialUser.avatarImage == null)
				{
					DoRequestAvatarImage(sLSocialUser);
				}
			}
			yield return new WaitForSeconds(5f);
		}
	}

	public static void Login()
	{
		m_instance.m_loginStarted = true;
		SocialAuthenticate();
	}

	public static void Logout()
	{
		int num = 0;
		if (m_instance.m_loggedIn[num])
		{
			m_instance.m_loggedIn[num] = false;
			m_instance.m_logInComplete[num] = false;
			m_instance.m_friendsRequested[num] = false;
			m_instance.m_friendsComplete[num] = false;
			m_instance.m_fullLogin = false;
			m_instance.m_loginStarted = false;
			m_instance.m_autoLoginSocial = false;
			m_instance.m_friends.Clear();
			HLEventDispatch.GenerateEvent("OnSocialLogoutSuccess", m_instance.m_me[num]);
			SocialLogout();
			HLEventDispatch.GenerateEvent("OnSocialLoginComplete");
		}
		else
		{
			HLEventDispatch.GenerateEvent("OnSocialLogoutFail", SLSocialNetworkType.Facebook);
		}
	}

	public static void RequestFriendsList(SLSocialNetworkType network)
	{
		if (!m_instance.m_friendsRequested[(int)network])
		{
			m_instance.m_friendsRequested[(int)network] = true;
			SocialRequestFriendsList(NetworkToString(network));
		}
	}

	public static void DoRequestAvatarImage(SLSocialUser user)
	{
		if (user != null)
		{
			string network_id = NetworkToString(user.network);
			SocialRequestAvatarImage(network_id, user.id);
		}
	}

	public static void ReportAchievement(string achievementIentifier, float percentComplete)
	{
		SocialReportAchievement(achievementIentifier, percentComplete);
	}

	public static void InviteUser(SLSocialUser user, string heading, string message)
	{
		if (user != null)
		{
			string network_id = NetworkToString(user.network);
			SocialInviteFriend(network_id, user.id, heading, message);
		}
	}

	public static void InviteSelect(string heading, string message)
	{
		SocialInviteFriend("fb", string.Empty, heading, message);
	}

	public static void Share(string message, string storeLink)
	{
		SocialShare(message, storeLink);
	}

	public static void DisplayAchievements()
	{
		SocialDisplayAchievements();
	}

	private static void SocialInitialise()
	{
		try
		{
			s_socialInterface = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.social.HLSocialInterface");
			s_socialInterface.CallStatic("SocialInitialise");
		}
		catch (AndroidJavaException)
		{
			s_socialInterface = null;
		}
	}

	private static void SocialAuthenticate()
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("SocialAuthenticate");
		}
	}

	private static void SocialLogout()
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("SocialLogout");
		}
	}

	private static void SocialRequestFriendsList(string network_id)
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("SocialRequestFriendsList", network_id);
		}
	}

	private static void SocialRequestAvatarImage(string network_id, string id)
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("SocialRequestAvatarImage", network_id, id);
		}
	}

	private static int SocialIsLoggedIn()
	{
		if (s_socialInterface != null)
		{
			return s_socialInterface.CallStatic<int>("SocialIsLoggedIn", new object[0]);
		}
		return 0;
	}

	private static void SocialReportAchievement(string achievementId, float progress)
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("SocialReportAchievement", achievementId, progress);
		}
	}

	private static void SocialInviteFriend(string network_id, string id, string heading, string message)
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("SocialInviteFriend", network_id, id, heading, message);
		}
	}

	public static void SocialShare(string message, string storeLink)
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("SocialShare", message, storeLink);
		}
	}

	public static void GooglePlayLogin()
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("GooglePlaySignin");
		}
	}

	public static void GooglePlayLogout()
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("GooglePlaySignout");
		}
	}

	public static bool IsGooglePlayLoggedIn()
	{
		if (s_socialInterface != null)
		{
			return s_socialInterface.CallStatic<bool>("IsGooglePlayLoggedIn", new object[0]);
		}
		return false;
	}

	public static void ShareScreenshot(string uri, string subtitle, string dialogTitle)
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("ShareScreenshot", uri, subtitle, dialogTitle);
		}
	}

	public static void SocialDisplayAchievements()
	{
		if (s_socialInterface != null)
		{
			s_socialInterface.CallStatic("DisplayAchievements");
			return;
		}
		SocialInitialise();
		s_socialInterface.CallStatic("DisplayAchievements");
	}

	public void OnGPLogout()
	{
		int num = 1;
		if (m_instance.m_loggedIn[num])
		{
			m_instance.m_loggedIn[num] = false;
			m_instance.m_logInComplete[num] = false;
			m_instance.m_friendsRequested[num] = false;
			m_instance.m_friendsComplete[num] = false;
			m_instance.m_me[num].id = null;
			HLEventDispatch.GenerateEvent("OnSocialLogoutSuccess", m_instance.m_me[num]);
		}
		else
		{
			HLEventDispatch.GenerateEvent("OnSocialLogoutFail", SLSocialNetworkType.GameCenter);
		}
	}
}
