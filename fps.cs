// DecompilerFi decompiler from Assembly-CSharp.dll class: fps
using UnityEngine;

[Factory("fps")]
public class fps : ConsoleSystem
{
	[Admin]
	[Client]
	[Help("The maximum number of frames to render per second", "")]
	public static int limit
	{
		get
		{
			return Application.targetFrameRate;
		}
		set
		{
			Application.targetFrameRate = value;
		}
	}
}
