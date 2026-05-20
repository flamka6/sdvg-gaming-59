// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainAnchor
using System;
using UnityEngine;

public class TerrainAnchor : PrefabAttribute
{
	public float Extents = 1f;

	protected void OnDrawGizmosSelected()
	{
		Gizmos.DrawLine(base.transform.position - Vector3.up * Extents, base.transform.position + Vector3.up * Extents);
	}

	public void Apply(out float min, out float max, Vector3 pos)
	{
		float height = TerrainMeta.HeightMap.GetHeight(pos);
		min = height - Extents;
		max = height + Extents;
	}

	protected override Type GetIndexedType()
	{
		return typeof(TerrainAnchor);
	}
}
