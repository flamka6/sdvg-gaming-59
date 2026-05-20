// DecompilerFi decompiler from Assembly-CSharp.dll class: PVTCustomConfig
using PVT;
using System;

[Serializable]
public class PVTCustomConfig
{
	public bool enabled;

	public VirtualSize virtualSize = VirtualSize._1600K_x_1600K;

	public TileSize tileSize = TileSize._400_x_400;

	public CacheSize cacheSize = CacheSize._4096_x_4096;

	public int pagesPerFrame = 8;
}
