// DecompilerFi decompiler from Assembly-CSharp.dll class: ModelConditionTest
using System;
using System.Collections.Generic;
using UnityEngine;

public class ModelConditionTest : PrefabAttribute
{
	internal static List<BuildingBlock> staticBlockList = new List<BuildingBlock>();

	public virtual bool DoTest(GameObject obj)
	{
		return true;
	}

	protected static List<BuildingBlock> GetBuildingBlocks(Vector3 center, float radius, GameObject ignoreMe)
	{
		staticBlockList.Clear();
		int mask = LayerMask.GetMask("Construction");
		Collider[] array = Physics.OverlapSphere(center, radius, mask);
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			if (!(collider.gameObject == ignoreMe))
			{
				BuildingBlock buildingBlock = collider.gameObject.ToBaseEntity() as BuildingBlock;
				if (!(buildingBlock == null))
				{
					staticBlockList.Add(buildingBlock);
				}
			}
		}
		return staticBlockList;
	}

	protected override Type GetIndexedType()
	{
		return typeof(ModelConditionTest);
	}
}
