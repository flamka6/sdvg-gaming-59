// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainAnchorEx
using UnityEngine;

public static class TerrainAnchorEx
{
	public static bool ApplyTerrainAnchors(this Transform transform, TerrainAnchor[] anchors, ref Vector3 pos, Quaternion rot, Vector3 scale)
	{
		if (anchors.Length <= 0)
		{
			return true;
		}
		float num = float.MinValue;
		float num2 = float.MaxValue;
		foreach (TerrainAnchor terrainAnchor in anchors)
		{
			Vector3 point = Vector3.Scale(terrainAnchor.worldPosition, scale);
			Vector3 vector = pos + rot * point;
			if (TerrainMeta.OutOfBounds(vector))
			{
				return false;
			}
			terrainAnchor.Apply(out float min, out float max, vector);
			num = Mathf.Max(num, min - point.y);
			num2 = Mathf.Min(num2, max - point.y);
			if (num2 < num)
			{
				return false;
			}
		}
		pos.y = (num + num2) * 0.5f;
		return true;
	}

	public static void ApplyTerrainAnchors(this Transform transform, TerrainAnchor[] anchors)
	{
		Vector3 pos = transform.position;
		transform.ApplyTerrainAnchors(anchors, ref pos, transform.rotation, transform.lossyScale);
		transform.position = pos;
	}
}
