// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.CubicSpline3
using System.Collections.Generic;
using UnityEngine;

namespace Dest.Math
{
	public class CubicSpline3 : SplineBase
	{
		public override SplineTypes SplineType
		{
			get
			{
				return _type;
			}
			set
			{
				if (_type != value)
				{
					_type = value;
					_recalcSegmentsLength = true;
					BuildSpline();
				}
			}
		}

		public static CubicSpline3 Create()
		{
			return new GameObject("CubicSpline3").AddComponent<CubicSpline3>();
		}

		public static CubicSpline3 Create(IList<Vector3> points, SplineTypes type)
		{
			CubicSpline3 cubicSpline = new GameObject("CubicSpline3").AddComponent<CubicSpline3>();
			cubicSpline._type = type;
			cubicSpline._data = new List<ItemData>(points.Count);
			for (int i = 0; i < points.Count; i++)
			{
				ItemData itemData = new ItemData();
				itemData.Position = points[i];
				cubicSpline._data.Add(itemData);
			}
			if (points.Count >= 2)
			{
				cubicSpline.BuildSpline();
			}
			cubicSpline._recalcSegmentsLength = true;
			return cubicSpline;
		}

		private void BuildSpline()
		{
			int count = _data.Count;
			if (count >= 2)
			{
				switch (_type)
				{
				case SplineTypes.Open:
					CreateOpenedSpline();
					break;
				case SplineTypes.Closed:
					CreateClosedSpline();
					break;
				}
			}
		}

		private void CreateOpenedSpline()
		{
			int num = _data.Count - 1;
			float[] array = new float[num + 1];
			Vector3[] array2 = new Vector3[num + 1];
			array[0] = 0.5f;
			array2[0] = 3f * (_data[1].Position - _data[0].Position) * array[0];
			for (int i = 1; i < num; i++)
			{
				array[i] = 1f / (4f - array[i - 1]);
				array2[i] = (3f * (_data[i + 1].Position - _data[i - 1].Position) - array2[i - 1]) * array[i];
			}
			array[num] = 1f / (2f - array[num - 1]);
			array2[num] = (3f * (_data[num].Position - _data[num - 1].Position) - array2[num - 1]) * array[num];
			Vector3 vector = array2[num];
			Vector3 position = _data[num].Position;
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				ItemData itemData = _data[num2];
				Vector3 a = position - itemData.Position;
				Vector3 vector2 = array2[num2] - array[num2] * vector;
				itemData.A = _data[num2].Position;
				itemData.B = vector2;
				itemData.C = 3f * a - 2f * vector2 - vector;
				itemData.D = -2f * a + vector2 + vector;
				position = itemData.Position;
				vector = vector2;
			}
		}

		private void CreateClosedSpline()
		{
			int num = _data.Count - 1;
			float[] array = new float[num + 1];
			float[] array2 = new float[num + 1];
			Vector3[] array3 = new Vector3[num + 1];
			Vector3[] array4 = new Vector3[num + 1];
			float num2;
			array[1] = (array2[1] = (num2 = 0.25f));
			array3[0] = num2 * 3f * (_data[1].Position - _data[num].Position);
			float num3 = 4f;
			Vector3 a = 3f * (_data[0].Position - _data[num - 1].Position);
			float num4 = 1f;
			for (int i = 1; i < num; i++)
			{
				num2 = (array2[i + 1] = 1f / (4f - array2[i]));
				array[i + 1] = (0f - num2) * array[i];
				array3[i] = num2 * (3f * (_data[i + 1].Position - _data[i - 1].Position) - array3[i - 1]);
				num3 -= num4 * array[i];
				a -= num4 * array3[i - 1];
				num4 = (0f - array2[i]) * num4;
			}
			num3 -= (num4 + 1f) * (array2[num] + array[num]);
			array3[num] = a - (num4 + 1f) * array3[num - 1];
			array4[num] = array3[num] / num3;
			array4[num - 1] = array3[num - 1] - (array2[num] + array[num]) * array4[num];
			for (int i = num - 2; i >= 0; i--)
			{
				array4[i] = array3[i] - array2[i + 1] * array4[i + 1] - array[i + 1] * array4[num];
			}
			Vector3 position = _data[num].Position;
			ItemData itemData;
			Vector3 a2;
			for (int num5 = num - 1; num5 >= 0; num5--)
			{
				itemData = _data[num5];
				a2 = position - itemData.Position;
				itemData.A = _data[num5].Position;
				itemData.B = array4[num5];
				itemData.C = 3f * a2 - 2f * array4[num5] - array4[num5 + 1];
				itemData.D = -2f * a2 + array4[num5] + array4[num5 + 1];
				position = itemData.Position;
			}
			itemData = _data[num];
			a2 = position - itemData.Position;
			itemData.A = itemData.Position;
			itemData.B = array4[num];
			itemData.C = 3f * a2 - 2f * array4[num] - array4[0];
			itemData.D = -2f * a2 + array4[num] + array4[0];
		}

		public override void AddVertexFirst(Vector3 position)
		{
			ItemData itemData = new ItemData();
			itemData.Position = position;
			_data.Insert(0, itemData);
			BuildSpline();
			_recalcSegmentsLength = true;
		}

		public override void AddVertexLast(Vector3 position)
		{
			ItemData itemData = new ItemData();
			itemData.Position = position;
			_data.Add(itemData);
			BuildSpline();
			_recalcSegmentsLength = true;
		}

		public override void RemoveVertex(int index)
		{
			_data.RemoveAt(index);
			BuildSpline();
			_recalcSegmentsLength = true;
		}

		public override void Clear()
		{
			_data.Clear();
			_recalcSegmentsLength = true;
		}

		public override void InsertBefore(int vertexIndex, Vector3 position)
		{
			ItemData itemData = new ItemData();
			itemData.Position = position;
			_data.Insert(vertexIndex, itemData);
			BuildSpline();
			_recalcSegmentsLength = true;
		}

		public override void InsertAfter(int vertexIndex, Vector3 position)
		{
			ItemData itemData = new ItemData();
			itemData.Position = position;
			_data.Insert(vertexIndex + 1, itemData);
			BuildSpline();
			_recalcSegmentsLength = true;
		}

		public override Vector3 GetVertex(int vertexIndex)
		{
			return _data[vertexIndex].Position;
		}

		public override void SetVertex(int vertexIndex, Vector3 position)
		{
			_data[vertexIndex].Position = position;
			BuildSpline();
			_recalcSegmentsLength = true;
		}
	}
}
