// DecompilerFi decompiler from Assembly-CSharp.dll class: ConstructionSkin
using UnityEngine;

public class ConstructionSkin : BasePrefab
{
	public BuildingBlock buildingBlock;

	public BuildingGrade.Enum buildingGrade;

	internal ConstructionRenderer[] rendererlist;

	public void UpdateHealthOverlay(float healthDelta)
	{
		if (rendererlist == null)
		{
			rendererlist = GetComponentsInChildren<ConstructionRenderer>(includeInactive: true);
		}
		ConstructionRenderer[] array = rendererlist;
		foreach (ConstructionRenderer constructionRenderer in array)
		{
			constructionRenderer.UpdateHealthOverlay(healthDelta);
		}
	}

	private void OnValidate()
	{
		base.gameObject.SetLayerRecursive("Construction Skin");
	}
}
