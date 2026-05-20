// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.TrianglesSamplerBase
using UnityEngine;

namespace Dest.Math
{
	public class TrianglesSamplerBase : WeightedSampler
	{
		protected Vector3[] _vertices;

		protected TrianglesSamplerBase(Rand rand)
			: base(rand)
		{
		}

		protected float CalclTriangleArea(ref Vector3 e0, ref Vector3 e1)
		{
			float num = e0.y * e1.z - e0.z * e1.y;
			float num2 = e0.z * e1.x - e0.x * e1.z;
			float num3 = e0.x * e1.y - e0.y * e1.x;
			return 0.5f * Mathf.Sqrt(num * num + num2 * num2 + num3 * num3);
		}
	}
}
