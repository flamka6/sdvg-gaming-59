// DecompilerFi decompiler from Assembly-CSharp.dll class: SkinnedMeshCollision
using System;
using System.Collections.Generic;
using UnityEngine;

public class SkinnedMeshCollision : BaseCollision
{
	[NonSerialized]
	public SkinnedMeshCollider[] colliders;

	[ContextMenu("Rebuild Bones")]
	private void RebuildBones()
	{
		colliders = model.gameObject.GetComponentsInChildren<SkinnedMeshCollider>();
		SkinnedMeshCollider[] array = colliders;
		foreach (SkinnedMeshCollider skinnedMeshCollider in array)
		{
			if (!(skinnedMeshCollider == null))
			{
				skinnedMeshCollider.Rebuild();
			}
		}
	}

	public override void TraceTest(HitTest test, List<GameTrace.TraceInfo> hits)
	{
		RebuildBones();
		if (colliders == null || colliders.Length == 0)
		{
			return;
		}
		bool flag = false;
		SkinnedMeshCollider[] array = colliders;
		foreach (SkinnedMeshCollider skinnedMeshCollider in array)
		{
			if (skinnedMeshCollider == null)
			{
				continue;
			}
			MeshCollider component = skinnedMeshCollider.GetComponent<MeshCollider>();
			if (component == null)
			{
				continue;
			}
			component.enabled = true;
			if (!component.Raycast(test.AttackRay, out RaycastHit hitInfo, test.MaxDistance))
			{
				if (test.Radius > 0f)
				{
					RaycastHit[] array2 = Physics.SphereCastAll(test.AttackRay, test.Radius, test.MaxDistance - test.Radius);
					RaycastHit[] array3 = array2;
					for (int j = 0; j < array3.Length; j++)
					{
						RaycastHit raycastHit = array3[j];
						if (!(raycastHit.collider != component))
						{
							hitInfo = raycastHit;
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					component.enabled = false;
					continue;
				}
			}
			component.enabled = false;
			GameTrace.TraceInfo item = default(GameTrace.TraceInfo);
			item.distance = hitInfo.distance;
			item.bone = Model.GetTransform(Owner.transform, hitInfo.point, Owner);
			item.partID = skinnedMeshCollider.colliderInfo.hash;
			item.point = hitInfo.point;
			item.normal = hitInfo.normal;
			item.entity = Owner;
			item.collider = component;
			if (skinnedMeshCollider.colliderInfo.physicMaterial != null)
			{
				item.material = skinnedMeshCollider.colliderInfo.physicMaterial;
			}
			if (test.HitTransform != null && flag)
			{
				item.point = test.HitTransform.transform.position;
				item.normal = test.HitTransform.transform.forward;
			}
			hits.Add(item);
		}
	}
}
