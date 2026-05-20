// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Visibility.Manager
using System.Collections.Generic;
using UnityEngine;

namespace Network.Visibility
{
	public class Manager
	{
		private static Dictionary<uint, Group> groups = new Dictionary<uint, Group>();

		internal Provider provider;

		public void SetProvider(Provider p)
		{
			if (groups.Count > 0 && p != null)
			{
				UnityEngine.Debug.LogWarning("SetProvider should be called before anything else! " + groups.Count + " groups have already been registered!");
			}
			provider = p;
		}

		public Group Get(uint ID)
		{
			if (groups.TryGetValue(ID, out Group value))
			{
				return value;
			}
			value = new Group();
			value.manager = this;
			value.ID = ID;
			groups.Add(ID, value);
			if (provider != null)
			{
				provider.OnGroupAdded(value);
			}
			return value;
		}

		public Subscriber CreateSubscriber(Connection connection)
		{
			Subscriber subscriber = new Subscriber();
			subscriber.manager = this;
			subscriber.connection = connection;
			return subscriber;
		}

		public bool IsInside(Group group, ref Vector3 vPos)
		{
			if (provider == null)
			{
				return false;
			}
			if (group == null)
			{
				return false;
			}
			return provider.IsInside(group, ref vPos);
		}

		public Group GetGroup(ref Vector3 vPos)
		{
			if (provider == null)
			{
				return Get(0u);
			}
			return provider.GetGroup(ref vPos);
		}

		public List<Group> GetVisibleFrom(Group center)
		{
			if (provider == null)
			{
				return null;
			}
			if (center == null)
			{
				return null;
			}
			return provider.GetVisibleFrom(center);
		}
	}
}
