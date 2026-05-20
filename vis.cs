// DecompilerFi decompiler from Assembly-CSharp.dll class: vis
[Factory("vis")]
public class vis : ConsoleSystem
{
	[Help("Turns on debug display of attacks", "")]
	[Admin]
	[Client]
	public static bool attack;

	[Client]
	[Admin]
	[Help("Turns on debug display of metabolism", "")]
	public static bool metab;

	[Admin]
	[Help("Show trigger entries", "")]
	public static bool triggers;
}
