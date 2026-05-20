// DecompilerFi decompiler from Assembly-CSharp.dll class: AIHandler
using System;
using System.Collections.Generic;

public class AIHandler : SingletonComponent<AIHandler>
{
	internal static List<Action> Ticks = new List<Action>();
}
