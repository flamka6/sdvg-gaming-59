// DecompilerFi decompiler from Assembly-CSharp.dll class: AISense
using System;
using UnityEngine;

[Serializable]
public class AISense : NPCPart
{
	public LayerMask interestMask = default(LayerMask);

	public LayerMask occlusionMask = default(LayerMask);

	public float loseSeconds = 30f;

	public float loseDistance = 40f;

	public float viewDistance = 30f;

	public float hearDistance = 10f;

	public float fieldOfView = 120f;
}
