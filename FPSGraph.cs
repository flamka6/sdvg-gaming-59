// DecompilerFi decompiler from Assembly-CSharp.dll class: FPSGraph
using UnityEngine;

public class FPSGraph : Graph
{
	protected override float GetValue()
	{
		return 1f / Time.deltaTime;
	}

	protected override Color GetColor(float value)
	{
		return (value < 10f) ? Color.red : ((!(value < 30f)) ? Color.green : Color.yellow);
	}
}
