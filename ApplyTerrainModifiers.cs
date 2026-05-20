// DecompilerFi decompiler from Assembly-CSharp.dll class: ApplyTerrainModifiers
using UnityEngine;

public class ApplyTerrainModifiers : MonoBehaviour, INeedsToStartDisabled
{
	protected void Awake()
	{
		BaseEntity component = GetComponent<BaseEntity>();
		TerrainModifier[] modifiers = null;
		if (component.isClient)
		{
			modifiers = PrefabAttribute.client.FindAll<TerrainModifier>(component.prefabID);
		}
		base.transform.ApplyTerrainModifiers(modifiers);
		UnityEngine.Object.Destroy(this);
	}
}
