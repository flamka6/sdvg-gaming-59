// DecompilerFi decompiler from Assembly-CSharp.dll class: HitTest
using ProtoBuf;
using UnityEngine;

public class HitTest
{
	public Ray AttackRay;

	public float Radius;

	public float MaxDistance;

	public RaycastHit RayHit;

	public bool DidHit;

	public GameObject gameObject;

	public Collider collider;

	public BaseEntity ignoreEntity;

	public BaseEntity HitEntity;

	public Vector3 HitPoint;

	public Vector3 HitNormal;

	public float HitDistance;

	public Transform HitTransform;

	public uint HitPart;

	public string HitMaterial;

	public Vector3 HitPointWorld()
	{
		if (HitEntity != null)
		{
			Transform transform = HitTransform;
			if (!transform)
			{
				transform = HitEntity.transform;
			}
			return transform.localToWorldMatrix.MultiplyPoint(HitPoint);
		}
		return HitPoint;
	}

	public Attack BuildAttackMessage()
	{
		uint num = 0u;
		uint num2 = 0u;
		if ((bool)HitTransform && (bool)HitEntity && HitEntity.transform != HitTransform)
		{
			num = StringPool.Get(HitTransform.name);
			if (num == 0)
			{
				UnityEngine.Debug.LogWarning("Unpooled bone name: " + HitTransform.name + " (" + HitTransform.gameObject + ")");
			}
		}
		if (!string.IsNullOrEmpty(HitMaterial))
		{
			num2 = StringPool.Get(HitMaterial);
			if (num2 == 0)
			{
				UnityEngine.Debug.LogWarning("Unpooled Material Name: " + HitMaterial);
			}
		}
		Attack attack = new Attack();
		attack.pointStart = AttackRay.origin;
		attack.pointEnd = AttackRay.origin + AttackRay.direction * MaxDistance;
		attack.hitMaterialID = num2;
		if (DidHit)
		{
			if (HitEntity.IsValid())
			{
				Transform transform = HitTransform;
				if (!transform)
				{
					transform = HitEntity.transform;
				}
				attack.hitID = HitEntity.net.ID;
				attack.hitBone = num;
				attack.hitPartID = HitPart;
				attack.hitPositionWorld = transform.localToWorldMatrix.MultiplyPoint(HitPoint);
				attack.hitPositionLocal = HitPoint;
				attack.hitNormalWorld = transform.localToWorldMatrix.MultiplyVector(HitNormal);
				attack.hitNormalLocal = HitNormal;
			}
			else
			{
				attack.hitID = 0u;
				attack.hitBone = 0u;
				attack.hitPositionWorld = HitPoint;
				attack.hitPositionLocal = HitPoint;
				attack.hitNormalWorld = HitNormal;
				attack.hitNormalLocal = HitNormal;
			}
		}
		return attack;
	}
}
