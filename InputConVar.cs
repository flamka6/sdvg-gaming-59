// DecompilerFi decompiler from Assembly-CSharp.dll class: InputConVar
[Factory("input")]
public class InputConVar : ConsoleSystem
{
	[Client]
	[Saved]
	public static bool flipy;

	[Client]
	[Saved]
	public static float sensitivity = 1f;

	[Saved]
	[Help("Amount of seconds USE should be held down for it to count as not just a press", "")]
	[Client]
	public static float holdtime = 0.2f;
}
