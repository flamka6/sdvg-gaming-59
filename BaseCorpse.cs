// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseCorpse
using ProtoBuf;
using System;
using UnityEngine;

public class BaseCorpse : BaseCombatEntity
{
	public string ragdollPrefab = string.Empty;

	public BaseEntity parentEnt;

	[NonSerialized]
	internal ResourceDispenser resourceDispenser;

	internal GameObject ragdollEntity;

	public override void ClientInit(Entity info)
	{
		base.ClientInit(info);
		if (!(ragdollPrefab != string.Empty))
		{
			return;
		}
		ragdollEntity = GameManager.client.CreatePrefab(ragdollPrefab, base.transform.position, base.transform.rotation, active: false);
		ragdollEntity.transform.parent = base.transform;
		ragdollEntity.Identity();
		Ragdoll component = ragdollEntity.GetComponent<Ragdoll>();
		if (component == null)
		{
			UnityEngine.Debug.LogError(ragdollPrefab + " being used as a ragdoll but doesn't have a Ragdoll component!");
			return;
		}
		if (parentEnt != null && info.createdThisFrame)
		{
			component.CopyBonesFrom(parentEnt.GetModel());
			parentEnt.OnBecameRagdoll(component);
		}
		ragdollEntity.SetActive(value: true);
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.corpse != null)
		{
			Load(info.msg.corpse);
		}
	}

	private void Load(Corpse corpse)
	{
		if (base.isServer)
		{
		}
		if (base.isClient)
		{
			parentEnt = (BaseNetworkable.clientEntities.Find(corpse.parentID) as BaseEntity);
		}
	}

	public override void OnAttacked(HitInfo info)
	{
		Collider[] array = Physics.OverlapSphere(info.HitPositionWorld, 0.5f, LayerMask.GetMask("Ragdoll"));
		foreach (Collider collider in array)
		{
			Rigidbody component = collider.GetComponent<Rigidbody>();
			if ((bool)component)
			{
				component.AddForceAtPosition(info.attackNormal * 1f, info.HitPositionWorld, ForceMode.Impulse);
			}
		}
	}
}
