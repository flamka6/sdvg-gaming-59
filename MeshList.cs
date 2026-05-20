// DecompilerFi decompiler from Assembly-CSharp.dll class: MeshList
using UnityEngine;

public class MeshList : ScriptableObject
{
	public Mesh[] meshes;

	public SkinnedMeshRenderer[] skinnedmeshes;

	public Mesh GetMesh(float fDelta)
	{
		return meshes[Mathf.Clamp(Mathf.FloorToInt(fDelta * (float)meshes.Length), 0, meshes.Length - 1)];
	}

	public SkinnedMeshRenderer GetSkinnedMesh(float fDelta)
	{
		return skinnedmeshes[Mathf.Clamp(Mathf.FloorToInt(fDelta * (float)skinnedmeshes.Length), 0, skinnedmeshes.Length - 1)];
	}
}
