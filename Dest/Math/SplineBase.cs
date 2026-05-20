// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.SplineBase
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dest.Math
{
	public abstract class SplineBase : MonoBehaviour
	{
		[Serializable]
		protected class ItemData
		{
			private const int SegmentCount = 10;

			private const int SegmentCountPlus1 = 11;

			private const float DeltaTime = 0.1f;

			public Vector3 Position;

			public Vector3 A;

			public Vector3 B;

			public Vector3 C;

			public Vector3 D;

			public float Length;

			public float AccumulatedLength;

			public Vector3[] RenderPoints;

			public bool EnsureRenderPointsValidity()
			{
				if (RenderPoints == null)
				{
					RenderPoints = new Vector3[11];
					return true;
				}
				if (RenderPoints.Length != 11)
				{
					RenderPoints = new Vector3[11];
					return true;
				}
				return false;
			}

			public void UpdateRenderPoints()
			{
				float num = 0f;
				for (int i = 0; i <= 10; i++)
				{
					RenderPoints[i] = EvalPosition(num);
					num += 0.1f;
				}
			}

			public Vector3 EvalPosition(float t)
			{
				return A + t * (B + t * (C + t * D));
			}

			public Vector3 EvalFirstDerivative(float t)
			{
				return B + t * (C * 2f + D * (3f * t));
			}

			public Vector3 EvalSecondDerivative(float t)
			{
				return 2f * C + 6f * t * D;
			}

			public Vector3 EvalThirdDerivative(float t)
			{
				return 6f * D;
			}

			public float EvalSpeed(float t)
			{
				return (B + t * (C * 2f + D * (3f * t))).magnitude;
			}

			public Vector3 EvalTangent(float t)
			{
				return (B + t * (C * 2f + D * (3f * t))).normalized;
			}

			public float EvalLength()
			{
				return Integrator.GaussianQuadrature(EvalSpeed, 0f, 1f);
			}

			public float EvalLength(float t0, float t1)
			{
				return Integrator.GaussianQuadrature(EvalSpeed, t0, t1);
			}

			public float ProcessLength(float currentLength)
			{
				Length = EvalLength();
				AccumulatedLength = currentLength + Length;
				return AccumulatedLength;
			}
		}

		protected class ArcLengthParametrization
		{
			public float[] sSample;

			public float[] tSample;

			public float[] tsSlope;

			public float L;

			public float GetApproximateTimeParameter(float s)
			{
				if (s <= 0f)
				{
					return 0f;
				}
				if (s >= L)
				{
					return 1f;
				}
				int num = Array.BinarySearch(sSample, s);
				if (num < 0)
				{
					num = ~num;
				}
				return tSample[num - 1] + tsSlope[num] * (s - sSample[num - 1]);
			}
		}

		private static Vector3 RenderPointSize = new Vector3(0.1f, 0.1f, 0.1f);

		protected ArcLengthParametrization _parametrization;

		[SerializeField]
		protected List<ItemData> _data = new List<ItemData>();

		[SerializeField]
		protected SplineTypes _type;

		[SerializeField]
		protected bool _recalcSegmentsLength = true;

		[SerializeField]
		protected Color _renderColor = Color.white;

		[SerializeField]
		protected SplinePlaneTypes _creationPlane;

		protected int SegmentCount => (_type != 0) ? _data.Count : (_data.Count - 1);

		public int VertexCount => _data.Count;

		public bool Valid => _data.Count > 1;

		public abstract SplineTypes SplineType
		{
			get;
			set;
		}

		private void Awake()
		{
			PrepareForRuntime();
		}

		protected void GetSegmentIndexAndTime(float time, out int segmentIndex, out float segmentTime)
		{
			if (time <= 0f)
			{
				segmentIndex = 0;
				segmentTime = 0f;
				return;
			}
			if (time >= 1f)
			{
				segmentIndex = SegmentCount - 1;
				segmentTime = 1f;
				return;
			}
			float num = SegmentCount;
			segmentIndex = (int)(num * time);
			float num2 = 1f / num;
			segmentTime = (time - (float)segmentIndex * num2) / num2;
		}

		protected void PrepareForRuntime()
		{
			int i = 0;
			for (int count = _data.Count; i < count; i++)
			{
				_data[i].RenderPoints = null;
			}
		}

		protected void RecalcSegmentsLength()
		{
			if (_recalcSegmentsLength)
			{
				float currentLength = _data[0].ProcessLength(0f);
				int i = 1;
				for (int segmentCount = SegmentCount; i < segmentCount; i++)
				{
					currentLength = _data[i].ProcessLength(currentLength);
				}
				_recalcSegmentsLength = false;
			}
		}

		public abstract void AddVertexFirst(Vector3 position);

		public abstract void AddVertexLast(Vector3 position);

		public abstract void RemoveVertex(int index);

		public abstract void Clear();

		public abstract void InsertBefore(int vertexIndex, Vector3 position);

		public abstract void InsertAfter(int vertexIndex, Vector3 position);

		public abstract Vector3 GetVertex(int vertexIndex);

		public abstract void SetVertex(int vertexIndex, Vector3 position);

		public Vector3 EvalPosition(float time)
		{
			GetSegmentIndexAndTime(time, out int segmentIndex, out float segmentTime);
			return _data[segmentIndex].EvalPosition(segmentTime);
		}

		public Vector3 EvalTangent(float time)
		{
			GetSegmentIndexAndTime(time, out int segmentIndex, out float segmentTime);
			return _data[segmentIndex].EvalTangent(segmentTime);
		}

		public PositionTangent EvalPositionTangent(float time)
		{
			GetSegmentIndexAndTime(time, out int segmentIndex, out float segmentTime);
			ItemData itemData = _data[segmentIndex];
			PositionTangent result = default(PositionTangent);
			result.Position = itemData.EvalPosition(segmentTime);
			result.Tangent = itemData.EvalTangent(segmentTime);
			return result;
		}

		public void EvalPosition(float time, out Vector3 position)
		{
			GetSegmentIndexAndTime(time, out int segmentIndex, out float segmentTime);
			position = _data[segmentIndex].EvalPosition(segmentTime);
		}

		public void EvalTangent(float time, out Vector3 tangent)
		{
			GetSegmentIndexAndTime(time, out int segmentIndex, out float segmentTime);
			tangent = _data[segmentIndex].EvalTangent(segmentTime);
		}

		public void EvalPositionTangent(float time, out PositionTangent positionTangent)
		{
			GetSegmentIndexAndTime(time, out int segmentIndex, out float segmentTime);
			ItemData itemData = _data[segmentIndex];
			positionTangent.Position = itemData.EvalPosition(segmentTime);
			positionTangent.Tangent = itemData.EvalTangent(segmentTime);
		}

		public void EvalFrame(float time, out CurveFrame frame)
		{
			GetSegmentIndexAndTime(time, out int segmentIndex, out float segmentTime);
			ItemData itemData = _data[segmentIndex];
			frame.Position = itemData.EvalPosition(segmentTime);
			Vector3 vector = itemData.EvalFirstDerivative(segmentTime);
			Vector3 vector2 = itemData.EvalSecondDerivative(segmentTime);
			float d = vector.Dot(vector);
			float d2 = vector.Dot(vector2);
			frame.Normal = d * vector2 - d2 * vector;
			frame.Normal.Normalize();
			frame.Tangent = vector;
			frame.Tangent.Normalize();
			frame.Binormal = frame.Tangent.Cross(frame.Normal);
		}

		public float EvalCurvature(float time)
		{
			GetSegmentIndexAndTime(time, out int segmentIndex, out float segmentTime);
			ItemData itemData = _data[segmentIndex];
			Vector3 vector = itemData.EvalFirstDerivative(segmentTime);
			float sqrMagnitude = vector.sqrMagnitude;
			if (sqrMagnitude >= 1E-05f)
			{
				Vector3 value = itemData.EvalSecondDerivative(segmentTime);
				float magnitude = vector.Cross(value).magnitude;
				float num = Mathf.Pow(sqrMagnitude, 1.5f);
				return magnitude / num;
			}
			return 0f;
		}

		public float EvalTorsion(float time)
		{
			GetSegmentIndexAndTime(time, out int segmentIndex, out float segmentTime);
			ItemData itemData = _data[segmentIndex];
			Vector3 vector = itemData.EvalFirstDerivative(segmentTime);
			Vector3 value = itemData.EvalSecondDerivative(segmentTime);
			Vector3 vector2 = vector.Cross(value);
			float sqrMagnitude = vector2.sqrMagnitude;
			if (sqrMagnitude >= 1E-05f)
			{
				Vector3 value2 = itemData.EvalThirdDerivative(segmentTime);
				float num = vector2.Dot(value2);
				return num / sqrMagnitude;
			}
			return 0f;
		}

		public Vector3 EvalPositionParametrized(float length)
		{
			GetSegmentIndexAndTime(_parametrization.GetApproximateTimeParameter(length), out int segmentIndex, out float segmentTime);
			return _data[segmentIndex].EvalPosition(segmentTime);
		}

		public Vector3 EvalTangentParametrized(float length)
		{
			GetSegmentIndexAndTime(_parametrization.GetApproximateTimeParameter(length), out int segmentIndex, out float segmentTime);
			return _data[segmentIndex].EvalTangent(segmentTime);
		}

		public PositionTangent EvalPositionTangentParametrized(float length)
		{
			GetSegmentIndexAndTime(_parametrization.GetApproximateTimeParameter(length), out int segmentIndex, out float segmentTime);
			ItemData itemData = _data[segmentIndex];
			PositionTangent result = default(PositionTangent);
			result.Position = itemData.EvalPosition(segmentTime);
			result.Tangent = itemData.EvalTangent(segmentTime);
			return result;
		}

		public void EvalPositionParametrized(float length, out Vector3 position)
		{
			GetSegmentIndexAndTime(_parametrization.GetApproximateTimeParameter(length), out int segmentIndex, out float segmentTime);
			position = _data[segmentIndex].EvalPosition(segmentTime);
		}

		public void EvalTangentParametrized(float length, out Vector3 tangent)
		{
			GetSegmentIndexAndTime(_parametrization.GetApproximateTimeParameter(length), out int segmentIndex, out float segmentTime);
			tangent = _data[segmentIndex].EvalTangent(segmentTime);
		}

		public void EvalPositionTangentParametrized(float length, out PositionTangent positionTangent)
		{
			GetSegmentIndexAndTime(_parametrization.GetApproximateTimeParameter(length), out int segmentIndex, out float segmentTime);
			ItemData itemData = _data[segmentIndex];
			positionTangent.Position = itemData.EvalPosition(segmentTime);
			positionTangent.Tangent = itemData.EvalTangent(segmentTime);
		}

		public void EvalFrameParametrized(float length, out CurveFrame frame)
		{
			GetSegmentIndexAndTime(_parametrization.GetApproximateTimeParameter(length), out int segmentIndex, out float segmentTime);
			ItemData itemData = _data[segmentIndex];
			frame.Position = itemData.EvalPosition(segmentTime);
			Vector3 vector = itemData.EvalFirstDerivative(segmentTime);
			Vector3 vector2 = itemData.EvalSecondDerivative(segmentTime);
			float d = vector.Dot(vector);
			float d2 = vector.Dot(vector2);
			frame.Normal = d * vector2 - d2 * vector;
			frame.Normal.Normalize();
			frame.Tangent = vector;
			frame.Tangent.Normalize();
			frame.Binormal = frame.Tangent.Cross(frame.Normal);
		}

		public float EvalCurvatureParametrized(float length)
		{
			GetSegmentIndexAndTime(_parametrization.GetApproximateTimeParameter(length), out int segmentIndex, out float segmentTime);
			ItemData itemData = _data[segmentIndex];
			Vector3 vector = itemData.EvalFirstDerivative(segmentTime);
			float sqrMagnitude = vector.sqrMagnitude;
			if (sqrMagnitude >= 1E-05f)
			{
				Vector3 value = itemData.EvalSecondDerivative(segmentTime);
				float magnitude = vector.Cross(value).magnitude;
				float num = Mathf.Pow(sqrMagnitude, 1.5f);
				return magnitude / num;
			}
			return 0f;
		}

		public float EvalTorsionParametrized(float length)
		{
			GetSegmentIndexAndTime(_parametrization.GetApproximateTimeParameter(length), out int segmentIndex, out float segmentTime);
			ItemData itemData = _data[segmentIndex];
			Vector3 vector = itemData.EvalFirstDerivative(segmentTime);
			Vector3 value = itemData.EvalSecondDerivative(segmentTime);
			Vector3 vector2 = vector.Cross(value);
			float sqrMagnitude = vector2.sqrMagnitude;
			if (sqrMagnitude >= 1E-05f)
			{
				Vector3 value2 = itemData.EvalThirdDerivative(segmentTime);
				float num = vector2.Dot(value2);
				return num / sqrMagnitude;
			}
			return 0f;
		}

		public float CalcTotalLength()
		{
			if (_data.Count < 2)
			{
				return 0f;
			}
			RecalcSegmentsLength();
			return _data[SegmentCount - 1].AccumulatedLength;
		}

		public float LengthToTime(float length, int iterations, float tolerance)
		{
			if (_data.Count < 2)
			{
				return 0f;
			}
			RecalcSegmentsLength();
			int segmentCount = SegmentCount;
			int index = segmentCount - 1;
			if (length <= 0f)
			{
				return 0f;
			}
			if (length >= _data[index].AccumulatedLength)
			{
				return 1f;
			}
			int i;
			for (i = 0; i < segmentCount && !(length < _data[i].AccumulatedLength); i++)
			{
			}
			ItemData itemData = _data[i];
			float num = i;
			float num2 = (i != 0) ? (length - _data[i - 1].AccumulatedLength) : length;
			float length2 = _data[i].Length;
			float num3 = 1f;
			float num4 = num3 * num2 / length2;
			float num5 = 0f;
			float num6 = num3;
			for (int j = 0; j < iterations; j++)
			{
				float num7 = itemData.EvalLength(0f, num4) - num2;
				if (Mathf.Abs(num7) <= tolerance)
				{
					return (num + num4) / (float)segmentCount;
				}
				float num8 = num4 - num7 / itemData.EvalSpeed(num4);
				if (num7 > 0f)
				{
					num6 = num4;
					num4 = ((!(num8 <= num5)) ? num8 : (0.5f * (num6 + num5)));
				}
				else
				{
					num5 = num4;
					num4 = ((!(num8 >= num6)) ? num8 : (0.5f * (num6 + num5)));
				}
			}
			return (num + num4) / (float)segmentCount;
		}

		public float LengthToTime(float length)
		{
			return LengthToTime(length, 32, 1E-05f);
		}

		public float ParametrizeByArcLength(int pointCount)
		{
			if (!Valid)
			{
				return -1f;
			}
			float num = CalcTotalLength();
			float num2 = num / (float)pointCount;
			int num3 = pointCount + 1;
			float[] array = new float[num3];
			float[] array2 = new float[num3];
			float[] array3 = new float[num3];
			array[0] = 0f;
			array2[0] = 0f;
			array3[0] = 0f;
			for (int i = 1; i < pointCount; i++)
			{
				array2[i] = LengthToTime(array[i] = (float)i * num2, 32, 1E-05f);
				array3[i] = (array2[i] - array2[i - 1]) / (array[i] - array[i - 1]);
			}
			array[pointCount] = num;
			array2[pointCount] = 1f;
			array3[pointCount] = (array2[pointCount] - array2[pointCount - 1]) / (array[pointCount] - array[pointCount - 1]);
			_parametrization = new ArcLengthParametrization
			{
				sSample = array,
				tSample = array2,
				tsSlope = array3,
				L = num
			};
			return num;
		}
	}
}
