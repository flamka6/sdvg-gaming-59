// DecompilerFi decompiler from Assembly-CSharp.dll class: GarbageCollect
using System;
using UnityEngine;

[Factory("gc")]
public class GarbageCollect : ConsoleSystem
{
	[Client]
	[Admin]
	public static void collect()
	{
		GC.Collect();
		Resources.UnloadUnusedAssets();
	}
}
