// DecompilerFi decompiler from Assembly-CSharp.dll class: ConsoleStandard
using UnityEngine;

[Factory("global")]
public class ConsoleStandard : ConsoleSystem
{
	[Help("Prints something to the debug output", "string output")]
	[User]
	[Client]
	[Admin]
	public static void echo(Arg arg)
	{
		UnityEngine.Debug.Log(arg.ArgsStr);
	}
}
