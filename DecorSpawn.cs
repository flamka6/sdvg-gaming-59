// DecompilerFi decompiler from Assembly-CSharp.dll class: DecorSpawn
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DecorSpawn : MonoBehaviour
{
	public static List<DecorSpawn> Instances = new List<DecorSpawn>();

	public SpawnFilter Filter;

	public string ResourceFolder = string.Empty;

	public uint Seed;

	public float ObjectCutoff = 0.2f;

	public float ObjectTapering = 0.2f;

	public int ObjectsPerPatch = 10;

	public float ClusterRadius = 2f;

	public int ClusterSizeMin = 1;

	public int ClusterSizeMax = 10;

	public int PatchCount = 8;

	public int PatchSize = 100;

	public bool LOD = true;

	internal Transform Anchor;

	internal Prefab[] Prefabs;

	private DecorPatch[] patches;

	public static void RefreshAll(bool force = false)
	{
		foreach (DecorSpawn instance in Instances)
		{
			instance.Refresh(force);
		}
	}

	public static void RemoveAll(bool force = false)
	{
		foreach (DecorSpawn instance in Instances)
		{
			if (instance.LOD || force)
			{
				instance.FreePatches();
			}
		}
	}

	public void Refresh(bool force = false)
	{
		Anchor = MainCamera.mainCamera.transform;
		if (!Anchor)
		{
			return;
		}
		InitPatches();
		DecorPatch[] array = patches;
		foreach (DecorPatch decorPatch in array)
		{
			if (decorPatch.Shift() || force)
			{
				decorPatch.Spawn();
			}
		}
	}

	[ContextMenu("Refresh All")]
	private void RefreshAll_ContextMenu()
	{
		RefreshAll(force: true);
	}

	[ContextMenu("Refresh")]
	private void Refresh_ContextMenu()
	{
		Refresh(force: true);
	}

	protected void OnEnable()
	{
		Instances.Add(this);
	}

	protected void OnDisable()
	{
		Instances.Remove(this);
	}

	private void InitPatches()
	{
		if (Prefabs == null)
		{
			Prefabs = Prefab.Load("autospawn/" + ResourceFolder);
			if (Prefabs == null || Prefabs.Length == 0)
			{
				return;
			}
		}
		if (patches != null)
		{
			return;
		}
		patches = new DecorPatch[PatchCount * PatchCount];
		for (int i = 0; i < PatchCount; i++)
		{
			for (int j = 0; j < PatchCount; j++)
			{
				patches[j * PatchCount + i] = DecorPatch.CreateNew(this, i, j);
			}
		}
		StopCoroutine("UpdateCoroutine");
		StartCoroutine("UpdateCoroutine");
	}

	private void FreePatches()
	{
		if (patches != null)
		{
			StopCoroutine("UpdateCoroutine");
			DecorPatch[] array = patches;
			foreach (DecorPatch obj in array)
			{
				UnityEngine.Object.Destroy(obj);
			}
			patches = null;
		}
	}

	private IEnumerator UpdateCoroutine()
	{
		yield return new WaitForEndOfFrame();
		while (patches != null)
		{
			for (int i = 0; i < patches.Length; i++)
			{
				DecorPatch patch = patches[i];
				if (patch.Shift())
				{
					patch.Spawn();
					yield return new WaitForEndOfFrame();
				}
				if (patches == null)
				{
					break;
				}
			}
			yield return new WaitForEndOfFrame();
		}
	}
}
