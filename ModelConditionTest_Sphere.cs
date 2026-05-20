// DecompilerFi decompiler from Assembly-CSharp.dll class: ModelConditionTest_Sphere
using System.Collections.Generic;
using UnityEngine;

public class ModelConditionTest_Sphere : ModelConditionTest
{
	public float findRadius = 0.1f;

	public bool wantEmpty;

	private void OnDrawGizmos()
	{
		Gizmos.color = ((!wantEmpty) ? Color.red : Color.green);
		Gizmos.DrawSphere(base.transform.position, findRadius);
	}

	public override bool DoTest(GameObject obj)
	{
		Vector3 center = obj.transform.position + obj.transform.rotation * worldPosition;
		List<BuildingBlock> buildingBlocks = ModelConditionTest.GetBuildingBlocks(center, findRadius, obj);
		if (wantEmpty)
		{
			return buildingBlocks.Count == 0;
		}
		return buildingBlocks.Count != 0;
	}
}
