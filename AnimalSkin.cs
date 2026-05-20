// DecompilerFi decompiler from Assembly-CSharp.dll class: AnimalSkin
using UnityEngine;

public class AnimalSkin : MonoBehaviour
{
	public SkinnedMeshRenderer[] animalMesh;

	public AnimalMultiSkin[] animalSkins;

	private void Start()
	{
		int iSkin = Mathf.FloorToInt(UnityEngine.Random.Range(0, animalSkins.Length));
		ChangeSkin(iSkin);
	}

	public void ChangeSkin(int iSkin)
	{
		if (animalSkins.Length <= 0)
		{
			return;
		}
		iSkin = Mathf.Clamp(iSkin, 0, animalSkins.Length - 1);
		SkinnedMeshRenderer[] array = animalMesh;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
		{
			Material[] sharedMaterials = skinnedMeshRenderer.sharedMaterials;
			if (sharedMaterials != null)
			{
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					sharedMaterials[j] = animalSkins[iSkin].multiSkin[j];
				}
				skinnedMeshRenderer.sharedMaterials = sharedMaterials;
			}
		}
	}

	public void OnValidate()
	{
		SkinnedMeshRenderer[] array = animalMesh;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
		{
			if (skinnedMeshRenderer == null)
			{
				UnityEngine.Debug.LogWarning("AnimalSkin: Invalid Mesh ", base.gameObject);
			}
			else if (skinnedMeshRenderer.sharedMaterials == null)
			{
				UnityEngine.Debug.LogWarning("AnimalSkin: Has no materials " + skinnedMeshRenderer, base.gameObject);
			}
		}
	}
}
