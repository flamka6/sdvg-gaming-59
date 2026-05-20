// DecompilerFi decompiler from Assembly-CSharp.dll class: Facepunch.RCon
using Facepunch.Utility;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace Facepunch
{
	public class RCon
	{
		internal struct BannedAddresses
		{
			public IPAddress addr;

			public float banTime;
		}

		internal class RConClient
		{
			private Socket socket;

			private bool isAuthorised;

			private string connectionName;

			private int lastMessageID = -1;

			private bool runningConsoleCommand;

			internal RConClient(Socket cl)
			{
				socket = cl;
				socket.NoDelay = true;
				connectionName = socket.RemoteEndPoint.ToString();
			}

			internal bool IsValid()
			{
				return socket != null;
			}

			internal void Update()
			{
				if (socket == null)
				{
					return;
				}
				if (!socket.Connected)
				{
					Close("Disconnected");
					return;
				}
				int available = socket.Available;
				if (available >= 14)
				{
					byte[] buffer = new byte[available];
					socket.Receive(buffer);
					using (BinaryReader binaryReader = new BinaryReader(new MemoryStream(buffer, writable: false)))
					{
						int num = binaryReader.ReadInt32();
						if (available < num)
						{
							Close("invalid packet");
						}
						else
						{
							lastMessageID = binaryReader.ReadInt32();
							int type = binaryReader.ReadInt32();
							string msg = ReadNullTerminatedString(binaryReader);
							ReadNullTerminatedString(binaryReader);
							if (!HandleMessage(type, msg))
							{
								Close("invalid packet");
							}
							else
							{
								lastMessageID = -1;
							}
						}
					}
				}
			}

			internal bool HandleMessage(int type, string msg)
			{
				if (!isAuthorised)
				{
					return HandleMessage_UnAuthed(type, msg);
				}
				if (type == SERVERDATA_EXECCOMMAND)
				{
					UnityEngine.Debug.Log("[RCON][" + connectionName + "] " + msg);
					runningConsoleCommand = true;
					ConsoleSystem.Run.Server.Normal(msg);
					runningConsoleCommand = false;
					return true;
				}
				if (type == SERVERDATA_RESPONSE_VALUE)
				{
					Reply(lastMessageID, SERVERDATA_RESPONSE_VALUE, string.Empty);
					return true;
				}
				UnityEngine.Debug.Log("[RCON][" + connectionName + "] Unhandled: " + lastMessageID + " -> " + type + " -> " + msg);
				return false;
			}

			internal bool HandleMessage_UnAuthed(int type, string msg)
			{
				if (type != SERVERDATA_AUTH)
				{
					Close("Invalid Command - Not Authed");
					return false;
				}
				Reply(lastMessageID, SERVERDATA_RESPONSE_VALUE, string.Empty);
				isAuthorised = (rcon.password == msg);
				if (!isAuthorised)
				{
					Reply(-1, SERVERDATA_AUTH_RESPONSE, string.Empty);
					Close("Invalid Password");
					return true;
				}
				IPEndPoint iPEndPoint = socket.RemoteEndPoint as IPEndPoint;
				BanIP(iPEndPoint.Address, 60f);
				Reply(lastMessageID, SERVERDATA_AUTH_RESPONSE, string.Empty);
				UnityEngine.Debug.Log("[RCON] Auth: " + connectionName);
				Output.OnMessage += Output_OnMessage;
				return true;
			}

			private void Output_OnMessage(string message, string stacktrace, LogType type)
			{
				if (isAuthorised && IsValid())
				{
					if (lastMessageID != -1 && runningConsoleCommand)
					{
						Reply(lastMessageID, SERVERDATA_RESPONSE_VALUE, message);
					}
					Reply(0, SERVERDATA_CONSOLE_LOG, message);
				}
			}

			internal void Reply(int id, int type, string msg)
			{
				MemoryStream memoryStream = new MemoryStream(1024);
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					int value = 10 + msg.Length;
					binaryWriter.Write(value);
					binaryWriter.Write(id);
					binaryWriter.Write(type);
					foreach (char c in msg)
					{
						binaryWriter.Write((sbyte)c);
					}
					binaryWriter.Write((sbyte)0);
					binaryWriter.Write((sbyte)0);
					binaryWriter.Flush();
					socket.Send(memoryStream.GetBuffer(), (int)memoryStream.Position, SocketFlags.None);
				}
			}

			internal void Close(string strReasn)
			{
				Output.OnMessage -= Output_OnMessage;
				if (socket != null)
				{
					UnityEngine.Debug.Log("[RCON][" + connectionName + "] Disconnected: " + strReasn);
					socket.Close();
					socket = null;
				}
			}

			internal string ReadNullTerminatedString(BinaryReader read)
			{
				string text = string.Empty;
				while (true)
				{
					if (read.BaseStream.Position == read.BaseStream.Length)
					{
						return string.Empty;
					}
					char c = (char)read.ReadSByte();
					if (c == '\0')
					{
						break;
					}
					text += c;
				}
				return text;
			}
		}

		internal class RConListener
		{
			private TcpListener server;

			private List<RConClient> clients = new List<RConClient>();

			internal RConListener()
			{
				if (rcon.ip == string.Empty)
				{
					server = new TcpListener(IPAddress.Any, rcon.port);
				}
				else
				{
					server = new TcpListener(IPAddress.Parse(rcon.ip), rcon.port);
				}
				server.Start();
			}

			internal void Shutdown()
			{
				server.Stop();
				server = null;
			}

			internal void Cycle()
			{
				if (server != null)
				{
					ProcessConnections();
					RemoveDeadClients();
					UpdateClients();
				}
			}

			private void ProcessConnections()
			{
				if (!server.Pending())
				{
					return;
				}
				Socket socket = server.AcceptSocket();
				if (socket != null)
				{
					IPEndPoint iPEndPoint = socket.RemoteEndPoint as IPEndPoint;
					if (IsBanned(iPEndPoint.Address))
					{
						UnityEngine.Debug.Log("[RCON] Ignoring connection - banned. " + iPEndPoint.Address.ToString());
						socket.Close();
					}
					else
					{
						clients.Add(new RConClient(socket));
					}
				}
			}

			private void UpdateClients()
			{
				foreach (RConClient client in clients)
				{
					client.Update();
				}
			}

			private void RemoveDeadClients()
			{
				clients.RemoveAll((RConClient x) => !x.IsValid());
			}
		}

		internal static RConListener listener = null;

		internal static List<BannedAddresses> bannedAddresses = new List<BannedAddresses>();

		internal static int SERVERDATA_AUTH = 3;

		internal static int SERVERDATA_EXECCOMMAND = 2;

		internal static int SERVERDATA_AUTH_RESPONSE = 2;

		internal static int SERVERDATA_RESPONSE_VALUE;

		internal static int SERVERDATA_CONSOLE_LOG = 4;

		public static void Initialize()
		{
			rcon.password = CommandLine.GetSwitch("-rcon.password", CommandLine.GetSwitch("+rcon.password", string.Empty));
			if (rcon.port != 0 && !(rcon.password == "password") && !(rcon.password == string.Empty))
			{
				UnityEngine.Debug.Log("RCon Started on " + rcon.port + " with password!");
				listener = new RConListener();
			}
		}

		public static void Shutdown()
		{
			if (listener != null)
			{
				listener.Shutdown();
				listener = null;
			}
		}

		public static void Update()
		{
			if (listener != null)
			{
				listener.Cycle();
			}
		}

		public static void BanIP(IPAddress addr, float seconds)
		{
			RCon.bannedAddresses.RemoveAll((BannedAddresses x) => x.addr == addr);
			BannedAddresses bannedAddresses = default(BannedAddresses);
			bannedAddresses.addr = addr;
			bannedAddresses.banTime = Time.realtimeSinceStartup + seconds;
		}

		public static bool IsBanned(IPAddress addr)
		{
			return bannedAddresses.Count((BannedAddresses x) => x.addr == addr && x.banTime > Time.realtimeSinceStartup) > 0;
		}
	}
}
