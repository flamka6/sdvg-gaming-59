// DecompilerFi decompiler from Assembly-CSharp.dll class: TreeMesh
using System;
using UnityEngine;

public class TreeMesh : BasePrefab, INeedsToStartDisabled, IEditorEnabled
{
	public GameObject Prefab;

	public Collider ServerCollider;

	public Collider ClientCollider;

	[HideInInspector]
	public int ID;

	private int batchIndex;

	private GameObject Placeholder;

	protected void OnEnable()
	{
		if (isClient)
		{
			if ((bool)TerrainMeta.TreeBatch)
			{
				batchIndex = TerrainMeta.TreeBatch.Add(this);
			}
			if (Placeholder == null && !TerrainTreeBatch.pendingRefresh)
			{
				InstantiatePlaceholder();
			}
		}
	}

	protected void OnDisable()
	{
		if (isClient && (bool)TerrainMeta.TreeBatch)
		{
			TerrainMeta.TreeBatch.Remove(this, batchIndex);
		}
	}

	public void BatchNotify(int idx)
	{
		batchIndex = idx;
		if ((bool)Placeholder)
		{
			UnityEngine.Object.DestroyImmediate(Placeholder);
			Placeholder = null;
		}
	}

	public TreeInstance CreateInstance()
	{
		TreeInstance result = default(TreeInstance);
		result.color = (result.lightmapColor = Color.white);
		Vector3 localScale = base.transform.localScale;
		result.heightScale = (result.widthScale = localScale.y);
		result.prototypeIndex = ID;
		result.position = TerrainMeta.Normalize(base.transform.position);
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		result.rotation = eulerAngles.y * ((float)Math.PI / 180f);
		return result;
	}

	private void InstantiatePlaceholder()
	{
		Placeholder = (UnityEngine.Object.Instantiate(Prefab, base.transform.position, base.transform.rotation) as GameObject);
		Placeholder.name = "Placeholder";
		Placeholder.transform.parent = base.transform;
		Placeholder.transform.localScale = Vector3.one;
		Transform[] componentsInChildren = Placeholder.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			transform.gameObject.layer = base.gameObject.layer;
		}
		Collider[] componentsInChildren2 = Placeholder.GetComponentsInChildren<Collider>(includeInactive: true);
		foreach (Collider collider in componentsInChildren2)
		{
			UnityEngine.Object.DestroyImmediate(collider.gameObject);
		}
		Rigidbody[] componentsInChildren3 = Placeholder.GetComponentsInChildren<Rigidbody>(includeInactive: true);
		foreach (Rigidbody obj in componentsInChildren3)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
	}

	public override void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside)
	{
		base.PreProcess(process, rootObj, name, serverside, clientside);
		if (ServerCollider != ClientCollider)
		{
			if (clientside)
			{
				if ((bool)ServerCollider)
				{
					process.RemoveComponent(ServerCollider);
					ServerCollider = null;
				}
			}
			else if ((bool)ClientCollider)
			{
				process.RemoveComponent(ClientCollider);
				ClientCollider = null;
			}
		}
		if (clientside)
		{
			ID = TerrainTreeBatch.Register(this);
		}
	}
}
