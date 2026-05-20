// DecompilerFi decompiler from Assembly-CSharp.dll class: ConsoleGlobalClient
[Factory("global")]
public class ConsoleGlobalClient : ConsoleSystem
{
	[Saved]
	[ClientInfo]
	[Help("If you're an admin this will enable god mode", "")]
	public static bool god;

	[Help("If you're an admin you can change your skin colour using this variable (0-1)", "")]
	[Saved]
	[ClientInfo]
	public static float skincol = -1f;

	[Help("If you're an admin you can change your skin texture using this variable (0-1)", "")]
	[ClientInfo]
	[Saved]
	public static float skintex = -1f;

	[ClientInfo]
	[Saved]
	[Help("If you're an admin you can change your head mesh using this variable (0-1)", "")]
	public static float skinmesh = -1f;
}
