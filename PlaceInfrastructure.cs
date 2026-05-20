// DecompilerFi decompiler from Assembly-CSharp.dll class: PlaceInfrastructure
using System.Collections.Generic;
using UnityEngine;

public class PlaceInfrastructure : ProceduralComponent, IProceduralPrePass, IProceduralFinalPass
{
	public PathList.SideObject[] RoadsideObjects;

	public PathList.BridgeObject[] BridgeObjects;

	private List<PathList> roads = new List<PathList>();

	private List<PathList> bridges = new List<PathList>();

	public void PrePass(uint seed)
	{
		if (TerrainMeta.Path.RoadNodes.Count == 0)
		{
			return;
		}
		TerrainHeightMap heightmap = TerrainMeta.HeightMap;
		TerrainSplatMap splatMap = TerrainMeta.SplatMap;
		TerrainTopologyMap topomap = TerrainMeta.TopologyMap;
		int res = Mathf.NextPowerOfTwo((int)((float)(double)World.Size / 6f));
		float normfac = 1f / (float)(res - 1);
		List<PathFinder.Point> points = new List<PathFinder.Point>();
		foreach (Vector3 roadNode in TerrainMeta.Path.RoadNodes)
		{
			Vector3 current = roadNode;
			float num = TerrainMeta.NormalizeX(current.x);
			float num2 = TerrainMeta.NormalizeZ(current.z);
			PathFinder.Point point = default(PathFinder.Point);
			point.x = Mathf.Clamp((int)(num * (float)res), 0, res - 1);
			point.y = Mathf.Clamp((int)(num2 * (float)res), 0, res - 1);
			PathFinder.Point item = point;
			points.Add(item);
		}
		int[,] costmap = new int[res, res];
		Parallel.For(0, res, delegate(int z)
		{
			float normZ2 = (float)z * normfac;
			for (int num5 = 0; num5 < res; num5++)
			{
				float normX2 = (float)num5 * normfac;
				float slope = heightmap.GetSlope(normX2, normZ2);
				if (slope > 30f || topomap.GetTopology(normX2, normZ2, 524806))
				{
					costmap[z, num5] = int.MaxValue;
				}
				else if (topomap.GetTopology(normX2, normZ2, 246144))
				{
					costmap[z, num5] = 250;
				}
				else
				{
					costmap[z, num5] = 1 + (int)slope;
				}
			}
		});
		PathFinder.Node[,] pathMatrix = new PathFinder.Node[points.Count, points.Count];
		Parallel.For(0, points.Count, delegate(int j)
		{
			PathFinder pathFinder = new PathFinder(costmap);
			for (int n = 0; n < points.Count; n++)
			{
				if (n != j)
				{
					PathFinder.Node node2 = pathFinder.FindPath(points[j], points[n], 25000);
					if (node2 != null)
					{
						pathMatrix[j, n] = node2;
					}
				}
			}
		});
		SpanningTree<PathFinder.Node> spanningTree = new SpanningTree<PathFinder.Node>();
		for (int i = 0; i < points.Count; i++)
		{
			spanningTree.AddNode();
		}
		for (int k = 0; k < points.Count; k++)
		{
			for (int l = 0; l < points.Count; l++)
			{
				PathFinder.Node node = pathMatrix[k, l];
				if (node != null)
				{
					spanningTree.AddEdge(k, l, node.cost, node);
				}
			}
		}
		spanningTree.CalculateMin();
		bool[,] roadmap = new bool[res, res];
		spanningTree.ForEach(delegate(PathFinder.Node prev)
		{
			PathList pathList = new PathList();
			PathList pathList2 = new PathList();
			List<Vector3> list = new List<Vector3>();
			PathFinder.Node next = prev.next;
			while (next != null && next.next != null && !roadmap[next.point.y, next.point.x])
			{
				float num3 = (float)next.point.x * normfac;
				float num4 = (float)next.point.y * normfac;
				float height2 = heightmap.GetHeight01(num3, num4);
				Vector3 item2 = TerrainMeta.Denormalize(new Vector3(num3, height2, num4));
				if (topomap.GetTopology(num3, num4, 1024))
				{
					if (list.Count > 0)
					{
						if (!pathList2.IsEmpty)
						{
							pathList2.Points.AddRange(list);
						}
						else
						{
							pathList.Points.AddRange(list);
						}
						list.Clear();
					}
					if (!pathList.IsEmpty)
					{
						roads.Add(pathList);
						pathList = new PathList();
					}
					if (!pathList2.IsEmpty)
					{
						bridges.Add(pathList2);
						pathList2 = new PathList();
					}
				}
				else if (topomap.GetTopology(num3, num4, 164096))
				{
					list.Add(item2);
				}
				else if (topomap.GetTopology(num3, num4, 82048))
				{
					if (list.Count > 0)
					{
						pathList2.Points.AddRange(list);
						list.Clear();
					}
					pathList2.Points.Add(item2);
					if (!pathList.IsEmpty)
					{
						roads.Add(pathList);
						pathList = new PathList();
					}
				}
				else
				{
					if (list.Count > 0)
					{
						if (!pathList2.IsEmpty)
						{
							pathList2.Points.AddRange(list);
						}
						else
						{
							pathList.Points.AddRange(list);
						}
						list.Clear();
					}
					pathList.Points.Add(item2);
					if (!pathList2.IsEmpty)
					{
						bridges.Add(pathList2);
						pathList2 = new PathList();
					}
				}
				roadmap[next.point.y, next.point.x] = true;
				prev = next;
				next = next.next;
			}
			if (list.Count > 0)
			{
				if (!pathList2.IsEmpty)
				{
					pathList2.Points.AddRange(list);
				}
				else
				{
					pathList.Points.AddRange(list);
				}
				list.Clear();
			}
			if (!pathList.IsEmpty)
			{
				roads.Add(pathList);
			}
			if (!pathList2.IsEmpty)
			{
				bridges.Add(pathList2);
			}
		});
		heightmap.Push();
		foreach (PathList road in roads)
		{
			splatMap.SetSplat(road.StartPoint, 128, 1f, 4f, 1f);
			splatMap.SetSplat(road.EndPoint, 128, 1f, 4f, 1f);
			foreach (Vector3 point2 in road.Points)
			{
				Vector3 current3 = point2;
				float normX = TerrainMeta.NormalizeX(current3.x);
				float normZ = TerrainMeta.NormalizeZ(current3.z);
				float radius = SeedRandom.Range(ref seed, 3f, 6f);
				float height = heightmap.GetHeight01(normX, normZ);
				heightmap.SetHeight(normX, normZ, Mathf.Max(0.5f, height), 1f, 10f, 10f);
				splatMap.SetSplat(normX, normZ, 128, 1f, radius, 1f);
				topomap.SetTopology(normX, normZ, 2048, radius, 1f);
			}
		}
		heightmap.Pop();
		ImageProcessing.Dilate2D(topomap.dst, topomap.dst, 6144, 33, 4, (int s, int d) => d | 0x1000);
		foreach (PathList bridge in bridges)
		{
			PathList.BridgeObject[] bridgeObjects = BridgeObjects;
			foreach (PathList.BridgeObject obj in bridgeObjects)
			{
				bridge.SpawnBridge(ref seed, obj);
			}
		}
	}

	public void FinalPass(uint seed)
	{
		foreach (PathList road in roads)
		{
			PathList.SideObject[] roadsideObjects = RoadsideObjects;
			foreach (PathList.SideObject obj in roadsideObjects)
			{
				road.SpawnSide(ref seed, obj, 8f);
			}
		}
	}
}
