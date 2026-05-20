// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerModelSkin
using UnityEngine;

public class PlayerModelSkin : MonoBehaviour
{
	public MaterialList materialList;

	public MeshList headMeshList;

	public SkinnedMeshRenderer targetMeshRenderer;

	public void Setup(float materialNum, float meshNum)
	{
		SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			Material[] sharedMaterials = skinnedMeshRenderer.sharedMaterials;
			sharedMaterials[0] = materialList.GetMaterial(materialNum);
			skinnedMeshRenderer.sharedMaterials = sharedMaterials;
		}
		if ((bool)targetMeshRenderer)
		{
			SkinnedMeshRenderer skinnedMesh = headMeshList.GetSkinnedMesh(meshNum);
			targetMeshRenderer.sharedMesh = skinnedMesh.sharedMesh;
			targetMeshRenderer.bones = skinnedMesh.bones;
		}
	}
}
