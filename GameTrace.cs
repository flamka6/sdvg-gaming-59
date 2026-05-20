// DecompilerFi decompiler from Assembly-CSharp.dll class: GameTrace
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class GameTrace
{
	public struct TraceInfo
	{
		public float distance;

		public BaseEntity entity;

		public Vector3 point;

		public Vector3 normal;

		public Transform bone;

		public PhysicMaterial material;

		public uint partID;

		public Collider collider;
	}

	private static List<TraceInfo> hitList = new List<TraceInfo>();

	private static void CollectCustom(HitTest info, List<TraceInfo> hitList, LayerMask mask)
	{
		RaycastHit[] array = Physics.SphereCastAll(info.AttackRay.origin - info.AttackRay.direction * 4f, 4f, info.AttackRay.direction, info.MaxDistance + 8f, LayerMask.GetMask("Game Trace"));
		RaycastHit[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit hit = array2[i];
			if (hit.collider.enabled && (!TerrainMeta.Collision || !TerrainMeta.Collision.GetIgnore(hit)))
			{
				BaseCollision component = hit.collider.GetComponent<BaseCollision>();
				if (!(component == null))
				{
					component.CustomTraceTest(info, hitList);
				}
			}
		}
	}

	private static void CollectRegular(HitTest info, List<TraceInfo> hitList, LayerMask mask)
	{
		IOrderedEnumerable<RaycastHit> orderedEnumerable = (info.Radius != 0f) ? (from h in Physics.SphereCastAll(info.AttackRay, info.Radius, info.MaxDistance, mask)
			orderby h.distance
			select h) : (from h in Physics.RaycastAll(info.AttackRay, info.MaxDistance, mask)
			orderby h.distance
			select h);
		foreach (RaycastHit item in orderedEnumerable)
		{
			if (item.collider.enabled && !item.collider.isTrigger)
			{
				BaseCollision component = item.collider.GetComponent<BaseCollision>();
				if (!(component != null) && (!TerrainMeta.Collision || !TerrainMeta.Collision.GetIgnore(item)))
				{
					TraceInfo traceInfo = default(TraceInfo);
					traceInfo.distance = item.distance;
					traceInfo.partID = 0u;
					traceInfo.point = item.point;
					traceInfo.normal = item.normal;
					traceInfo.collider = item.collider;
					traceInfo.material = item.collider.sharedMaterial;
					traceInfo.entity = item.collider.gameObject.ToBaseEntity();
					if (!(traceInfo.entity != null) || !hitList.Any((TraceInfo x) => x.entity == traceInfo.entity))
					{
						traceInfo.bone = Model.GetTransform(item.collider.transform, item.point, traceInfo.entity);
						hitList.Add(traceInfo);
					}
				}
			}
		}
	}

	public static bool Trace(HitTest info, LayerMask mask)
	{
		hitList.Clear();
		CollectCustom(info, hitList, mask);
		CollectRegular(info, hitList, mask);
		if (hitList.Count == 0)
		{
			return false;
		}
		foreach (TraceInfo item in from x in hitList
			orderby x.distance
			select x)
		{
			TraceInfo current = item;
			if (!current.entity || (!current.entity.isServer && !(info.ignoreEntity == current.entity)))
			{
				UpdateHitTest(current, info);
				return true;
			}
		}
		return info.DidHit;
	}

	private static void UpdateHitTest(TraceInfo info, HitTest test)
	{
		test.DidHit = true;
		test.HitEntity = info.entity;
		test.HitDistance = info.distance;
		test.HitMaterial = ((!(info.material != null)) ? "generic" : info.material.name);
		test.HitPart = info.partID;
		test.HitTransform = info.bone;
		test.HitPoint = info.point;
		test.HitNormal = info.normal;
		test.collider = info.collider;
		test.gameObject = info.collider.gameObject;
		if (test.HitTransform != null)
		{
			test.HitPoint = test.HitTransform.worldToLocalMatrix.MultiplyPoint3x4(info.point);
			test.HitNormal = test.HitTransform.worldToLocalMatrix.MultiplyVector(info.normal);
		}
	}
}
