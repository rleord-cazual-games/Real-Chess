using System;
using SonicDash.Events;
using UnityEngine;

namespace SonicDash
{
	public class FakeFriendsInfo : MonoSingleton<FakeFriendsInfo>
	{
		[Serializable]
		public struct FakeFriend
		{
			public long m_playerId;

			public string m_name;

			public long m_score;

			public Texture2D m_image;
		}

		[SerializeField]
		private FakeFriend[] m_fakeFriendsList;

		private EventLeaderboardScore[] m_fakeFriendsScores;

		public EventLeaderboardScore[] GetFakeFriendsScores()
		{
			if (m_fakeFriendsScores == null)
			{
				m_fakeFriendsScores = new EventLeaderboardScore[m_fakeFriendsList.Length];
				for (int i = 0; i < m_fakeFriendsList.Length; i++)
				{
					m_fakeFriendsScores[i] = new EventLeaderboardScore(m_fakeFriendsList[i]);
				}
			}
			return m_fakeFriendsScores;
		}

		public Texture2D GetFakeFriendsPicture(long playerId)
		{
			for (int i = 0; i < m_fakeFriendsList.Length; i++)
			{
				if (playerId == m_fakeFriendsList[i].m_playerId)
				{
					return m_fakeFriendsList[i].m_image;
				}
			}
			return null;
		}
	}
}
