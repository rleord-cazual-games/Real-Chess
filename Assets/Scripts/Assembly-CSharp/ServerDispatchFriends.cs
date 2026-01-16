using System.Collections.Generic;
using CTNetTypes;
using SonicDash;
using UnityEngine;

public class ServerDispatchFriends
{
	public class EventNames
	{
		public static string OnUpdatedFriendsLists = "OnUpdatedFriendsLists";
	}

	public delegate void SplitGroupCallback(SLSocialNetworkType networkType, long[] ids);

	private ActiveFriend[] m_activeFriends;

	private List<SLSocialUser> m_inactiveFriends;

	private SLSocialUser[] m_socialFriends;

	private static string[] m_fakeNameList = new string[218]
	{
		"John", "Patricia", "Robert", "Jennifer", "Michael", "Elizabeth", "William", "Linda", "David", "Barbara",
		"Richard", "Susan", "Joseph", "Margaret", "Charles", "Jessica", "Thomas", "Sarah", "Christopher", "Dorothy",
		"Daniel", "Karen", "Matthew", "Nancy", "Donald", "Betty", "Anthony", "Lisa", "Mark", "Sandra",
		"Paul", "Ashley", "Steven", "Kimberly", "George", "Donna", "Kenneth", "Helen", "Andrew", "Carol",
		"Edward", "Michelle", "Joshua", "Emily", "Brian", "Amanda", "Kevin", "Melissa", "Ronald", "Deborah",
		"Timothy", "Laura", "Jason", "Stephanie", "Jeffrey", "Rebecca", "Ryan", "Sharon", "Gary", "Cynthia",
		"Nicholas", "Kathleen", "Eric", "Anna", "Jacob", "Shirley", "Stephen", "Ruth", "Jonathan", "Amy",
		"Larry", "Angela", "Frank", "Brenda", "Scott", "Virginia", "Justin", "Pamela", "Brandon", "Catherine",
		"Raymond", "Katherine", "Gregory", "Nicole", "Samuel", "Christine", "Benjamin", "Samantha", "Patrick", "Janet",
		"Jack", "Debra", "Dennis", "Carolyn", "Alexander", "Rachel", "Jerry", "Heather", "Tyler", "Maria",
		"Henry", "Diane", "Douglas", "Julie", "Aaron", "Joyce", "Peter", "Emma", "Jose", "Frances",
		"Walter", "Evelyn", "Adam", "Joan", "Zachary", "Martha", "Nathan", "Christina", "Harold", "Kelly",
		"Kyle", "Lauren", "Carl", "Victoria", "Arthur", "Judith", "Gerald", "Alice", "Roger", "Ann",
		"Keith", "Cheryl", "Lawrence", "Jean", "Jeremy", "Doris", "Terry", "Megan", "Albert", "Marie",
		"Joe", "Andrea", "Sean", "Kathryn", "Nick", "Jacqueline", "Christian", "Gloria", "Jesse", "Teresa",
		"Austin", "Sara", "Billy", "Janice", "Bruce", "Hannah", "Ralph", "Julia", "Bryan", "Rose",
		"Ethan", "Theresa", "Roy", "Grace", "Eugene", "Judy", "Jordan", "Beverly", "Louis", "Olivia",
		"Wayne", "Denise", "Alan", "Marilyn", "Harry", "Amber", "Russell", "Danielle", "Juan", "Brittany",
		"Dylan", "Diana", "Randy", "Mildred", "Philip", "Jane", "Vincent", "Madison", "Noah", "Lori",
		"Bobby", "Tiffany", "Howard", "Kathy", "Gabriel", "Tammy", "Johnny", "Kayla", "Yordan", "Sophie",
		"Tom", "Ruby", "Simon", "Suzy", "Konstantinos", "India", "Neall", "Harinder", "Neil", "Lara",
		"Dmitry", "Sitara", "Alastair", "Louisa", "Petar", "Emilia", "Lockie", "Beth"
	};

	public List<SLSocialUser> InactiveFriends
	{
		get
		{
			return m_inactiveFriends;
		}
	}

	public ActiveFriend[] ActiveFriends
	{
		get
		{
			return m_activeFriends;
		}
	}

	public ActiveFriend PickRandomFriend()
	{
		if (m_activeFriends == null || m_activeFriends.Length == 0)
		{
			return null;
		}
		return m_activeFriends[Random.Range(0, m_activeFriends.Length)];
	}

	public void OnSocialLogout()
	{
		m_socialFriends = null;
		m_activeFriends = null;
		m_inactiveFriends = null;
	}

	public List<long> GetActiveFriendPlayerIds(SLSocialNetworkType network)
	{
		List<long> list = new List<long>();
		if (m_activeFriends != null)
		{
			for (int i = 0; i < m_activeFriends.Length; i++)
			{
				if (!string.IsNullOrEmpty((network != SLSocialNetworkType.Facebook) ? m_activeFriends[i].GamecenterId : m_activeFriends[i].FacebookId))
				{
					list.Add(m_activeFriends[i].PlayerId);
				}
			}
		}
		return list;
	}

	public Texture2D GetActiveFriendsPicture(long playerID)
	{
		if (playerID < 0)
		{
			return MonoSingleton<FakeFriendsInfo>.Instance.GetFakeFriendsPicture(playerID);
		}
		if (CTNet.LocalPlayerId == playerID)
		{
			if (SLPluginSocial.Me != null)
			{
				return SLPluginSocial.Me.avatarImage;
			}
			return null;
		}
		ActiveFriend activeFriend = FindUser(playerID);
		if (activeFriend != null)
		{
			if (!string.IsNullOrEmpty(activeFriend.FacebookId))
			{
				return GetFacebookFriendPicture(activeFriend.FacebookId);
			}
			if (!string.IsNullOrEmpty(activeFriend.GamecenterId))
			{
				return GetGamecenterFriendPicture(activeFriend.GamecenterId);
			}
		}
		return null;
	}

	public Texture2D GetFacebookFriendPicture(string facebookID)
	{
		SLSocialUser sLSocialUser = FindFacebookFriend(facebookID);
		if (sLSocialUser != null)
		{
			return sLSocialUser.avatarImage;
		}
		return null;
	}

	public Texture2D GetGamecenterFriendPicture(string gamecenterID)
	{
		SLSocialUser sLSocialUser = FindGameCenterFriend(gamecenterID);
		if (sLSocialUser != null)
		{
			return sLSocialUser.avatarImage;
		}
		return null;
	}

	public string GetPrimarySocialIDWithNetwork(long playerID, out SLSocialNetworkType network)
	{
		string facebookID = GetFacebookID(playerID);
		string gamecenterID = GetGamecenterID(playerID);
		if (!string.IsNullOrEmpty(facebookID))
		{
			network = SLSocialNetworkType.Facebook;
			return facebookID;
		}
		network = SLSocialNetworkType.GameCenter;
		return gamecenterID;
	}

	public SLSocialUser GetPrimarySocialUser(long userId)
	{
		ActiveFriend activeFriend = FindUser(userId);
		if (activeFriend != null)
		{
			if (!string.IsNullOrEmpty(activeFriend.FacebookId))
			{
				SLSocialUser sLSocialUser = FindFacebookFriend(activeFriend.FacebookId);
				if (sLSocialUser != null)
				{
					return sLSocialUser;
				}
			}
			if (!string.IsNullOrEmpty(activeFriend.GamecenterId))
			{
				SLSocialUser sLSocialUser2 = FindGameCenterFriend(activeFriend.GamecenterId);
				if (sLSocialUser2 != null)
				{
					return sLSocialUser2;
				}
			}
		}
		return null;
	}

	public string GetFriendName(long userId)
	{
		SLSocialUser primarySocialUser = GetPrimarySocialUser(userId);
		return (primarySocialUser == null) ? string.Empty : primarySocialUser.name;
	}

	public ActiveFriend FindUser(long userId)
	{
		if (m_activeFriends == null)
		{
			return null;
		}
		for (int i = 0; i < m_activeFriends.Length; i++)
		{
			if (m_activeFriends[i].PlayerId == userId)
			{
				return m_activeFriends[i];
			}
		}
		return null;
	}

	public SLSocialUser FindSocialUser(string socialID)
	{
		SLSocialUser sLSocialUser = FindFacebookFriend(socialID);
		if (sLSocialUser != null)
		{
			return sLSocialUser;
		}
		sLSocialUser = FindGameCenterFriend(socialID);
		if (sLSocialUser != null)
		{
			return sLSocialUser;
		}
		if (socialID == SLPluginSocial.Me.id)
		{
			return SLPluginSocial.Me;
		}
		return null;
	}

	public SLSocialUser FindFacebookFriend(string facebookId)
	{
		if (m_socialFriends != null)
		{
			for (int i = 0; i < m_socialFriends.Length; i++)
			{
				if (m_socialFriends[i].id == facebookId)
				{
					return m_socialFriends[i];
				}
			}
		}
		return null;
	}

	public SLSocialUser FindGameCenterFriend(string gcID)
	{
		if (m_socialFriends != null)
		{
			for (int i = 0; i < m_socialFriends.Length; i++)
			{
				if (m_socialFriends[i].id == gcID)
				{
					return m_socialFriends[i];
				}
			}
		}
		return null;
	}

	public void UpdateFriends(List<SLSocialUser> friends)
	{
		m_socialFriends = friends.ToArray();
	}

	public void PopulateActiveInactiveFriendsList(ActiveFriend[] activeFriends)
	{
		m_activeFriends = activeFriends;
		m_inactiveFriends = new List<SLSocialUser>();
		for (int i = 0; i < m_socialFriends.Length; i++)
		{
			bool flag = false;
			for (int j = 0; j < m_activeFriends.Length; j++)
			{
				if (m_socialFriends[i].id == m_activeFriends[j].FacebookId || m_socialFriends[i].id == m_activeFriends[j].GamecenterId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				m_inactiveFriends.Add(m_socialFriends[i]);
			}
		}
		HLEventDispatch.GenerateEvent(EventNames.OnUpdatedFriendsLists);
	}

	public long FindUserId(SLSocialUser toUser)
	{
		long result = 0L;
		if (m_activeFriends == null || toUser == null)
		{
			return 0L;
		}
		if (toUser == SLPluginSocial.Me)
		{
			result = CTNet.LocalPlayerId;
		}
		else
		{
			for (int i = 0; i < m_activeFriends.Length; i++)
			{
				if (m_activeFriends[i].FacebookId == toUser.id)
				{
					result = m_activeFriends[i].PlayerId;
					break;
				}
				if (m_activeFriends[i].GamecenterId == toUser.id)
				{
					result = m_activeFriends[i].PlayerId;
					break;
				}
			}
		}
		return result;
	}

	private string GetFacebookID(long playerID)
	{
		ActiveFriend activeFriend = FindUser(playerID);
		return (activeFriend == null) ? string.Empty : FindUser(playerID).FacebookId;
	}

	private string GetGamecenterID(long playerID)
	{
		ActiveFriend activeFriend = FindUser(playerID);
		return (activeFriend == null) ? string.Empty : FindUser(playerID).GamecenterId;
	}

	public SLSocialNetworkType GetSocialRelationship(long friendId)
	{
		ActiveFriend activeFriend = FindUser(friendId);
		if (activeFriend != null)
		{
			if (!string.IsNullOrEmpty(activeFriend.FacebookId))
			{
				SLSocialUser sLSocialUser = FindFacebookFriend(activeFriend.FacebookId);
				if (sLSocialUser != null)
				{
					return SLSocialNetworkType.Facebook;
				}
			}
			if (!string.IsNullOrEmpty(activeFriend.GamecenterId))
			{
				SLSocialUser sLSocialUser2 = FindGameCenterFriend(activeFriend.GamecenterId);
				if (sLSocialUser2 != null)
				{
					return SLSocialNetworkType.GameCenter;
				}
			}
		}
		return SLSocialNetworkType.Max;
	}

	public void SplitFriendsIntoSocialGroups(long[] friendIds, SplitGroupCallback callbackFunc)
	{
		List<long>[] array = new List<long>[3];
		foreach (long num in friendIds)
		{
			ActiveFriend activeFriend = FindUser(num);
			if (activeFriend != null)
			{
				int socialRelationship = (int)GetSocialRelationship(num);
				if (array[socialRelationship] == null)
				{
					array[socialRelationship] = new List<long>();
				}
				array[socialRelationship].Add(num);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			if (array[j] != null)
			{
				long[] ids = array[j].ToArray();
				callbackFunc((SLSocialNetworkType)j, ids);
			}
		}
	}

	public string GetFakeNameFor(long playerId)
	{
		long num = playerId % m_fakeNameList.Length;
		return m_fakeNameList[num];
	}
}
