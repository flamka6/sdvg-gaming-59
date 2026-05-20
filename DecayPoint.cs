// DecompilerFi decompiler from Assembly-CSharp.dll class: DecayPoint
using System;
using UnityEngine;

public class DecayPoint : PrefabAttribute
{
	[Tooltip("If this point is occupied this will take this % off the power of the decay")]
	public float protection = 0.25f;

	public float radius = 0.1f;

	protected override Type GetIndexedType()
	{
		return typeof(DecayPoint);
	}
}
