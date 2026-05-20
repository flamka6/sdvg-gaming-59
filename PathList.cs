// DecompilerFi decompiler from Assembly-CSharp.dll class: PathList
using System;
using System.Collections.Generic;
using UnityEngine;

public class PathList
{
	public enum Side
	{
		Both,
		Left,
		Right,
		Any
	}

	[Serializable]
	public class SideObject
	{
		public string Folder;

		public SpawnFilter Filter;

		public Side Side;

		public float Density = 1f;

		public float Distance = 25f;
	}

	[Serializable]
	public class PathObject
	{
		public string Folder;

		public SpawnFilter Filter;

		public float Density = 1f;

		public float Distance = 5f;

		public float Dithering = 5f;
	}

	[Serializable]
	public class SourceObject
	{
		public string Folder;

		public SpawnFilter Filter;
	}

	[Serializable]
	public class BridgeObject
	{
		public string Folder;

		public float Distance = 10f;

		public float Height = 10f;

		public float Thickness = 2f;

		public float Padding = 2f;
	}

	public List<Vector3> Points = new List<Vector3>();

	public bool IsEmpty => Points.Count == 0;

	public Vector3 StartPoint => Points[0];

	public Vector3 EndPoint => Points[Points.Count - 1];

	public Vector3 StartDirection => (Points[1] - Points[0]).normalized;

	public void SpawnSide(ref uint seed, SideObject obj, float offset)
	{
		if (Points.Count < 2)
		{
			return;
		}
		Prefab[] array = Prefab.Load("autospawn/" + obj.Folder);
		if (array == null || array.Length == 0)
		{
			return;
		}
		Side side = obj.Side;
		SpawnFilter filter = obj.Filter;
		float density = obj.Density;
		float distance = obj.Distance;
		TerrainHeightMap heightMap = TerrainMeta.HeightMap;
		Quaternion rotation = Quaternion.Euler(0f, 90f, 0f);
		float[] array2 = new float[2]
		{
			0f - offset,
			offset
		};
		int num = 0;
		Vector3 b = Points[0];
		for (int i = 1; i < Points.Count - 1; i++)
		{
			Vector3 vector = Points[i];
			Vector3 vector2 = Points[i - 1];
			Vector3 vector3 = Points[i + 1];
			float magnitude = (vector - b).magnitude;
			if (magnitude < distance)
			{
				continue;
			}
			Vector3 v = (vector - b) / magnitude;
			Vector2 normalized = new Vector2(vector3.x - vector2.x, vector3.z - vector2.z).normalized;
			Vector3 point = new Vector3(normalized.x, 0f, normalized.y);
			Vector3 vector4 = rotation * point;
			for (int j = 0; j < array2.Length; j++)
			{
				if (density < SeedRandom.Value(ref seed))
				{
					continue;
				}
				int num2 = (num + j) % array2.Length;
				if ((side == Side.Left && num2 != 0) || (side == Side.Right && num2 != 1))
				{
					continue;
				}
				float num3 = array2[num2];
				float num4 = TerrainMeta.NormalizeX(vector.x + vector4.x * num3);
				float num5 = TerrainMeta.NormalizeZ(vector.z + vector4.z * num3);
				if (!(filter.GetFactor(num4, num5) < SeedRandom.Value(ref seed)))
				{
					float height = heightMap.GetHeight01(num4, num5);
					Prefab random = array.GetRandom(ref seed);
					Vector3 pos = TerrainMeta.Denormalize(new Vector3(num4, height, num5));
					Quaternion rot = Quaternion.LookRotation(v.XZ3D());
					Vector3 scale = random.Object.transform.localScale;
					random.ApplyDecorComponents(ref pos, ref rot, ref scale);
					GameObject gameObject = random.Spawn(pos, rot, scale);
					num = num2;
					if (side == Side.Any)
					{
						break;
					}
				}
			}
			b = vector;
		}
	}

	public void SpawnAlong(ref uint seed, PathObject obj)
	{
		if (Points.Count < 2)
		{
			return;
		}
		Prefab[] array = Prefab.Load("autospawn/" + obj.Folder);
		if (array == null || array.Length == 0)
		{
			return;
		}
		SpawnFilter filter = obj.Filter;
		float density = obj.Density;
		float distance = obj.Distance;
		float dithering = obj.Dithering;
		TerrainHeightMap heightMap = TerrainMeta.HeightMap;
		Vector3 b = Points[0];
		for (int i = 1; i < Points.Count - 1; i++)
		{
			Vector3 vector = Points[i];
			float magnitude = (vector - b).magnitude;
			if (!(magnitude < distance) && !(density < SeedRandom.Value(ref seed)))
			{
				Vector3 v = (vector - b) / magnitude;
				Prefab random = array.GetRandom(ref seed);
				Vector3 pos = vector;
				Quaternion rot = Quaternion.LookRotation(v.XZ3D());
				Vector3 scale = random.Object.transform.localScale;
				pos.x += SeedRandom.Range(ref seed, 0f - dithering, dithering);
				pos.z += SeedRandom.Range(ref seed, 0f - dithering, dithering);
				float normX = TerrainMeta.NormalizeX(pos.x);
				float normZ = TerrainMeta.NormalizeZ(pos.z);
				if (!(filter.GetFactor(normX, normZ) < SeedRandom.Value(ref seed)))
				{
					pos.y = heightMap.GetHeight(normX, normZ);
					random.ApplyDecorComponents(ref pos, ref rot, ref scale);
					GameObject gameObject = random.Spawn(pos, rot);
					b = vector;
				}
			}
		}
	}

	public void SpawnBridge(ref uint seed, BridgeObject obj)
	{
		if (Points.Count < 2)
		{
			return;
		}
		Prefab[] array = Prefab.Load("autospawn/" + obj.Folder);
		if (array == null || array.Length == 0)
		{
			return;
		}
		TerrainTopologyMap topologyMap = TerrainMeta.TopologyMap;
		TerrainHeightMap heightMap = TerrainMeta.HeightMap;
		Vector3 startPoint = StartPoint;
		Vector3 endPoint = EndPoint;
		Vector3 a = endPoint - startPoint;
		float magnitude = a.magnitude;
		Vector3 vector = a / magnitude;
		float num = 1.5f * obj.Distance;
		float num2 = magnitude / obj.Distance;
		int num3 = Mathf.RoundToInt(num2);
		float num4 = 0.5f * (num2 - (float)num3);
		Vector3 vector2 = obj.Distance * vector;
		Vector3 vector3 = startPoint + (0.5f + num4) * vector2;
		Quaternion rot = Quaternion.LookRotation(vector);
		heightMap.SetHeight(startPoint + num4 * vector2, 1f, num, num);
		heightMap.SetHeight(endPoint - num4 * vector2, 1f, num, num);
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < num3; i++)
		{
			float num5 = Mathf.Max(0f, heightMap.GetHeight(vector3));
			if (num5 < vector3.y || topologyMap.GetTopology(vector3, 246144))
			{
				list.Add(vector3);
				vector3 += vector2;
				continue;
			}
			return;
		}
		for (int j = 0; j < list.Count; j++)
		{
			vector3 = list[j];
			float height = heightMap.GetHeight(vector3);
			GameObject gameObject = array.GetRandom(ref seed).Spawn(vector3, rot);
			topologyMap.AddTopology(vector3, 8192, obj.Distance, 1f);
			float num6 = Mathf.Min((vector3 - startPoint).magnitude, (vector3 - endPoint).magnitude);
			if (num6 > obj.Distance)
			{
				float num7 = Mathf.Min(num6, num);
				float num8 = vector3.y - obj.Thickness - obj.Height;
				float num9 = vector3.y - obj.Thickness - obj.Padding;
				if (height < num8)
				{
					heightMap.RaiseHeight(new Vector3(vector3.x, num8, vector3.z), 1f, num7, num7);
				}
				if (height > num9)
				{
					heightMap.LowerHeight(new Vector3(vector3.x, num9, vector3.z), 1f, num7, num7);
				}
			}
		}
	}

	public void SpawnSource(ref uint seed, SourceObject obj)
	{
		if (Points.Count >= 2)
		{
			Prefab[] array = Prefab.Load("autospawn/" + obj.Folder);
			if (array != null && array.Length != 0)
			{
				Vector3 startPoint = StartPoint;
				Quaternion rot = Quaternion.LookRotation(StartDirection);
				GameObject gameObject = array.GetRandom(ref seed).Spawn(startPoint, rot);
			}
		}
	}

	public Mesh CreateMesh(float radius, float offset)
	{
		if (Points.Count < 2)
		{
			return null;
		}
		int capacity = Points.Count * 2;
		int capacity2 = Points.Count * 3 - 3;
		List<Vector3> list = new List<Vector3>(capacity);
		List<Color> list2 = new List<Color>(capacity);
		List<Vector2> list3 = new List<Vector2>(capacity);
		List<Vector4> list4 = new List<Vector4>(capacity);
		List<int> list5 = new List<int>(capacity2);
		TerrainHeightMap heightMap = TerrainMeta.HeightMap;
		Quaternion rotation = Quaternion.Euler(0f, 90f, 0f);
		float num = 1f / (2f * radius);
		float num2 = 2f;
		Vector2 item = new Vector2(0f, 0f);
		Vector2 item2 = new Vector2(1f, 0f);
		Vector3 b = Vector3.zero;
		Vector3 b2 = Vector3.zero;
		Vector3 rhs = Vector3.zero;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < Points.Count; i++)
		{
			Vector3 vector = Points[i];
			Vector3 a = Points[Mathf.Min(i + 10, Points.Count - 1)];
			Vector3 b3 = Points[Mathf.Max(i - 10, 0)];
			Vector3 normalized = (a - b3).XZ3D().normalized;
			Vector3 vector2 = rotation * normalized;
			Vector4 item3 = new Vector4(vector2.x, vector2.y, vector2.z, 1f);
			Vector3 vector3 = new Vector3(vector.x - vector2.x * radius, 0f, vector.z - vector2.z * radius);
			vector3.y = Mathf.Min(vector.y, heightMap.GetHeight(vector3)) + offset;
			Vector3 vector4 = (vector3 - b).XZ3D();
			float num5 = 0.5f * vector4.Magnitude2D();
			Vector3 vector5 = new Vector3(vector.x + vector2.x * radius, 0f, vector.z + vector2.z * radius);
			vector5.y = Mathf.Min(vector.y, heightMap.GetHeight(vector5)) + offset;
			Vector3 vector6 = (vector5 - b2).XZ3D();
			float num6 = 0.5f * vector6.Magnitude2D();
			bool flag = i == 0;
			bool flag2 = i == Points.Count - 1 || (vector3.y <= 0f && vector5.y <= 0f);
			if (flag || flag2 || (num5 > num2 && Vector3.Dot(vector4, rhs) > 0f))
			{
				if (!flag)
				{
					item.y += num5 * num;
				}
				list3.Add(item);
				list2.Add(Color.white);
				list.Add(vector3);
				list4.Add(item3);
				int num7 = list.Count - 1;
				if (!flag)
				{
					list5.Add(num7);
					list5.Add(num4);
					list5.Add(num3);
				}
				num3 = num7;
				b = vector3;
				rhs = normalized;
			}
			if (flag || flag2 || (num6 > num2 && Vector3.Dot(vector6, rhs) > 0f))
			{
				if (!flag)
				{
					item2.y += num6 * num;
				}
				list3.Add(item2);
				list2.Add(Color.white);
				list.Add(vector5);
				list4.Add(item3);
				int num8 = list.Count - 1;
				if (!flag)
				{
					list5.Add(num8);
					list5.Add(num4);
					list5.Add(num3);
				}
				num4 = num8;
				b2 = vector5;
				rhs = normalized;
			}
			if (flag2)
			{
				break;
			}
		}
		list2[0] = new Color(1f, 1f, 1f, 0f);
		list2[1] = new Color(1f, 1f, 1f, 0f);
		list2[num3] = new Color(1f, 1f, 1f, 0f);
		list2[num4] = new Color(1f, 1f, 1f, 0f);
		Mesh mesh = new Mesh();
		mesh.vertices = list.ToArray();
		mesh.colors = list2.ToArray();
		mesh.uv = list3.ToArray();
		mesh.triangles = list5.ToArray();
		mesh.RecalculateNormals();
		mesh.tangents = list4.ToArray();
		mesh.Optimize();
		return mesh;
	}
}
