// DecompilerFi decompiler from Assembly-CSharp.dll class: StringPool
using System;
using System.Collections.Generic;
using UnityEngine;

public class StringPool
{
	private static Dictionary<uint, string> toString;

	private static Dictionary<string, uint> toNumber;

	private static bool initialized;

	public static uint closest;

	private static void Init()
	{
		if (!initialized)
		{
			toString = new Dictionary<uint, string>();
			toNumber = new Dictionary<string, uint>(StringComparer.OrdinalIgnoreCase);
			GameManifest gameManifest = Resources.Load<GameManifest>("manifest");
			for (uint num = 0u; num < gameManifest.pooledStrings.Length; num++)
			{
				toString.Add(gameManifest.pooledStrings[num].hash, gameManifest.pooledStrings[num].str);
				toNumber.Add(gameManifest.pooledStrings[num].str, gameManifest.pooledStrings[num].hash);
			}
			initialized = true;
			closest = Get("closest");
		}
	}

	public static string Get(uint i)
	{
		if (i == 0)
		{
			return string.Empty;
		}
		Init();
		if (toString.TryGetValue(i, out string value))
		{
			return value;
		}
		UnityEngine.Debug.LogWarning("StringPool.GetString - no string for ID" + i);
		return string.Empty;
	}

	public static uint Get(string i)
	{
		if (string.IsNullOrEmpty(i))
		{
			return 0u;
		}
		Init();
		if (toNumber.TryGetValue(i, out uint value))
		{
			return value;
		}
		UnityEngine.Debug.LogWarning("StringPool.GetNumber - no number for string " + i);
		return 0u;
	}
}
