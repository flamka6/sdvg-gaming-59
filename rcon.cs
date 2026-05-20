// DecompilerFi decompiler from Assembly-CSharp.dll class: rcon
[Factory("rcon")]
public class rcon : ConsoleSystem
{
	public static string password = string.Empty;

	[Admin]
	public static int port;

	[Admin]
	public static string ip = "127.0.0.1";
}
