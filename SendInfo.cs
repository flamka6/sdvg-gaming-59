// DecompilerFi decompiler from Assembly-CSharp.dll class: SendInfo
using Network.Visibility;
using System.Collections.Generic;

namespace Network
{
	public struct SendInfo
	{
		public SendMethod method;

		public sbyte channel;

		public Priority priority;

		public bool broadcast;

		public List<Connection> connections;

		public Connection connection;

		public ulong connectionGUID;

		public SendInfo(bool broadcast)
		{
			channel = 0;
			method = SendMethod.Reliable;
			priority = Priority.Medium;
			this.broadcast = broadcast;
			connections = null;
			connection = null;
			connectionGUID = 0;
		}

		public SendInfo(List<Connection> connections)
		{
			channel = 0;
			method = SendMethod.Reliable;
			priority = Priority.Medium;
			this.connections = connections;
			broadcast = false;
			connection = null;
			connectionGUID = 0;
		}

		public SendInfo(Connection connection)
		{
			channel = 0;
			method = SendMethod.Reliable;
			priority = Priority.Medium;
			this.connection = connection;
			broadcast = false;
			connections = null;
			connectionGUID = 0;
		}

		public SendInfo(ulong connection)
		{
			channel = 0;
			method = SendMethod.Reliable;
			priority = Priority.Medium;
			connectionGUID = connection;
			broadcast = false;
			connections = null;
			this.connection = null;
		}

		public SendInfo(Group group)
		{
			channel = 0;
			method = SendMethod.Reliable;
			priority = Priority.Medium;
			if (group == null)
			{
				broadcast = true;
				connections = null;
			}
			else
			{
				connections = group.subscribers;
				broadcast = false;
			}
			connection = null;
			connectionGUID = 0;
		}
	}
}
