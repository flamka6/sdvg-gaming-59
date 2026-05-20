// DecompilerFi decompiler from Assembly-CSharp.dll class: MeshInfo
using System;
using UnityEngine;

public class MeshInfo : ScriptableObject
{
	[Serializable]
	public struct Triangle
	{
		public Vector3 p0;

		public Vector3 p1;

		public Vector3 p2;

		public Vector3 n;

		public Triangle(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 n1, Vector3 n2, Vector3 n3)
		{
			this.p0 = p0;
			this.p1 = p1;
			this.p2 = p2;
			Vector3 normalized = Vector3.Cross(p1 - p0, p2 - p0).normalized;
			Vector3 rhs = 0.333333343f * (n1 + n2 + n3);
			n = ((!(Vector3.Dot(normalized, rhs) >= 0f)) ? (-normalized) : normalized);
		}

		public void DrawGizmos(Transform transform)
		{
			Vector3 vector = transform.TransformPoint(p0);
			Vector3 vector2 = transform.TransformPoint(p1);
			Vector3 vector3 = transform.TransformPoint(p2);
			Vector3 vector4 = 0.333333343f * (vector + vector2 + vector3);
			Vector3 a = transform.TransformDirection(n);
			Gizmos.DrawLine(vector, vector2);
			Gizmos.DrawLine(vector2, vector3);
			Gizmos.DrawLine(vector3, vector);
			Gizmos.DrawLine(vector4, vector4 + a * 0.25f);
			Gizmos.DrawSphere(vector4 + a * 0.25f, 0.025f);
		}

		public Vector3 ClosestPoint(Vector3 target)
		{
			try
			{
				if (Vector3.Dot(n, target - p0) <= 0f)
				{
					return target;
				}
				Vector3 rhs = p0 - target;
				Vector3 vector = p1 - p0;
				Vector3 vector2 = p2 - p0;
				float num = Vector3.Dot(vector, vector);
				float num2 = Vector3.Dot(vector, vector2);
				float num3 = Vector3.Dot(vector2, vector2);
				float num4 = Vector3.Dot(vector, rhs);
				float num5 = Vector3.Dot(vector2, rhs);
				float num6 = num * num3 - num2 * num2;
				float num7 = num2 * num5 - num3 * num4;
				float num8 = num2 * num4 - num * num5;
				if (num7 + num8 < num6)
				{
					if (num7 < 0f)
					{
						if (num8 < 0f)
						{
							if (num4 < 0f)
							{
								num7 = Mathf.Clamp01((0f - num4) / num);
								num8 = 0f;
							}
							else
							{
								num7 = 0f;
								num8 = Mathf.Clamp01((0f - num5) / num3);
							}
						}
						else
						{
							num7 = 0f;
							num8 = Mathf.Clamp01((0f - num5) / num3);
						}
					}
					else if (num8 < 0f)
					{
						num7 = Mathf.Clamp01((0f - num4) / num);
						num8 = 0f;
					}
					else
					{
						float num9 = 1f / num6;
						num7 *= num9;
						num8 *= num9;
					}
				}
				else if (num7 < 0f)
				{
					float num10 = num2 + num4;
					float num11 = num3 + num5;
					if (num11 > num10)
					{
						float num12 = num11 - num10;
						float num13 = num - 2f * num2 + num3;
						num7 = Mathf.Clamp01(num12 / num13);
						num8 = 1f - num7;
					}
					else
					{
						num8 = Mathf.Clamp01((0f - num5) / num3);
						num7 = 0f;
					}
				}
				else if (num8 < 0f)
				{
					if (num + num4 > num2 + num5)
					{
						float num14 = num3 + num5 - num2 - num4;
						float num15 = num - 2f * num2 + num3;
						num7 = Mathf.Clamp01(num14 / num15);
						num8 = 1f - num7;
					}
					else
					{
						num7 = Mathf.Clamp01((0f - num5) / num3);
						num8 = 0f;
					}
				}
				else
				{
					float num16 = num3 + num5 - num2 - num4;
					float num17 = num - 2f * num2 + num3;
					num7 = Mathf.Clamp01(num16 / num17);
					num8 = 1f - num7;
				}
				return p0 + num7 * vector + num8 * vector2;
				IL_0296:
				Vector3 result;
				return result;
			}
			finally
			{
			}
		}
	}

	public Mesh mesh;

	public float radius;

	public Bounds bounds = default(Bounds);

	public Triangle[] triangles;

	public void Refresh()
	{
		if (!(this.mesh == null))
		{
			Mesh mesh = this.mesh.ToConvexHull();
			Vector3[] vertices = mesh.vertices;
			int[] array = mesh.triangles;
			Vector3[] normals = mesh.normals;
			triangles = new Triangle[array.Length / 3];
			for (int i = 0; i < triangles.Length; i++)
			{
				Vector3 p = vertices[array[i * 3]];
				Vector3 p2 = vertices[array[i * 3 + 1]];
				Vector3 p3 = vertices[array[i * 3 + 2]];
				Vector3 n = normals[array[i * 3]];
				Vector3 n2 = normals[array[i * 3 + 1]];
				Vector3 n3 = normals[array[i * 3 + 2]];
				triangles[i] = new Triangle(p, p2, p3, n, n2, n3);
			}
			bounds = mesh.bounds;
			radius = bounds.extents.Max();
		}
	}

	public void DrawGizmos(Transform transform)
	{
		if (triangles != null)
		{
			Triangle[] array = triangles;
			for (int i = 0; i < array.Length; i++)
			{
				Triangle triangle = array[i];
				triangle.DrawGizmos(transform);
			}
		}
	}

	public Vector3 ClosestPoint(Transform transform, Vector3 target)
	{
		return ClosestPoint(transform, target, twoDimensional: false);
	}

	public Vector3 ClosestPoint(Transform transform, Vector3 target, bool twoDimensional)
	{
		if (triangles == null)
		{
			return transform.position;
		}
		target = transform.InverseTransformPoint(target);
		Vector3 position = Vector3.zero;
		float num = float.PositiveInfinity;
		Triangle[] array = triangles;
		for (int i = 0; i < array.Length; i++)
		{
			Triangle triangle = array[i];
			Vector3 vector = triangle.ClosestPoint(target);
			if (!(vector == target))
			{
				float num2 = 0f;
				num2 = ((!twoDimensional) ? (vector - target).sqrMagnitude : (vector - target).SqrMagnitudeXZ());
				if (num2 < num)
				{
					position = vector;
					num = num2;
				}
			}
		}
		if (num == float.PositiveInfinity || target.sqrMagnitude < num)
		{
			position = target;
		}
		Vector3 result = transform.TransformPoint(position);
		if (twoDimensional)
		{
			result.y = target.y;
		}
		return result;
	}

	public Vector3 ClosestPoint2D(Transform transform, Vector3 target)
	{
		return ClosestPoint(transform, target, twoDimensional: true);
	}
}
