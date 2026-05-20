// DecompilerFi decompiler from Assembly-CSharp.dll class: server
[Factory("server")]
public class server : ConsoleSystem
{
	[Admin]
	public static string ip = string.Empty;

	[Admin]
	public static int port = 28015;

	[Admin]
	public static int maxplayers = 500;

	[Admin]
	public static string hostname = "My Untitled Rust Server";

	[Admin]
	public static string identity = "my_server_identity";

	[Admin]
	public static string level = "Procedural Map";

	[Admin]
	public static int seed;

	[Admin]
	public static int worldsize;

	[Admin]
	public static int saveinterval = 300;

	[Admin]
	public static bool secure = true;

	[Admin]
	public static int tickrate = 10;

	[Admin]
	public static int entityrate = 16;

	[Admin]
	public static bool official;

	[Admin]
	public static bool globalchat = true;

	[Admin]
	public static bool stability = true;

	[Admin]
	public static bool radiation = true;

	[Admin]
	public static float npctickrate = 5f;

	[Admin]
	public static float itemdespawn = 120f;

	[Admin]
	public static float aihandlerms = 50f;

	[Help("Max amount of unacknowledged messages before we assume we're congested", "")]
	[Admin]
	public static int maxunack = 4;

	public static float TickDelta()
	{
		return 1f / (float)tickrate;
	}

	public static float NPCTickDelta()
	{
		return 1f / npctickrate;
	}

	public static float TickTime(uint tick)
	{
		return (float)((double)TickDelta() * (double)tick);
	}
}
