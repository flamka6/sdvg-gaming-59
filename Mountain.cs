// DecompilerFi decompiler from Assembly-CSharp.dll class: Mountain
using UnityEngine;

public class Mountain : MonoBehaviour, INeedsToStartDisabled
{
	public TerrainData data;

	public float Fade = 10f;

	protected void OnDrawGizmosSelected()
	{
		if ((bool)data)
		{
			Vector3 size = data.size;
			Vector3 b = Vector3.up * (0.5f * Fade);
			Gizmos.color = new Color(1f, 1f, 1f, 0.5f);
			Gizmos.DrawCube(base.transform.position + b, new Vector3(size.x, Fade, size.z));
			Gizmos.DrawWireCube(base.transform.position + b, new Vector3(size.x, Fade, size.z));
		}
	}

	protected void Awake()
	{
		Vector3 size = data.size;
		Vector3 vector = size * 0.5f;
		Vector3 position = base.transform.position;
		float y = position.y;
		Vector3 vector2 = base.transform.TransformPoint(new Vector3(0f - vector.x, 0f, 0f - vector.z));
		Vector3 vector3 = base.transform.TransformPoint(new Vector3(vector.x, 0f, 0f - vector.z));
		Vector3 vector4 = base.transform.TransformPoint(new Vector3(0f - vector.x, 0f, vector.z));
		Vector3 vector5 = base.transform.TransformPoint(new Vector3(vector.x, 0f, vector.z));
		int num = TerrainMeta.HeightMap.Index(TerrainMeta.NormalizeX(Mathf.Min(vector2.x, vector3.x, vector4.x, vector5.x)));
		int num2 = TerrainMeta.HeightMap.Index(TerrainMeta.NormalizeZ(Mathf.Max(vector2.x, vector3.x, vector4.x, vector5.x)));
		int num3 = TerrainMeta.HeightMap.Index(TerrainMeta.NormalizeX(Mathf.Min(vector2.z, vector3.z, vector4.z, vector5.z)));
		int num4 = TerrainMeta.HeightMap.Index(TerrainMeta.NormalizeZ(Mathf.Max(vector2.z, vector3.z, vector4.z, vector5.z)));
		float num5 = 1f / (float)(TerrainMeta.HeightMap.res - 1);
		for (int i = num3; i <= num4; i++)
		{
			float normZ = (float)i * num5;
			for (int j = num; j <= num2; j++)
			{
				float normX = (float)j * num5;
				Vector3 position2 = new Vector3(TerrainMeta.DenormalizeX(normX), 0f, TerrainMeta.DenormalizeZ(normZ));
				Vector3 vector6 = base.transform.InverseTransformPoint(position2);
				float num6 = y + data.GetInterpolatedHeight((vector6.x + vector.x) / size.x, (vector6.z + vector.z) / size.z);
				float num7 = TerrainMeta.NormalizeY(num6);
				float height = TerrainMeta.HeightMap.GetHeight01(j, i);
				float opacity = Mathf.InverseLerp(y, y + Fade, num6);
				if (num7 > height)
				{
					TerrainMeta.HeightMap.SetHeight(j, i, num7, opacity);
				}
			}
		}
		UnityEngine.Object.Destroy(this);
	}
}
