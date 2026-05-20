// DecompilerFi decompiler from Assembly-CSharp.dll class: SystemInfoGeneralText
using System;
using System.Diagnostics;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class SystemInfoGeneralText : MonoBehaviour
{
	public Text text;

	public static string currentInfo
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("System");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tName: ");
			stringBuilder.Append(SystemInfo.deviceName);
			stringBuilder.AppendLine();
			stringBuilder.Append("\tOS:   ");
			stringBuilder.Append(SystemInfo.operatingSystem);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append("CPU");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tModel:  ");
			stringBuilder.Append(SystemInfo.processorType);
			stringBuilder.AppendLine();
			stringBuilder.Append("\tCores:  ");
			stringBuilder.Append(SystemInfo.processorCount);
			stringBuilder.AppendLine();
			stringBuilder.Append("\tMemory: ");
			stringBuilder.Append(SystemInfo.systemMemorySize);
			stringBuilder.Append(" MB");
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append("GPU");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tModel:  ");
			stringBuilder.Append(SystemInfo.graphicsDeviceName);
			stringBuilder.AppendLine();
			stringBuilder.Append("\tAPI:    ");
			stringBuilder.Append(SystemInfo.graphicsDeviceVersion);
			stringBuilder.AppendLine();
			stringBuilder.Append("\tMemory: ");
			stringBuilder.Append(SystemInfo.graphicsMemorySize);
			stringBuilder.Append(" MB");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tSM:     ");
			stringBuilder.Append(SystemInfo.graphicsShaderLevel);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			Process currentProcess = Process.GetCurrentProcess();
			if (currentProcess != null && currentProcess.WorkingSet64 > 0)
			{
				stringBuilder.Append("Process");
				stringBuilder.AppendLine();
				stringBuilder.Append("\tPriority: ");
				stringBuilder.Append(currentProcess.BasePriority);
				stringBuilder.AppendLine();
				stringBuilder.Append("\tThreads:  ");
				stringBuilder.Append(currentProcess.Threads.Count);
				stringBuilder.AppendLine();
				stringBuilder.Append("\tMemory:   ");
				stringBuilder.Append(MB(currentProcess.WorkingSet64));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				stringBuilder.Append("\tPeak:     ");
				stringBuilder.Append(MB(currentProcess.PeakWorkingSet64));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				stringBuilder.AppendLine();
			}
			stringBuilder.Append("Mono");
			stringBuilder.AppendLine();
			stringBuilder.Append("\tCollects: ");
			stringBuilder.Append(GC.CollectionCount(0));
			stringBuilder.AppendLine();
			stringBuilder.Append("\tMemory:   ");
			stringBuilder.Append(MB(GC.GetTotalMemory(forceFullCollection: false)));
			stringBuilder.Append(" MB");
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			if (World.Seed != 0 && World.Size != 0)
			{
				stringBuilder.Append("World");
				stringBuilder.AppendLine();
				stringBuilder.Append("\tSeed:        ");
				stringBuilder.Append(World.Seed);
				stringBuilder.AppendLine();
				stringBuilder.Append("\tSize:        ");
				stringBuilder.Append(KM2((float)(double)World.Size));
				stringBuilder.Append(" km²");
				stringBuilder.AppendLine();
				if ((bool)TerrainMeta.HeightMap)
				{
					stringBuilder.Append("\tHeightmap:   ");
				}
				stringBuilder.Append(MB(TerrainMeta.HeightMap.GetMemoryUsage()));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				if ((bool)TerrainMeta.SplatMap)
				{
					stringBuilder.Append("\tSplatmap:    ");
				}
				stringBuilder.Append(MB(TerrainMeta.SplatMap.GetMemoryUsage()));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				if ((bool)TerrainMeta.BiomeMap)
				{
					stringBuilder.Append("\tBiomemap:    ");
				}
				stringBuilder.Append(MB(TerrainMeta.BiomeMap.GetMemoryUsage()));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				if ((bool)TerrainMeta.TopologyMap)
				{
					stringBuilder.Append("\tTopologymap: ");
				}
				stringBuilder.Append(MB(TerrainMeta.TopologyMap.GetMemoryUsage()));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
				if ((bool)TerrainMeta.AlphaMap)
				{
					stringBuilder.Append("\tAlphamap:    ");
				}
				stringBuilder.Append(MB(TerrainMeta.AlphaMap.GetMemoryUsage()));
				stringBuilder.Append(" MB");
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine();
			if (!string.IsNullOrEmpty(World.Checksum))
			{
				stringBuilder.AppendLine("Checksum");
				string[] array = World.Checksum.Split('-');
				foreach (string value in array)
				{
					stringBuilder.Append('\t');
					stringBuilder.AppendLine(value);
				}
			}
			return stringBuilder.ToString();
		}
	}

	protected void Update()
	{
		text.text = currentInfo;
	}

	private static long MB(long bytes)
	{
		return bytes / 1000000;
	}

	private static int KM2(float meters)
	{
		return Mathf.RoundToInt(meters * meters * 1E-06f);
	}
}
