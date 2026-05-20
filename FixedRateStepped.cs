// DecompilerFi decompiler from Assembly-CSharp.dll class: FixedRateStepped
using UnityEngine;

public class FixedRateStepped
{
	public float rate = 0.1f;

	public int maxSteps = 3;

	internal float nextCall;

	public bool ShouldStep()
	{
		if (nextCall > Time.realtimeSinceStartup)
		{
			return false;
		}
		if (nextCall == 0f)
		{
			nextCall = Time.realtimeSinceStartup;
		}
		if (nextCall + rate * (float)maxSteps < Time.realtimeSinceStartup)
		{
			nextCall = Time.realtimeSinceStartup - rate * (float)maxSteps;
		}
		nextCall += rate;
		return true;
	}
}
