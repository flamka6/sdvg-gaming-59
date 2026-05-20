// DecompilerFi decompiler from Assembly-CSharp.dll class: MaterialList
using UnityEngine;

public class MaterialList : ScriptableObject
{
	public Material[] materials;

	public Material GetMaterial(float fDelta)
	{
		return materials[Mathf.Clamp(Mathf.FloorToInt(fDelta * (float)materials.Length), 0, materials.Length - 1)];
	}
}
