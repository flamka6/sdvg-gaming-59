// DecompilerFi decompiler from Assembly-CSharp.dll class: GrassMesh
using System;
using UnityEngine;

[Serializable]
public class GrassMesh : SpawnFilter
{
	public GrassMeshType MeshType;

	public float Width = 1.5f;

	public float Height = 0.5f;

	public float WidthRandomness = 0.25f;

	public float HeightRandomness = 0.25f;

	public float ColorRandomness = 0.25f;

	public float ScaleMinimum = 0.5f;

	public float Twist = 0.3f;

	public float Skew = 1f;

	public float Extent = -0.5f;

	public float Offset = -0.01f;

	public int Vertices => (MeshType != 0) ? 8 : 12;

	public void Add(Vector3 pos, float scale, float lod, Vector3 normal, Color color, Rect uv, GrassMeshInfo res)
	{
		uint seed = pos.Seed();
		pos -= normal * Offset;
		float y = SeedRandom.Range(ref seed, 0, 360);
		float num = 1f + SeedRandom.Range(ref seed, 0f - WidthRandomness, WidthRandomness);
		float num2 = 1f + SeedRandom.Range(ref seed, 0f - HeightRandomness, HeightRandomness);
		float num3 = 1f + SeedRandom.Range(ref seed, 0f - ColorRandomness, ColorRandomness);
		Quaternion rotation = Quaternion.Euler(0f, y, 0f);
		rotation = TransformUtil.LookRotationForcedUp(rotation * Vector3.forward, normal);
		float num4 = num * scale;
		float num5 = num2 * scale;
		float num6 = num4 * Width * 0.5f / lod;
		float y2 = num5 * Height;
		float num7 = num6 * Skew;
		float num8 = num6 * Twist;
		float num9 = num6 * Extent;
		color.r *= num3;
		color.g *= num3;
		color.b *= num3;
		Color item = new Color(color.r, color.g, color.b, num5);
		Color item2 = new Color(color.r, color.g, color.b, 0f);
		switch (MeshType)
		{
		case GrassMeshType.Triangle:
		{
			Vector3 a = new Vector3(0f - num6, 0f, 0f - num6) * 0.7f;
			Vector3 a2 = new Vector3(num6, 0f, 0f - num6) * 0.7f;
			Vector3 a3 = new Vector3(0f, 0f, num6) * 0.7f;
			Vector3 b = new Vector3(0f, y2, 0f);
			Vector3 b2 = new Vector3(0f, 0f, 0f - num7);
			Vector3 b3 = new Vector3(0f - num7, 0f, num7) * 0.7f;
			Vector3 b4 = new Vector3(num7, 0f, num7) * 0.7f;
			Vector3 b5 = new Vector3(0f, 0f, num8);
			Vector3 b6 = new Vector3(num8, 0f, 0f - num8) * 0.7f;
			Vector3 b7 = new Vector3(0f - num8, 0f, 0f - num8) * 0.7f;
			Vector3 b8 = new Vector3(0f, 0f, 0f - num9);
			Vector3 b9 = new Vector3(0f - num9, 0f, num9) * 0.7f;
			Vector3 b10 = new Vector3(num9, 0f, num9) * 0.7f;
			res.triangles.Add(res.vertices.Count);
			res.triangles.Add(res.vertices.Count + 1);
			res.triangles.Add(res.vertices.Count + 2);
			res.triangles.Add(res.vertices.Count + 1);
			res.triangles.Add(res.vertices.Count + 2);
			res.triangles.Add(res.vertices.Count + 3);
			res.triangles.Add(res.vertices.Count + 4);
			res.triangles.Add(res.vertices.Count + 5);
			res.triangles.Add(res.vertices.Count + 6);
			res.triangles.Add(res.vertices.Count + 5);
			res.triangles.Add(res.vertices.Count + 6);
			res.triangles.Add(res.vertices.Count + 7);
			res.triangles.Add(res.vertices.Count + 8);
			res.triangles.Add(res.vertices.Count + 9);
			res.triangles.Add(res.vertices.Count + 10);
			res.triangles.Add(res.vertices.Count + 9);
			res.triangles.Add(res.vertices.Count + 10);
			res.triangles.Add(res.vertices.Count + 11);
			res.vertices.Add(pos + rotation * (a + b8));
			res.vertices.Add(pos + rotation * (a2 + b8));
			res.vertices.Add(pos + rotation * (a + b8 + b + b2 + b5));
			res.vertices.Add(pos + rotation * (a2 + b8 + b + b2 - b5));
			res.vertices.Add(pos + rotation * (a3 + b9));
			res.vertices.Add(pos + rotation * (a + b9));
			res.vertices.Add(pos + rotation * (a3 + b9 + b + b3 + b6));
			res.vertices.Add(pos + rotation * (a + b9 + b + b3 - b6));
			res.vertices.Add(pos + rotation * (a2 + b10));
			res.vertices.Add(pos + rotation * (a3 + b10));
			res.vertices.Add(pos + rotation * (a2 + b10 + b + b4 + b7));
			res.vertices.Add(pos + rotation * (a3 + b10 + b + b4 - b7));
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.uv.Add(new Vector2(uv.x, uv.y));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y));
			res.uv.Add(new Vector2(uv.x, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x, uv.y));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y));
			res.uv.Add(new Vector2(uv.x, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x, uv.y));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y));
			res.uv.Add(new Vector2(uv.x, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y + uv.height));
			res.colors.Add(item2);
			res.colors.Add(item2);
			res.colors.Add(item);
			res.colors.Add(item);
			res.colors.Add(item2);
			res.colors.Add(item2);
			res.colors.Add(item);
			res.colors.Add(item);
			res.colors.Add(item2);
			res.colors.Add(item2);
			res.colors.Add(item);
			res.colors.Add(item);
			break;
		}
		case GrassMeshType.Butterfly:
			res.triangles.Add(res.vertices.Count);
			res.triangles.Add(res.vertices.Count + 1);
			res.triangles.Add(res.vertices.Count + 2);
			res.triangles.Add(res.vertices.Count + 1);
			res.triangles.Add(res.vertices.Count + 2);
			res.triangles.Add(res.vertices.Count + 3);
			res.triangles.Add(res.vertices.Count + 4);
			res.triangles.Add(res.vertices.Count + 5);
			res.triangles.Add(res.vertices.Count + 6);
			res.triangles.Add(res.vertices.Count + 5);
			res.triangles.Add(res.vertices.Count + 6);
			res.triangles.Add(res.vertices.Count + 7);
			res.vertices.Add(pos + rotation * new Vector3(0f - num6, 0f, 0f - num9));
			res.vertices.Add(pos + rotation * new Vector3(num6, 0f, 0f - num9));
			res.vertices.Add(pos + rotation * new Vector3(0f - num6, y2, 0f - num9 - num7 + num8));
			res.vertices.Add(pos + rotation * new Vector3(num6, y2, 0f - num9 - num7 - num8));
			res.vertices.Add(pos + rotation * new Vector3(num6, 0f, num9));
			res.vertices.Add(pos + rotation * new Vector3(0f - num6, 0f, num9));
			res.vertices.Add(pos + rotation * new Vector3(num6, y2, num9 + num7 - num8));
			res.vertices.Add(pos + rotation * new Vector3(0f - num6, y2, num9 + num7 + num8));
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.uv.Add(new Vector2(uv.x, uv.y));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y));
			res.uv.Add(new Vector2(uv.x, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x, uv.y));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y));
			res.uv.Add(new Vector2(uv.x, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y + uv.height));
			res.colors.Add(item2);
			res.colors.Add(item2);
			res.colors.Add(item);
			res.colors.Add(item);
			res.colors.Add(item2);
			res.colors.Add(item2);
			res.colors.Add(item);
			res.colors.Add(item);
			break;
		case GrassMeshType.Cross:
			res.triangles.Add(res.vertices.Count);
			res.triangles.Add(res.vertices.Count + 1);
			res.triangles.Add(res.vertices.Count + 2);
			res.triangles.Add(res.vertices.Count + 1);
			res.triangles.Add(res.vertices.Count + 2);
			res.triangles.Add(res.vertices.Count + 3);
			res.triangles.Add(res.vertices.Count + 4);
			res.triangles.Add(res.vertices.Count + 5);
			res.triangles.Add(res.vertices.Count + 6);
			res.triangles.Add(res.vertices.Count + 5);
			res.triangles.Add(res.vertices.Count + 6);
			res.triangles.Add(res.vertices.Count + 7);
			res.vertices.Add(pos + rotation * new Vector3(0f - num6, 0f, 0f));
			res.vertices.Add(pos + rotation * new Vector3(num6, 0f, 0f));
			res.vertices.Add(pos + rotation * new Vector3(0f - num6, y2, num7 - num8));
			res.vertices.Add(pos + rotation * new Vector3(num6, y2, num7 + num8));
			res.vertices.Add(pos + rotation * new Vector3(0f, 0f, 0f - num6));
			res.vertices.Add(pos + rotation * new Vector3(0f, 0f, num6));
			res.vertices.Add(pos + rotation * new Vector3(num7 - num8, y2, 0f - num6));
			res.vertices.Add(pos + rotation * new Vector3(num7 + num8, y2, num6));
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.normals.Add(normal);
			res.uv.Add(new Vector2(uv.x, uv.y));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y));
			res.uv.Add(new Vector2(uv.x, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x, uv.y));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y));
			res.uv.Add(new Vector2(uv.x, uv.y + uv.height));
			res.uv.Add(new Vector2(uv.x + uv.width, uv.y + uv.height));
			res.colors.Add(item2);
			res.colors.Add(item2);
			res.colors.Add(item);
			res.colors.Add(item);
			res.colors.Add(item2);
			res.colors.Add(item2);
			res.colors.Add(item);
			res.colors.Add(item);
			break;
		}
	}
}
