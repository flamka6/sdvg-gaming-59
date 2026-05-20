// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Visibility.Subscriber
using System.Collections.Generic;
using UnityEngine;

namespace Network.Visibility
{
	public class Subscriber
	{
		internal Manager manager;

		internal Connection connection;

		public List<Group> subscribed = new List<Group>();

		public Group Subscribe(Group group)
		{
			if (subscribed.Contains(group))
			{
				UnityEngine.Debug.LogWarning("Subscribe: Network Group already subscribed!");
				return null;
			}
			subscribed.Add(group);
			group.AddSubscriber(connection);
			return group;
		}

		public Group Subscribe(uint group)
		{
			return Subscribe(manager.Get(group));
		}

		public bool IsSubscribed(Group group)
		{
			return subscribed.Contains(group);
		}

		public void UnsubscribeAll()
		{
			foreach (Group item in subscribed)
			{
				item.RemoveSubscriber(connection);
			}
			subscribed.Clear();
		}

		public void Unsubscribe(Group group)
		{
			subscribed.Remove(group);
			group.RemoveSubscriber(connection);
		}

		internal void Destroy()
		{
			UnsubscribeAll();
			connection = null;
			manager = null;
		}
	}
}
