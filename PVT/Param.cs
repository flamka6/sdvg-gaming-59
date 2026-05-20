// DecompilerFi decompiler from Assembly-CSharp.dll class: PVT.Param
using System;
using UnityEngine;

namespace PVT
{
	[Serializable]
	public class Param
	{
		public const int SplatSize = 2048;

		public const int MaxBasePyramidSize = 4096;

		public int virtualSize;

		public int tileSize;

		public int pagesPerFrame;

		public int tableSize;

		public int anisoLevel;

		public float anisoLog2;

		public int borderSize;

		public int pageSize;

		public int mipCount;

		public int baseSize;

		public int baseMipCount;

		public int cacheWidth;

		public int cacheHeight;

		public int memoryEstimateInMB;

		public Param(VirtualSize virtualSize, TileSize tileSize, CacheSize cacheSize, int pagesPerFrame)
		{
			this.virtualSize = (int)virtualSize;
			this.tileSize = (int)tileSize;
			this.pagesPerFrame = pagesPerFrame;
			tableSize = this.virtualSize / this.tileSize;
			anisoLevel = ((QualitySettings.anisotropicFiltering == AnisotropicFiltering.Disable) ? 1 : 8);
			anisoLog2 = Mathf.Log(anisoLevel, 2f);
			borderSize = Mathf.Max(anisoLevel / 2, 1);
			pageSize = this.tileSize + borderSize * 2;
			int a = (int)Mathf.Log(this.tileSize, 2f) + 1;
			int b = (int)Mathf.Log(tableSize, 2f) + 1;
			mipCount = Mathf.Min(a, b);
			baseSize = Mathf.Min(Mathf.NextPowerOfTwo(this.virtualSize >> mipCount - 1), 4096);
			baseMipCount = (int)Mathf.Log(baseSize, 2f) + 1;
			switch (cacheSize)
			{
			default:
				cacheWidth = 2048;
				cacheHeight = 1024;
				break;
			case CacheSize._2048_x_2048:
				cacheWidth = (cacheHeight = 2048);
				break;
			case CacheSize._4096_x_2048:
				cacheWidth = 4096;
				cacheHeight = 2048;
				break;
			case CacheSize._4096_x_4096:
				cacheWidth = (cacheHeight = 4096);
				break;
			case CacheSize._8192_x_4096:
				cacheWidth = 8192;
				cacheHeight = 4096;
				break;
			case CacheSize._8192_x_8192:
				cacheWidth = (cacheHeight = 8192);
				break;
			}
			int num = cacheWidth * cacheHeight * 4 * 4;
			int num2 = tableSize * 2 * tableSize;
			int num3 = baseSize * baseSize * 4 * 2;
			int num4 = num3 * 4 / 3;
			memoryEstimateInMB = (num + num2 + num4) / 1024 / 1024;
		}
	}
}
