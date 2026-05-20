// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Connection
using System.Collections.Generic;
using UnityEngine;

namespace Network
{
	public abstract class Connection
	{
		public struct Validation
		{
			public uint entityUpdates;
		}

		public class ClientInfo
		{
			public Dictionary<string, string> info = new Dictionary<string, string>();

			public void Set(string k, string v)
			{
				info[k] = v;
			}

			public string GetString(string k, string def = "")
			{
				if (info.TryGetValue(k, out string value))
				{
					return value;
				}
				return def;
			}

			public float GetFloat(string k, float def = 0f)
			{
				string @string = GetString(k, null);
				if (@string == null)
				{
					return def;
				}
				if (float.TryParse(@string, out float result))
				{
					return result;
				}
				return def;
			}

			public int GetInt(string k, int def = 0)
			{
				return (int)GetFloat(k, def);
			}

			public bool GetBool(string k, bool def = false)
			{
				string @string = GetString(k, null);
				if (@string == null)
				{
					return def;
				}
				if (bool.TryParse(@string, out bool result))
				{
					return result;
				}
				return def;
			}
		}

		public bool connected;

		public int authLevel;

		public bool rejected;

		public string authStatus;

		public byte[] token;

		public ulong guid;

		public ulong userid;

		public ulong ownerid;

		public string username;

		public string os;

		public uint protocol;

		public uint manifest;

		public float connectionTime;

		public string ipaddress;

		public MonoBehaviour player;

		public Validation validate;

		public ClientInfo info = new ClientInfo();

		public virtual void OnDisconnected()
		{
			player = null;
			guid = 0uL;
		}

		public int GetSecondsConnected()
		{
			return (int)(Time.realtimeSinceStartup - connectionTime);
		}

		public override string ToString()
		{
			return $"{ipaddress}/{userid}/{username}";
		}
	}
}
