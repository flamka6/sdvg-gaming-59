// DecompilerFi decompiler from Assembly-CSharp.dll class: MinMax
using System;
using UnityEngine;

[Serializable]
public class MinMax
{
	public float x;

	public float y = 1f;

	public float Random()
	{
		return UnityEngine.Random.Range(x, y);
	}
}
