// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainTreeBatch
using System.Collections.Generic;
using UnityEngine;

public class TerrainTreeBatch : TerrainExtension
{
	public static bool pendingRefresh = true;

	private TerrainData data;

	private List<TreeMesh> treeInstances = new List<TreeMesh>();

	private static List<GameObject> treePrototypes = new List<GameObject>();

	private TreeInstance[] currentTreeInstances = new TreeInstance[0];

	private TreePrototype[] currentTreePrototypes = new TreePrototype[0];

	public bool PrototypeRebuildRequired => currentTreePrototypes == null || currentTreePrototypes.Length != treePrototypes.Count;

	public override void Setup()
	{
		data = terrain.terrainData;
	}

	public void Refresh()
	{
		if (PrototypeRebuildRequired)
		{
			RebuildPrototypes();
		}
		RebuildInstances();
	}

	public void OnDisable()
	{
		if (!(data == null))
		{
			TreeInstance[] array = new TreeInstance[0];
			data.treeInstances = array;
			TreePrototype[] array2 = new TreePrototype[0];
			data.treePrototypes = array2;
		}
	}

	private void RebuildPrototypes()
	{
		currentTreePrototypes = new TreePrototype[treePrototypes.Count];
		for (int i = 0; i < currentTreePrototypes.Length; i++)
		{
			TreePrototype treePrototype = new TreePrototype();
			treePrototype.prefab = treePrototypes[i];
			treePrototype.bendFactor = 1f;
			currentTreePrototypes[i] = treePrototype;
		}
		data.treePrototypes = currentTreePrototypes;
	}

	private void RebuildInstances()
	{
		treeInstances.RemoveAll((TreeMesh item) => item == null);
		currentTreeInstances = new TreeInstance[treeInstances.Count];
		for (int i = 0; i < currentTreeInstances.Length; i++)
		{
			TreeMesh treeMesh = treeInstances[i];
			treeMesh.BatchNotify(i);
			currentTreeInstances[i] = treeMesh.CreateInstance();
		}
		data.treeInstances = currentTreeInstances;
		pendingRefresh = false;
	}

	public static int Register(TreeMesh tree)
	{
		int num = treePrototypes.IndexOf(tree.Prefab);
		if (num >= 0)
		{
			return num;
		}
		treePrototypes.Add(tree.Prefab);
		return treePrototypes.Count - 1;
	}

	public int Add(TreeMesh tree)
	{
		treeInstances.Add(tree);
		return treeInstances.Count - 1;
	}

	public void Remove(TreeMesh tree, int idx)
	{
		if (idx >= 0)
		{
			if (idx < treeInstances.Count)
			{
				treeInstances[idx] = null;
			}
			if (idx < data.treeInstanceCount)
			{
				TreeInstance treeInstance = data.GetTreeInstance(idx);
				treeInstance.heightScale = (treeInstance.widthScale = 0f);
				data.SetTreeInstance(idx, treeInstance);
			}
		}
	}
}
