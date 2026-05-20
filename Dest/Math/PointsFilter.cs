// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.PointsFilter
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dest.Math
{
	public static class PointsFilter
	{
		private class Data
		{
			private Vector3[] _points;

			private List<int>[,,] _grid;

			private Vector3 _min;

			private Vector3 _max;

			private int _cellsX;

			private int _cellsY;

			private int _cellsZ;

			private float _cellSize;

			private float _radius;

			private Rand _rand;

			public Data(Vector3[] points, float radius, Rand rand, AAB3 aab)
			{
				_min = aab.Min;
				_max = aab.Max;
				Vector3 vector = _max - _min;
				_radius = radius;
				_cellSize = radius / Mathf.Sqrt(3f);
				_cellsX = Mathf.CeilToInt(vector.x / _cellSize);
				_cellsY = Mathf.CeilToInt(vector.y / _cellSize);
				_cellsZ = Mathf.CeilToInt(vector.z / _cellSize);
				_points = points;
				_grid = new List<int>[_cellsX, _cellsY, _cellsZ];
				_rand = rand;
			}

			private static int BinarySearch(List<int> array, int value)
			{
				int num = 0;
				int num2 = array.Count - 1;
				while (num <= num2)
				{
					int num3 = num + (num2 - num >> 1);
					float num4 = array[num3];
					if (num4 == (float)value)
					{
						return num3;
					}
					if (num4 < (float)value)
					{
						num = num3 + 1;
					}
					else
					{
						num2 = num3 - 1;
					}
				}
				return ~num;
			}

			private static int BinarySearch(int[] array, int length, int value)
			{
				int num = 0;
				int num2 = length - 1;
				while (num <= num2)
				{
					int num3 = num + (num2 - num >> 1);
					float num4 = array[num3];
					if (num4 == (float)value)
					{
						return num3;
					}
					if (num4 < (float)value)
					{
						num = num3 + 1;
					}
					else
					{
						num2 = num3 - 1;
					}
				}
				return num;
			}

			private void CalcGridIndices(ref Vector3 point, out int i, out int j, out int k)
			{
				i = (int)((point.x - _min.x) / _cellSize);
				j = (int)((point.y - _min.y) / _cellSize);
				k = (int)((point.z - _min.z) / _cellSize);
			}

			public List<int> Filter()
			{
				int num = _points.Length;
				int j;
				int k;
				int i2;
				for (int i = 0; i < num; i++)
				{
					CalcGridIndices(ref _points[i], out i2, out j, out k);
					List<int> list = _grid[i2, j, k];
					if (list == null)
					{
						list = (_grid[i2, j, k] = new List<int>());
					}
					list.Add(i);
				}
				List<int> list2 = new List<int>(num);
				int[] array = new int[num];
				for (i2 = 0; i2 < num; i2++)
				{
					array[i2] = i2;
				}
				int[] array2 = new int[num];
				int[] array3 = array;
				int num2 = 0;
				int[][] array4 = new int[2][]
				{
					array,
					array2
				};
				float num3 = _radius * _radius;
				int num4 = num;
				int num5 = 4;
				while (num4 > 0)
				{
					int num6 = _rand.NextInt(num4);
					int num7 = array3[num6];
					list2.Add(num7);
					num2 = ((num2 + 1) & 1);
					int[] array5 = array4[num2];
					if (num6 > 0)
					{
						Buffer.BlockCopy(array3, 0, array5, 0, num5 * num6);
					}
					int num8 = num4 - num6 - 1;
					if (num8 > 0)
					{
						Buffer.BlockCopy(array3, num5 * (num6 + 1), array5, num5 * num6, num5 * num8);
					}
					array3 = array5;
					num4--;
					CalcGridIndices(ref _points[num7], out i2, out j, out k);
					List<int> list3 = _grid[i2, j, k];
					list3.Remove(num7);
					if (list3.Count == 0)
					{
						_grid[i2, j, k] = null;
					}
					int num9 = i2 - 2;
					if (num9 < 0)
					{
						num9 = 0;
					}
					int num10 = j - 2;
					if (num10 < 0)
					{
						num10 = 0;
					}
					int num11 = k - 2;
					if (num11 < 0)
					{
						num11 = 0;
					}
					int num12 = i2 + 2;
					if (num12 > _cellsX)
					{
						num12 = _cellsX;
					}
					int num13 = j + 2;
					if (num13 > _cellsY)
					{
						num13 = _cellsY;
					}
					int num14 = k + 2;
					if (num14 > _cellsZ)
					{
						num14 = _cellsZ;
					}
					for (int l = num9; l < num12; l++)
					{
						for (int m = num10; m < num13; m++)
						{
							for (int n = num11; n < num14; n++)
							{
								list3 = _grid[l, m, n];
								if (list3 == null)
								{
									continue;
								}
								int num15 = 0;
								int count = list3.Count;
								for (int i = count - 1; i >= 0; i--)
								{
									int num16 = list3[i];
									if (num16 != -1)
									{
										Vector3 vector = _points[num16] - _points[num7];
										if (vector.x * vector.x + vector.y * vector.y + vector.z * vector.z < num3)
										{
											num6 = BinarySearch(array3, num4, num16);
											num2 = ((num2 + 1) & 1);
											array5 = array4[num2];
											if (num6 > 0)
											{
												Buffer.BlockCopy(array3, 0, array5, 0, num5 * num6);
											}
											num8 = num4 - num6 - 1;
											if (num8 > 0)
											{
												Buffer.BlockCopy(array3, num5 * (num6 + 1), array5, num5 * num6, num5 * num8);
											}
											array3 = array5;
											num4--;
											list3[i] = -1;
											num15++;
										}
									}
									else
									{
										num15++;
									}
								}
								if (count == num15)
								{
									_grid[l, m, n] = null;
								}
							}
						}
					}
				}
				return list2;
			}
		}

		public static List<int> DistanceFilter(Vector3[] points, AAB3 pointsAAB, float radius, Rand rand)
		{
			Data data = new Data(points, radius, rand, pointsAAB);
			return data.Filter();
		}
	}
}
