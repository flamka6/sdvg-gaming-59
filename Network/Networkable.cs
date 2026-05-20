// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Networkable
using Facepunch;
using Network.Visibility;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Network
{
	public class Networkable
	{
		public uint ID;

		public Group group;

		public Subscriber subscriber;

		public MonoBehaviour owner;

		internal Server sv;

		internal Client cl;

		public Action<List<Connection>> OnSubscribersAdded;

		public Action<List<Connection>> OnSubscribersRemoved;

		public Action OnGroupChanged;

		public Action<Group> OnLeaveGroup;

		public Action<Group> OnEnterGroup;

		public Connection connection
		{
			get;
			private set;
		}

		public void Destroy()
		{
			if (subscriber != null)
			{
				subscriber.Destroy();
				subscriber = null;
			}
			if (sv != null && ID != 0)
			{
				SwitchGroup(null);
				sv.ReturnUID(ID);
			}
			ID = 0u;
			connection = null;
			group = null;
			sv = null;
			cl = null;
		}

		public void StartSubscriber()
		{
			if (subscriber != null)
			{
				UnityEngine.Debug.Log("BecomeSubscriber called twice!");
				return;
			}
			subscriber = sv.visibility.CreateSubscriber(connection);
			UpdateSubscriptions();
		}

		public void OnConnected(Connection c)
		{
			connection = c;
		}

		public void OnDisconnected()
		{
			connection = null;
			CloseSubscriber();
		}

		public void CloseSubscriber()
		{
			if (subscriber != null)
			{
				subscriber.Destroy();
				subscriber = null;
			}
		}

		public void UpdateGroups(Vector3 position)
		{
			if (sv == null)
			{
				UnityEngine.Debug.Log("SV IS NULL");
			}
			if (sv.visibility == null)
			{
				UnityEngine.Debug.Log("sv.visibility IS NULL");
			}
			if (!sv.visibility.IsInside(this.group, ref position))
			{
				Group group = sv.visibility.GetGroup(ref position);
				if (group == this.group && this.group != null)
				{
					UnityEngine.Debug.LogWarning("UpdateGroups: IsInside isn't giving the same results as GetGroup (" + position + ")");
				}
				else
				{
					SwitchGroup(group);
				}
			}
		}

		public void SetGlobalGroup()
		{
			SwitchGroup(sv.visibility.Get(0u));
		}

		public void SwitchGroup(Group newGroup)
		{
			if (newGroup != group)
			{
				if (group != null)
				{
					group.Leave(this);
				}
				Group oldGroup = group;
				group = newGroup;
				if (group != null)
				{
					group.Join(this);
				}
				if (OnGroupChanged != null && group != null)
				{
					OnGroupChanged();
				}
				UpdateSubscriptions();
				OnGroupTransition(oldGroup);
			}
		}

		internal void OnGroupTransition(Group oldGroup)
		{
			List<Connection> added = null;
			List<Connection> removed = null;
			List<Connection> remained = null;
			List.CategorizeDifferences(oldGroup?.subscribers, (group == null) ? null : group.subscribers, out added, out removed, out remained);
			if (added != null && OnSubscribersAdded != null)
			{
				OnSubscribersAdded(added);
			}
			if (removed != null && OnSubscribersRemoved != null)
			{
				OnSubscribersRemoved(removed);
			}
		}

		internal void UpdateSubscriptions()
		{
			if (subscriber == null)
			{
				return;
			}
			List<Group> visibleFrom = sv.visibility.GetVisibleFrom(group);
			if (visibleFrom != null)
			{
				visibleFrom.Add(sv.visibility.Get(0u));
				List<Group> added = null;
				List<Group> removed = null;
				List<Group> remained = null;
				List.CategorizeDifferences(subscriber.subscribed, visibleFrom, out added, out removed, out remained);
				if (removed != null)
				{
					foreach (Group item in removed)
					{
						subscriber.Unsubscribe(item);
						if (OnLeaveGroup != null)
						{
							OnLeaveGroup(item);
						}
					}
				}
				if (added != null)
				{
					foreach (Group item2 in added)
					{
						subscriber.Subscribe(item2);
						if (OnEnterGroup != null)
						{
							OnEnterGroup(item2);
						}
					}
				}
			}
		}
	}
}
