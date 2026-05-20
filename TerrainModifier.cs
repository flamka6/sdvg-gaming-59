// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainModifier
using System;
using UnityEngine;

public abstract class TerrainModifier : PrefabAttribute
{
	public float Opacity = 1f;

	public float Radius;

	public float Fade;

	protected void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(1f, 1f, 1f, Opacity);
		Vector3 position = base.transform.position;
		Vector3 lossyScale = base.transform.lossyScale;
		GizmosUtil.DrawCircleY(position, lossyScale.y * Radius);
	}

	public void Apply(Vector3 pos, float scale)
	{
		Apply(pos, Opacity, scale * Radius, Fade);
	}

	protected abstract void Apply(Vector3 position, float opacity, float radius, float fade);

	protected override Type GetIndexedType()
	{
		return typeof(TerrainModifier);
	}
}
