// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.NonIndexedTrianglesSampler
using UnityEngine;

namespace Dest.Math
{
	public class NonIndexedTrianglesSampler : TrianglesSamplerBase
	{
		public NonIndexedTrianglesSampler(Vector3[] vertices)
			: base(Rand.Instance)
		{
			_vertices = vertices;
			Init();
		}

		public NonIndexedTrianglesSampler(Vector3[] vertices, Rand rand)
			: base(rand)
		{
			_vertices = vertices;
			Init();
		}

		public NonIndexedTrianglesSampler(Mesh mesh)
			: base(Rand.Instance)
		{
			_vertices = mesh.vertices;
			Init();
		}

		public NonIndexedTrianglesSampler(Mesh mesh, Rand rand)
			: base(rand)
		{
			_vertices = mesh.vertices;
			Init();
		}

		protected void Init()
		{
			int num = _vertices.Length / 3;
			_accum = new float[num];
			Vector3 e = _vertices[1] - _vertices[0];
			Vector3 e2 = _vertices[2] - _vertices[0];
			_accum[0] = CalclTriangleArea(ref e, ref e2);
			for (int i = 1; i < num; i++)
			{
				int num2 = i * 3;
				e = _vertices[num2 + 1] - _vertices[num2];
				e2 = _vertices[num2 + 2] - _vertices[num2];
				_accum[i] = _accum[i - 1] + CalclTriangleArea(ref e, ref e2);
			}
			_total = _accum[num - 1];
		}

		public Vector3 Sample()
		{
			int num = SampleIndex() * 3;
			return _rand.InTriangle(ref _vertices[num], ref _vertices[num + 1], ref _vertices[num + 2]);
		}

		public Vector3[] SampleArray(int count)
		{
			Vector3[] array = new Vector3[count];
			for (int i = 0; i < count; i++)
			{
				int num = SampleIndex() * 3;
				array[i] = _rand.InTriangle(ref _vertices[num], ref _vertices[num + 1], ref _vertices[num + 2]);
			}
			return array;
		}
	}
}
