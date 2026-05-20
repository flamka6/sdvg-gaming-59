// DecompilerFi decompiler from Assembly-CSharp.dll class: GameManifest
using System;
using UnityEngine;

public class GameManifest : ScriptableObject
{
	[Serializable]
	public struct PooledString
	{
		public string str;

		public uint hash;
	}

	[Serializable]
	public class MeshColliderInfo
	{
		[HideInInspector]
		public string name;

		[HideInInspector]
		public uint hash;

		public PhysicMaterial physicMaterial;

		public ProtectionProperties protection;
	}

	[Serializable]
	public class PrefabProperties
	{
		public enum Type
		{
			Generic,
			ConstructionSkin
		}

		public string name;

		public uint hash;

		public ProtectionProperties[] protections;

		public bool needsWarmup;

		public uint dependant;

		public Type type;
	}

	internal static GameManifest loadedManifest;

	public uint hash;

	public string[] resourceFiles;

	public PooledString[] pooledStrings;

	public MeshColliderInfo[] meshColliders;

	public PrefabProperties[] prefabProperties;

	public static GameManifest Get()
	{
		if (loadedManifest != null)
		{
			return loadedManifest;
		}
		loadedManifest = Resources.Load<GameManifest>("manifest");
		return loadedManifest;
	}
}
