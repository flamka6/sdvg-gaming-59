// DecompilerFi decompiler from Assembly-CSharp.dll class: BehaveExtension
using Behave.Runtime;

public static class BehaveExtension
{
	public static bool SetTickForward(this Tree tree, BLRust.ActionType action, TickForward tick)
	{
		return tree.SetTickForward((int)action, tick);
	}
}
