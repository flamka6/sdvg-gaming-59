// DecompilerFi decompiler from Assembly-CSharp.dll class: lerp
using UnityEngine;

[Factory("client")]
public class lerp : ConsoleSystem
{
	[Client]
	public static bool enabled = true;

	internal static float _lerpDelay = 0.1f;

	[Client]
	[Saved]
	public static float lerpDelay
	{
		get
		{
			return _lerpDelay;
		}
		set
		{
			_lerpDelay = Mathf.Clamp(value, 0.05f, 0.15f);
		}
	}
}
