// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.PoissonDiskSampler
using System.Collections.Generic;
using UnityEngine;

namespace Dest.Math
{
	public class PoissonDiskSampler
	{
		public delegate float PointDelegate(ref Vector2 point);

		private static readonly float one_div_sqrtTwo;

		private Rand _rand;

		private List<int> _activeList;

		private List<Vector2> _points;

		private int?[,] _grid;

		private float _r;

		private float _rSquared;

		private float _rTwo;

		private float _rMin;

		private Vector2 _min;

		private Vector2 _max;

		private Vector2 _size;

		private float _cellSize;

		private int _cellsX;

		private int _cellsY;

		public PointDelegate DistanceFilter;

		public int PointsPerStep = 30;

		public int MaxPoints
		{
			get;
			set;
		}

		public PoissonDiskSampler(Rand rand, Vector2 minCorner, Vector2 maxCorner, float minDistanceOuter, float minDistanceInner = 1f)
		{
			if (minCorner.x < maxCorner.x)
			{
				_min.x = minCorner.x;
				_max.x = maxCorner.x;
			}
			else
			{
				_min.x = maxCorner.x;
				_max.x = minCorner.x;
			}
			if (minCorner.y < maxCorner.y)
			{
				_min.y = minCorner.y;
				_max.y = maxCorner.y;
			}
			else
			{
				_min.y = maxCorner.y;
				_max.y = minCorner.y;
			}
			_size = _max - _min;
			_cellSize = minDistanceOuter * one_div_sqrtTwo;
			_cellsX = Mathf.CeilToInt(_size.x / _cellSize);
			_cellsY = Mathf.CeilToInt(_size.y / _cellSize);
			_rand = rand;
			_activeList = new List<int>();
			_points = new List<Vector2>();
			_grid = new int?[_cellsX, _cellsY];
			_r = minDistanceOuter;
			_rTwo = _r * 2f;
			_rSquared = _r * _r;
			_rMin = minDistanceInner;
			MaxPoints = int.MaxValue;
		}

		static PoissonDiskSampler()
		{
			one_div_sqrtTwo = 1f / Mathf.Sqrt(2f);
		}

		private void CalcGridIndices(ref Vector2 point, out int i, out int j)
		{
			i = (int)((point.x - _min.x) / _cellSize);
			j = (int)((point.y - _min.y) / _cellSize);
		}

		private void InsertIntoGrid(ref Vector2 point, int index)
		{
			CalcGridIndices(ref point, out int i, out int j);
			_grid[i, j] = index;
		}

		private bool AddPoint(ref Vector2 center)
		{
			Vector2 point = _rand.InCircle(_r, _rTwo);
			point.x += center.x;
			point.y += center.y;
			float num;
			if (DistanceFilter != null)
			{
				float t = DistanceFilter(ref point);
				num = Mathf.Lerp(_rMin, _r, t);
				num *= num;
			}
			else
			{
				num = _rSquared;
			}
			if (_min.x <= point.x && point.x <= _max.x && _min.y <= point.y && point.y <= _max.y)
			{
				CalcGridIndices(ref point, out int i, out int j);
				int num2 = Mathf.Max(0, i - 2);
				int num3 = Mathf.Min(_cellsX, i + 2);
				int num4 = Mathf.Max(0, j - 2);
				int num5 = Mathf.Min(_cellsY, j + 2);
				bool flag = true;
				for (int k = num2; k < num3; k++)
				{
					if (!flag)
					{
						break;
					}
					for (int l = num4; l < num5; l++)
					{
						int? num6 = _grid[k, l];
						if (num6.HasValue)
						{
							Vector2 vector = _points[num6.Value];
							Vector2 vector2 = new Vector2(vector.x - point.x, vector.y - point.y);
							if (vector2.x * vector2.x + vector2.y * vector2.y < num)
							{
								flag = false;
								break;
							}
						}
					}
				}
				if (flag)
				{
					_points.Add(point);
					int num7 = _points.Count - 1;
					_activeList.Add(num7);
					_grid[i, j] = num7;
					return true;
				}
			}
			return false;
		}

		public List<Vector2> Sample()
		{
			Vector2 point = new Vector2(_rand.NextFloat(_min.x, _max.x), _rand.NextFloat(_min.y, _max.y));
			InsertIntoGrid(ref point, 0);
			_points.Add(point);
			_activeList.Add(0);
			while (_activeList.Count != 0 && _points.Count < MaxPoints)
			{
				int index = _rand.NextInt(_activeList.Count);
				bool flag = false;
				Vector2 center = _points[_activeList[index]];
				for (int i = 0; i < PointsPerStep; i++)
				{
					flag |= AddPoint(ref center);
				}
				if (!flag)
				{
					_activeList.RemoveAt(index);
				}
			}
			return _points;
		}
	}
}
