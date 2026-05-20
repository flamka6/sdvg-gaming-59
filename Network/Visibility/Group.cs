// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Visibility.Group
using System.Collections.Generic;
using UnityEngine;

namespace Network.Visibility
{
	public class Group
	{
		internal Manager manager;

		public uint ID;

		public Bounds bounds;

		public HashSet<Networkable> networkables = new HashSet<Networkable>();

		public List<Connection> subscribers = new List<Connection>();

		public void Join(Networkable nw)
		{
			if (networkables.Contains(nw))
			{
				UnityEngine.Debug.LogWarning("Insert: Network Group already contains networkable!");
			}
			else
			{
				networkables.Add(nw);
			}
		}

		public void Leave(Networkable nw)
		{
			if (!networkables.Contains(nw))
			{
				UnityEngine.Debug.LogWarning("Leave: Network Group doesn't contain networkable!");
			}
			else
			{
				networkables.Remove(nw);
			}
		}

		public void AddSubscriber(Connection cn)
		{
			subscribers.Add(cn);
		}

		public void RemoveSubscriber(Connection cn)
		{
			subscribers.Remove(cn);
		}

		public bool HasSubscribers()
		{
			return subscribers.Count > 0;
		}
	}
}
