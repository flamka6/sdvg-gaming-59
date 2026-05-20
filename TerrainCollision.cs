// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainCollision
using System.Collections.Generic;
using UnityEngine;

public class TerrainCollision : TerrainExtension
{
	private Dictionary<Collider, List<Collider>> ignoredColliders;

	private TerrainCollider terrainCollider;

	private int layerMask;

	public override void Setup()
	{
		ignoredColliders = new Dictionary<Collider, List<Collider>>();
		terrainCollider = terrain.GetComponent<TerrainCollider>();
		layerMask = LayerMask.GetMask("Terrain Trigger");
	}

	public void Clear()
	{
		if ((bool)terrainCollider)
		{
			foreach (Collider key in ignoredColliders.Keys)
			{
				Physics.IgnoreCollision(key, terrainCollider, ignore: false);
			}
			ignoredColliders.Clear();
		}
	}

	public void Reset(Collider collider)
	{
		if ((bool)terrainCollider && (bool)collider)
		{
			Physics.IgnoreCollision(collider, terrainCollider, ignore: false);
			ignoredColliders.Remove(collider);
		}
	}

	public bool GetIgnore(Vector3 pos)
	{
		try
		{
			return Physics.CheckSphere(pos, 0.01f, layerMask);
			IL_0017:
			bool result;
			return result;
		}
		finally
		{
		}
	}

	public bool GetIgnore(RaycastHit hit)
	{
		return hit.collider is TerrainCollider && GetIgnore(hit.point);
	}

	public bool GetIgnore(Collider collider)
	{
		if (!terrainCollider || !collider)
		{
			return false;
		}
		return ignoredColliders.ContainsKey(collider);
	}

	public void SetIgnore(Collider collider, Collider trigger, bool ignore = true)
	{
		if (!terrainCollider || !collider)
		{
			return;
		}
		if (!GetIgnore(collider))
		{
			if (ignore)
			{
				List<Collider> list = new List<Collider>();
				list.Add(trigger);
				List<Collider> value = list;
				Physics.IgnoreCollision(collider, terrainCollider, ignore: true);
				ignoredColliders.Add(collider, value);
			}
			return;
		}
		List<Collider> list2 = ignoredColliders[collider];
		if (ignore)
		{
			if (!list2.Contains(trigger))
			{
				list2.Add(trigger);
			}
		}
		else if (list2.Contains(trigger))
		{
			list2.Remove(trigger);
			if (list2.Count == 0)
			{
				Physics.IgnoreCollision(collider, terrainCollider, ignore: false);
				ignoredColliders.Remove(collider);
			}
		}
	}
}
