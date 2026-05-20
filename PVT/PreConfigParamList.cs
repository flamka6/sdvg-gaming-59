// DecompilerFi decompiler from Assembly-CSharp.dll class: PVT.PreConfigParamList
using System.Linq;
using UnityEngine;

namespace PVT
{
	public class PreConfigParamList
	{
		public Param[] list;

		public PreConfigParamList()
		{
			list = new Param[12]
			{
				new Param(VirtualSize._64K_x_64K, TileSize._128_x_128, CacheSize._2048_x_1024, 6),
				new Param(VirtualSize._100K_x_100K, TileSize._100_x_100, CacheSize._2048_x_1024, 6),
				new Param(VirtualSize._128K_x_128K, TileSize._128_x_128, CacheSize._4096_x_2048, 6),
				new Param(VirtualSize._200K_x_200K, TileSize._100_x_100, CacheSize._4096_x_2048, 6),
				new Param(VirtualSize._256K_x_256K, TileSize._128_x_128, CacheSize._4096_x_4096, 6),
				new Param(VirtualSize._400K_x_400K, TileSize._200_x_200, CacheSize._4096_x_4096, 3),
				new Param(VirtualSize._512K_x_512K, TileSize._128_x_128, CacheSize._4096_x_4096, 6),
				new Param(VirtualSize._800K_x_800K, TileSize._200_x_200, CacheSize._4096_x_4096, 3),
				new Param(VirtualSize._1024K_x_1024K, TileSize._256_x_256, CacheSize._8192_x_4096, 6),
				new Param(VirtualSize._1600K_x_1600K, TileSize._400_x_400, CacheSize._8192_x_4096, 3),
				new Param(VirtualSize._2048K_x_2048K, TileSize._256_x_256, CacheSize._8192_x_4096, 6),
				new Param(VirtualSize._3200K_x_3200K, TileSize._400_x_400, CacheSize._8192_x_4096, 3)
			};
		}

		public Param FindClosest(TerrainMeta meta)
		{
			string text = QualitySettings.names[QualitySettings.GetQualityLevel()];
			int num = 2048;
			switch (text)
			{
			case "Fantastic":
			case "Beautiful":
				num = num;
				break;
			case "Good":
				num >>= 1;
				break;
			case "Simple":
				num >>= 2;
				break;
			default:
				num >>= 3;
				break;
			}
			Vector3 size = meta.terrain.terrainData.size;
			float x = size.x;
			float minSplatTiling = meta.config.GetMinSplatTiling();
			int num2 = (int)(x / minSplatTiling * (float)num);
			Param param = list[0];
			Param[] array = list;
			foreach (Param param2 in array)
			{
				if (num2 >= param2.virtualSize)
				{
					param = param2;
				}
			}
			int graphicsMemorySize = SystemInfo.graphicsMemorySize;
			if (graphicsMemorySize > 0)
			{
				int num3 = graphicsMemorySize / 2;
				if (param.memoryEstimateInMB > num3)
				{
					foreach (Param item in list.Reverse())
					{
						if (item.memoryEstimateInMB <= num3)
						{
							return item;
						}
					}
					return param;
				}
			}
			return param;
		}
	}
}
