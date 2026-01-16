using System;
using UnityEngine;

namespace SonicDash.Track
{
	public class TrackObject : TrackPlaceable
	{
		[Flags]
		private enum Flags
		{
			FixedUp = 1
		}

		private Flags m_flags;

		public GameObject Source { get; private set; }

		public TrackSection Section { get; private set; }

		public bool FixedUp
		{
			get
			{
				return (m_flags & Flags.FixedUp) != 0;
			}
			set
			{
				if (value)
				{
					m_flags |= Flags.FixedUp;
				}
				else
				{
					m_flags &= ~Flags.FixedUp;
				}
			}
		}

		public void OnSpawned(GameObject source, TrackSection section)
		{
			Source = source;
			m_flags = (Flags)0;
			Section = section;
		}
	}
}
