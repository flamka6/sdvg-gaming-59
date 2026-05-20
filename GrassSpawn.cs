// DecompilerFi decompiler from Assembly-CSharp.dll class: GrassSpawn
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrassSpawn : MonoBehaviour, IClientComponent
{
	public static List<GrassSpawn> Instances = new List<GrassSpawn>();

	public Material Material;

	public bool ReceiveShadows = true;

	public bool CastShadows;

	public GrassMesh[] Types;

	public int PatchCount = 10;

	public int PatchSize = 30;

	public float MeshDensity = 2f;

	public float MeshScaling = 0.5f;

	public float MeshCutoff = 0.2f;

	public float MeshTapering = 0.2f;

	internal Transform Anchor;

	internal GrassMeshInfo MainMeshInfo = new GrassMeshInfo();

	internal GrassMeshInfo ThreadMeshInfo = new GrassMeshInfo();

	private GrassPatch[] patches;

	public int MeshCount
	{
		get;
		private set;
	}

	public static void RefreshAll(bool force = false)
	{
		foreach (GrassSpawn instance in Instances)
		{
			instance.Refresh(force);
		}
	}

	public static void RemoveAll()
	{
		foreach (GrassSpawn instance in Instances)
		{
			instance.FreePatches();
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
		GrassPatch[] array = patches;
		foreach (GrassPatch grassPatch in array)
		{
			if (grassPatch.Shift() || force)
			{
				grassPatch.Spawn();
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
		if (!Bootstrap.isPresent)
		{
			Invoke("Refresh_ContextMenu", 1f);
		}
	}

	protected void OnDisable()
	{
		Instances.Remove(this);
	}

	private void InitPatches()
	{
		if (patches != null)
		{
			return;
		}
		patches = new GrassPatch[PatchCount * PatchCount];
		for (int i = 0; i < PatchCount; i++)
		{
			for (int j = 0; j < PatchCount; j++)
			{
				patches[j * PatchCount + i] = GrassPatch.CreateNew(this, i, j);
			}
		}
		int num = Mathf.RoundToInt(MeshDensity * (float)PatchSize * (float)PatchSize);
		int num2 = 0;
		GrassMesh[] types = Types;
		foreach (GrassMesh grassMesh in types)
		{
			num2 = Mathf.Max(num2, grassMesh.Vertices);
		}
		if (num * num2 >= 65000)
		{
			UnityEngine.Debug.LogError("Grass density too high for the selected patch size!");
		}
		else
		{
			MeshCount = num;
		}
		StopCoroutine("UpdateCoroutine");
		StartCoroutine("UpdateCoroutine");
	}

	private void FreePatches()
	{
		if (patches != null)
		{
			StopCoroutine("UpdateCoroutine");
			GrassPatch[] array = patches;
			foreach (GrassPatch obj in array)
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
				GrassPatch patch = patches[i];
				if (patch.Shift())
				{
					yield return StartCoroutine(patch.SpawnAsync());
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
