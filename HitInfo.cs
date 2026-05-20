// DecompilerFi decompiler from Assembly-CSharp.dll class: HitInfo
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;

public class HitInfo
{
	public BaseEntity Initiator;

	public AttackEntity Weapon;

	public bool DoHitEffects = true;

	public bool IsPredicting;

	public Connection Predicted;

	public bool DidHit;

	public BaseEntity HitEntity;

	public uint HitBone;

	public uint HitPart;

	public uint HitMaterial;

	public Vector3 HitPositionWorld;

	public Vector3 HitPositionLocal;

	public Vector3 HitNormalWorld;

	public Vector3 HitNormalLocal;

	public Vector3 PointStart;

	public Vector3 PointEnd;

	public int ProjectileID;

	public Vector3 HitVelocity;

	public PhysicMaterial material;

	public DamageTypeList damageTypes = new DamageTypeList();

	public bool CanGather;

	public bool DidGather;

	public Vector3 attackNormal => (PointEnd - PointStart).normalized;

	public bool hasDamage => damageTypes.Total() > 0f;

	public bool isHeadshot
	{
		get
		{
			if (HitEntity == null)
			{
				return false;
			}
			BaseCombatEntity baseCombatEntity = HitEntity as BaseCombatEntity;
			if (baseCombatEntity == null)
			{
				return false;
			}
			if (baseCombatEntity == null)
			{
				return false;
			}
			return baseCombatEntity.skeletonProperties.FindBone(HitBone)?.HasFlag(SkeletonProperties.BoneFlags.IsHead) ?? false;
		}
	}

	public Translate.Phrase boneName
	{
		get
		{
			if (HitEntity == null)
			{
				return null;
			}
			BaseCombatEntity baseCombatEntity = HitEntity as BaseCombatEntity;
			if (baseCombatEntity == null)
			{
				return null;
			}
			if (baseCombatEntity == null)
			{
				return null;
			}
			return baseCombatEntity.skeletonProperties.FindBone(HitBone)?.name;
		}
	}

	public HitInfo()
	{
	}

	public HitInfo(BaseEntity attacker, DamageType type, float damageAmount, Vector3 vhitPosition)
	{
		Initiator = attacker;
		HitPositionWorld = vhitPosition;
		damageTypes.Add(type, damageAmount);
	}

	public void LoadFromAttack(Attack attack, bool serverSide)
	{
		HitEntity = null;
		PointStart = attack.pointStart;
		PointEnd = attack.pointEnd;
		if (attack.hitID != 0)
		{
			DidHit = true;
			if (!serverSide)
			{
				HitEntity = (BaseNetworkable.clientEntities.Find(attack.hitID) as BaseEntity);
			}
			if ((bool)HitEntity)
			{
				HitBone = attack.hitBone;
				HitPart = attack.hitPartID;
			}
		}
		DidHit = true;
		HitPositionLocal = attack.hitPositionLocal;
		HitPositionWorld = attack.hitPositionWorld;
		HitNormalLocal = attack.hitNormalLocal;
		HitNormalWorld = attack.hitNormalWorld;
		HitMaterial = attack.hitMaterialID;
	}
}
