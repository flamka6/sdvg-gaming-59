// DecompilerFi decompiler from Assembly-CSharp.dll class: NPCDiet
using System;

[Serializable]
public class NPCDiet : NPCPart
{
	public bool hunter;

	public bool forager = true;

	public float forageRange = 100f;

	public SpawnFilter forageFilter;

	public float forageDuration = 3f;

	public float caloriesForagedPerDay = 1000f;
}
