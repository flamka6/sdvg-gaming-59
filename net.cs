// DecompilerFi decompiler from Assembly-CSharp.dll class: net
[Factory("net")]
public class net : ConsoleSystem
{
	[Help("Turns on debug display of network visibility", "")]
	[Admin]
	public static bool visdebug;

	[Client]
	public static bool debug;

	[Client]
	[Admin]
	public static bool log;
}
