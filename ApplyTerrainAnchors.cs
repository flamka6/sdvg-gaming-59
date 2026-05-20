// DecompilerFi decompiler from Assembly-CSharp.dll class: ApplyTerrainAnchors
using UnityEngine;

public class ApplyTerrainAnchors : MonoBehaviour, INeedsToStartDisabled
{
	protected void Awake()
	{
		BaseEntity component = GetComponent<BaseEntity>();
		TerrainAnchor[] anchors = null;
		if (component.isClient)
		{
			anchors = PrefabAttribute.client.FindAll<TerrainAnchor>(component.prefabID);
		}
		base.transform.ApplyTerrainAnchors(anchors);
		UnityEngine.Object.Destroy(this);
	}
}
