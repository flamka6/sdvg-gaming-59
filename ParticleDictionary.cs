// DecompilerFi decompiler from Assembly-CSharp.dll class: ParticleDictionary
using Rust;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ParticleDictionary
{
	private static Dictionary<string, string[]> effectDictionary = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

	public static string GetImpact(DamageType type, string materialName)
	{
		switch (type)
		{
		case DamageType.Bullet:
			return GetBulletImpact(materialName);
		case DamageType.Blunt:
			return GetBluntImpact(materialName);
		case DamageType.Slash:
			return GetSlashImpact(materialName);
		case DamageType.Stab:
			return GetSlashImpact(materialName);
		default:
			return GetBluntImpact(materialName);
		}
	}

	public static string GetImpact(string impactType, string materialName)
	{
		string text = LookupEffect(impactType, materialName);
		if (string.IsNullOrEmpty(text))
		{
			text = LookupEffect(impactType, "concrete");
		}
		return text;
	}

	public static string GetBulletImpact(string materialName)
	{
		return GetImpact("bullet", materialName);
	}

	public static string GetBluntImpact(string materialName)
	{
		return GetImpact("blunt", materialName);
	}

	public static string GetSlashImpact(string materialName)
	{
		return GetImpact("slash", materialName);
	}

	public static string GetFootImpact(string materialName)
	{
		return GetImpact("footstep", materialName);
	}

	public static string GetJumpLandingImpact(string materialName)
	{
		return GetImpact("jump-land", materialName);
	}

	public static string GetJumpStartImpact(string materialName)
	{
		return GetImpact("jump-start", materialName);
	}

	private static string LookupEffect(string folder, string material)
	{
		folder = "fx/impacts/" + folder + "/" + material;
		if (!effectDictionary.TryGetValue(folder, out string[] value))
		{
			value = GameManager.client.FindPrefabNames(folder);
			if (value == null || value.Length == 0)
			{
				effectDictionary.Add(folder, new string[1]
				{
					string.Empty
				});
				return string.Empty;
			}
			effectDictionary.Add(folder, value);
		}
		return value[UnityEngine.Random.Range(0, value.Length)];
	}
}
