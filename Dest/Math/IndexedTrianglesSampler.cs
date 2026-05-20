// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.IndexedTrianglesSampler
using System;
using UnityEngine;

namespace Dest.Math
{
	public class IndexedTrianglesSampler : TrianglesSamplerBase
	{
		protected int[] _indices;

		public IndexedTrianglesSampler(Vector3[] vertices, int[] indices)
			: base(Rand.Instance)
		{
			_vertices = vertices;
			_indices = indices;
			Init();
		}

		public IndexedTrianglesSampler(Vector3[] vertices, int[] indices, Rand rand)
			: base(rand)
		{
			_vertices = vertices;
			_indices = indices;
			Init();
		}

		public IndexedTrianglesSampler(Mesh mesh)
			: base(Rand.Instance)
		{
			_vertices = mesh.vertices;
			_indices = mesh.GetIndices(0);
			Init();
		}

		public IndexedTrianglesSampler(Mesh mesh, Rand rand)
			: base(rand)
		{
			_vertices = mesh.vertices;
			_indices = mesh.GetIndices(0);
			Init();
		}

		protected void Init()
		{
			int num = _indices.Length / 3;
			_accum = new float[num];
			int num2 = _indices[0];
			Vector3 e = _vertices[_indices[1]] - _vertices[num2];
			Vector3 e2 = _vertices[_indices[2]] - _vertices[num2];
			_accum[0] = CalclTriangleArea(ref e, ref e2);
			for (int i = 1; i < num; i++)
			{
				int num3 = i * 3;
				num2 = _indices[num3];
				e = _vertices[_indices[num3 + 1]] - _vertices[num2];
				e2 = _vertices[_indices[num3 + 2]] - _vertices[num2];
				_accum[i] = _accum[i - 1] + CalclTriangleArea(ref e, ref e2);
			}
			_total = _accum[num - 1];
		}

		public Vector3 Sample()
		{
			int num = SampleIndex() * 3;
			return _rand.InTriangle(ref _vertices[_indices[num]], ref _vertices[_indices[num + 1]], ref _vertices[_indices[num + 2]]);
		}

		public Vector3[] SampleArray(int count)
		{
			Vector3[] array = new Vector3[count];
			for (int i = 0; i < count; i++)
			{
				int num = SampleIndex() * 3;
				array[i] = _rand.InTriangle(ref _vertices[_indices[num]], ref _vertices[_indices[num + 1]], ref _vertices[_indices[num + 2]]);
			}
			return array;
		}

		public Vector3[] SampleArray(int count, Vector2[] uvs, Texture2D sampleMap, float min = 0f, float max = 1f)
		{
			Vector3[] array = new Vector3[count];
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				int num2 = SampleIndex() * 3;
				int num3 = _indices[num2];
				int num4 = _indices[num2 + 1];
				int num5 = _indices[num2 + 2];
				Vector3 v = _vertices[num3];
				Vector3 v2 = _vertices[num4];
				Vector3 v3 = _vertices[num5];
				Vector3 vector = _rand.InTriangle(ref v, ref v2, ref v3);
				vector.Barycentric(ref v, ref v2, ref v3, out float u, out float v4, out float w);
				Vector2 vector2 = uvs[num3] * u + uvs[num4] * v4 + uvs[num5] * w;
				Color pixelBilinear = sampleMap.GetPixelBilinear(vector2.x, vector2.y);
				float r = pixelBilinear.r;
				if (min <= r && r <= max && _rand.NextFloat() < r)
				{
					array[num] = vector;
					num++;
				}
			}
			Vector3[] array2 = new Vector3[array.Length];
			Array.Copy(array, array2, array.Length);
			return array2;
		}
	}
}
