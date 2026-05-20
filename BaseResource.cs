// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseResource
using ProtoBuf;
using System;
using System.Collections.Generic;
using UnityEngine;

public class BaseResource : BaseCombatEntity
{
	[Serializable]
	public class ResourceStage
	{
		public float health;

		public Mesh renderMesh;

		public Mesh collisionMesh;
	}

	protected MeshFilter meshFilter;

	public List<ResourceStage> stages = new List<ResourceStage>();

	public int stage;

	protected MeshCollider meshCollider;

	public override void ClientInit(Entity info)
	{
		meshFilter = GetComponentInChildren<MeshFilter>();
		meshCollider = GetComponent<MeshCollider>();
		base.ClientInit(info);
		UpdateStage();
	}

	[RPC_Client]
	private void ResourceUpdate(RPCMessage packet)
	{
		ProtoBuf.BaseResource baseResource = ProtoBuf.BaseResource.Deserialize(packet.read.BytesWithSize());
		base.health = baseResource.health;
		stage = baseResource.stage;
		UpdateStage();
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.resource != null)
		{
			base.health = info.msg.resource.health;
			int num = info.msg.resource.stage;
			if (num != stage)
			{
				stage = num;
				UpdateStage();
			}
		}
	}

	public override void OnAttacked(HitInfo info)
	{
	}

	private void UpdateStage()
	{
		if (stages.Count == 0)
		{
			return;
		}
		ResourceStage resourceStage = stages[stage];
		if (resourceStage == null)
		{
			UnityEngine.Debug.LogWarning("BaseResource: invalid stage " + stage);
			return;
		}
		if ((bool)meshFilter)
		{
			meshFilter.sharedMesh = resourceStage.renderMesh;
		}
		if ((bool)meshCollider)
		{
			meshCollider.sharedMesh = resourceStage.collisionMesh;
		}
	}
}
