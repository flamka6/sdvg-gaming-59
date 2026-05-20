// DecompilerFi decompiler from Assembly-CSharp.dll class: WaterLevel
using UnityEngine;

public static class WaterLevel
{
	public static float Factor(Collider other)
	{
		if (!TerrainMeta.WaterMap)
		{
			return 0f;
		}
		Bounds bounds = other.bounds;
		float height = TerrainMeta.WaterMap.GetHeight(bounds.center);
		Vector3 min = bounds.min;
		float y = min.y;
		Vector3 max = bounds.max;
		return Mathf.InverseLerp(y, max.y, height);
	}

	public static bool Test(Vector3 vPos)
	{
		if (!TerrainMeta.WaterMap)
		{
			return false;
		}
		return vPos.y <= TerrainMeta.WaterMap.GetHeight(vPos);
	}
}
