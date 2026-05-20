// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.CatmullRomSpline3
using System.Collections.Generic;
using UnityEngine;

namespace Dest.Math
{
	public class CatmullRomSpline3 : SplineBase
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
					UpdateAdjacentSegments(0);
					UpdateAdjacentSegments(_data.Count - 1);
				}
			}
		}

		public static CatmullRomSpline3 Create()
		{
			return new GameObject("CatmullRomSpline3").AddComponent<CatmullRomSpline3>();
		}

		public static CatmullRomSpline3 Create(IList<Vector3> points, SplineTypes type)
		{
			CatmullRomSpline3 catmullRomSpline = new GameObject("CatmullRomSpline3").AddComponent<CatmullRomSpline3>();
			catmullRomSpline._type = type;
			catmullRomSpline._data = new List<ItemData>(points.Count);
			for (int i = 0; i < points.Count; i++)
			{
				ItemData itemData = new ItemData();
				itemData.Position = points[i];
				catmullRomSpline._data.Add(itemData);
			}
			if (points.Count >= 2)
			{
				int j = 0;
				for (int segmentCount = catmullRomSpline.SegmentCount; j < segmentCount; j++)
				{
					catmullRomSpline.UpdateSegment(j);
				}
			}
			catmullRomSpline._recalcSegmentsLength = true;
			return catmullRomSpline;
		}

		private void UpdateSegment(int index)
		{
			int segmentCount = base.SegmentCount;
			int num = segmentCount - 1;
			int count = _data.Count;
			Vector3 position = _data[index].Position;
			Vector3 position2;
			Vector3 a;
			Vector3 vector;
			if (_type == SplineTypes.Open)
			{
				position2 = _data[index + 1].Position;
				a = ((index != 0) ? _data[index - 1].Position : position);
				vector = ((index != num) ? _data[index + 2].Position : position2);
			}
			else
			{
				a = ((index != 0) ? _data[index - 1].Position : _data[num].Position);
				position2 = _data[(index + 1) % count].Position;
				vector = _data[(index + 2) % count].Position;
			}
			ItemData itemData = _data[index];
			itemData.A = position;
			itemData.B = 0.5f * (-a + position2);
			itemData.C = a - 2.5f * position + 2f * position2 - 0.5f * vector;
			itemData.D = 0.5f * (-a + 3f * position - 3f * position2 + vector);
		}

		private void UpdateAdjacentSegments(int vertexIndex)
		{
			int count = _data.Count;
			if (count < 2)
			{
				return;
			}
			int num = vertexIndex - 2;
			int num2 = vertexIndex - 1;
			int num3 = vertexIndex + 1;
			if (_type == SplineTypes.Open)
			{
				int segmentCount = base.SegmentCount;
				if (num >= 0)
				{
					UpdateSegment(num);
				}
				if (num2 >= 0)
				{
					UpdateSegment(num2);
				}
				if (vertexIndex >= 0 && vertexIndex < segmentCount)
				{
					UpdateSegment(vertexIndex);
				}
				if (num3 < segmentCount)
				{
					UpdateSegment(num3);
				}
				return;
			}
			if (num < 0)
			{
				num += count;
			}
			if (num2 < 0)
			{
				num2 += count;
			}
			if (vertexIndex < 0)
			{
				vertexIndex += count;
			}
			if (num3 >= count)
			{
				num3 -= count;
			}
			UpdateSegment(num);
			UpdateSegment(num2);
			UpdateSegment(vertexIndex);
			UpdateSegment(num3);
		}

		public override void AddVertexFirst(Vector3 position)
		{
			InsertBefore(0, position);
		}

		public override void AddVertexLast(Vector3 position)
		{
			ItemData itemData = new ItemData();
			itemData.Position = position;
			_data.Add(itemData);
			UpdateAdjacentSegments(_data.Count - 1);
			_recalcSegmentsLength = true;
		}

		public override void RemoveVertex(int index)
		{
			_data.RemoveAt(index);
			index--;
			UpdateAdjacentSegments(index);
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
			UpdateAdjacentSegments(vertexIndex);
			_recalcSegmentsLength = true;
		}

		public override void InsertAfter(int vertexIndex, Vector3 position)
		{
			ItemData itemData = new ItemData();
			itemData.Position = position;
			_data.Insert(vertexIndex + 1, itemData);
			UpdateAdjacentSegments(vertexIndex + 1);
			_recalcSegmentsLength = true;
		}

		public override Vector3 GetVertex(int vertexIndex)
		{
			return _data[vertexIndex].Position;
		}

		public override void SetVertex(int vertexIndex, Vector3 position)
		{
			_data[vertexIndex].Position = position;
			UpdateAdjacentSegments(vertexIndex);
			_recalcSegmentsLength = true;
		}
	}
}
