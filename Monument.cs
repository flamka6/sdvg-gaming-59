// DecompilerFi decompiler from Assembly-CSharp.dll class: Monument
using UnityEngine;

public class Monument : MonoBehaviour, INeedsToStartDisabled
{
	public TerrainData data;

	public float Fade = 20f;

	protected void OnDrawGizmosSelected()
	{
		if ((bool)data)
		{
			Vector3 size = data.size;
			float num = size.x * 0.5f;
			Gizmos.color = Color.white;
			GizmosUtil.DrawWireCircleY(base.transform.position, num);
			GizmosUtil.DrawWireCircleY(base.transform.position, num - Fade);
		}
	}

	protected void Awake()
	{
		Vector3 size = data.size;
		Vector3 vector = size * 0.5f;
		Vector3 position = base.transform.position;
		float y = position.y;
		float num = size.x * 0.5f;
		Vector3 vector2 = base.transform.TransformPoint(new Vector3(0f - vector.x, 0f, 0f - vector.z));
		Vector3 vector3 = base.transform.TransformPoint(new Vector3(vector.x, 0f, 0f - vector.z));
		Vector3 vector4 = base.transform.TransformPoint(new Vector3(0f - vector.x, 0f, vector.z));
		Vector3 vector5 = base.transform.TransformPoint(new Vector3(vector.x, 0f, vector.z));
		int num2 = TerrainMeta.HeightMap.Index(TerrainMeta.NormalizeX(Mathf.Min(vector2.x, vector3.x, vector4.x, vector5.x)));
		int num3 = TerrainMeta.HeightMap.Index(TerrainMeta.NormalizeZ(Mathf.Max(vector2.x, vector3.x, vector4.x, vector5.x)));
		int num4 = TerrainMeta.HeightMap.Index(TerrainMeta.NormalizeX(Mathf.Min(vector2.z, vector3.z, vector4.z, vector5.z)));
		int num5 = TerrainMeta.HeightMap.Index(TerrainMeta.NormalizeZ(Mathf.Max(vector2.z, vector3.z, vector4.z, vector5.z)));
		float num6 = 1f / (float)(TerrainMeta.HeightMap.res - 1);
		for (int i = num4; i <= num5; i++)
		{
			float normZ = (float)i * num6;
			for (int j = num2; j <= num3; j++)
			{
				float normX = (float)j * num6;
				Vector3 position2 = new Vector3(TerrainMeta.DenormalizeX(normX), 0f, TerrainMeta.DenormalizeZ(normZ));
				Vector3 v = base.transform.InverseTransformPoint(position2);
				float y2 = y + data.GetInterpolatedHeight((v.x + vector.x) / size.x, (v.z + vector.z) / size.z);
				float height = TerrainMeta.NormalizeY(y2);
				float opacity = Mathf.InverseLerp(num, num - Fade, v.Magnitude2D());
				TerrainMeta.HeightMap.SetHeight(j, i, height, opacity);
			}
		}
		UnityEngine.Object.Destroy(this);
	}
}
