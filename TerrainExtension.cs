// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainExtension
using Facepunch;
using UnityEngine;

[RequireComponent(typeof(TerrainMeta))]
public abstract class TerrainExtension : MonoBehaviour
{
	internal Terrain terrain;

	internal TerrainConfig config;

	public void Init(Terrain terrain, TerrainConfig config)
	{
		this.terrain = terrain;
		this.config = config;
	}

	public virtual void Setup()
	{
	}

	public virtual void PostSetup()
	{
	}

	public void LogSize(object obj, ulong size)
	{
		UnityEngine.Debug.Log(obj.GetType() + " allocated: " + Number.FormatMemory(size));
	}
}
