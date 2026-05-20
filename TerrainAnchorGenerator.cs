// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainAnchorGenerator
using UnityEngine;

public class TerrainAnchorGenerator : MonoBehaviour, IPrefabPreProcess
{
	public float PlacementRadius = 32f;

	public float PlacementFade = 16f;

	public float PlacementDistance = 8f;

	public float AnchorExtentsMin = 8f;

	public float AnchorExtentsMax = 16f;

	protected void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		GizmosUtil.DrawWireCircleY(base.transform.position, PlacementRadius);
		GizmosUtil.DrawWireCircleY(base.transform.position, PlacementRadius - PlacementFade);
	}

	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside)
	{
		UnityEngine.Object.Destroy(this);
	}
}
