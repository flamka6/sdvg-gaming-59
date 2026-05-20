// DecompilerFi decompiler from Assembly-CSharp.dll class: HeldEntity
using GameMenu;
using Network;
using ProtoBuf;
using System.Collections.Generic;
using UnityEngine;

public class HeldEntity : BaseEntity
{
	public class PunchEntry
	{
		public Vector3 amount;

		public float duration;

		public float startTime;

		public Vector3 amountAdded;
	}

	private List<PunchEntry> _punches = new List<PunchEntry>();

	protected ViewModel viewModel;

	protected bool isDeployed;

	public string handBone = "r_prop";

	public HoldType holdType = HoldType.pistol;

	protected uint ownerItemUID;

	public BasePlayer ownerPlayer
	{
		get
		{
			BaseEntity parentEntity = GetParentEntity();
			if (!parentEntity.IsValid())
			{
				return null;
			}
			BasePlayer basePlayer = parentEntity.ToPlayer();
			if (basePlayer == null)
			{
				return null;
			}
			if (basePlayer.IsDead())
			{
				return null;
			}
			return basePlayer;
		}
	}

	public Connection ownerConnection
	{
		get
		{
			BasePlayer ownerPlayer = this.ownerPlayer;
			if (ownerPlayer == null)
			{
				return null;
			}
			if (ownerPlayer.net == null)
			{
				return null;
			}
			return ownerPlayer.net.connection;
		}
	}

	public void AddPunch(Vector3 amount, float duration)
	{
		if (base.isClient)
		{
			PunchEntry punchEntry = new PunchEntry();
			punchEntry.startTime = Time.time;
			punchEntry.amount = amount;
			punchEntry.duration = duration;
			_punches.Add(punchEntry);
		}
	}

	[RPC_Client]
	public void CL_Punch(RPCMessage msg)
	{
		Vector3 amount = msg.read.Vector3();
		float duration = msg.read.Float();
		AddPunch(amount, duration);
	}

	public void SimPunches()
	{
		if (_punches.Count == 0 || !ownerPlayer)
		{
			return;
		}
		Vector3 vector = ownerPlayer.input.ClientLookVars();
		for (int num = _punches.Count - 1; num >= 0; num--)
		{
			PunchEntry punchEntry = _punches[num];
			Vector3 vector2 = punchEntry.amount - punchEntry.amountAdded;
			Vector3 vector3 = punchEntry.amount * (Time.deltaTime / punchEntry.duration);
			vector3 = ((!(vector3.magnitude < vector2.magnitude)) ? vector2 : vector3);
			vector += vector3;
			punchEntry.amountAdded += vector3;
			if (Time.time - punchEntry.startTime >= punchEntry.duration)
			{
				_punches.RemoveAt(num);
			}
		}
		ownerPlayer.input.SetViewVars(vector);
	}

	public override void ClientInit(Entity info)
	{
		base.ClientInit(info);
		viewModel = GetComponent<ViewModel>();
		if ((bool)viewModel)
		{
			viewModel.targetEntity = this;
		}
	}

	internal override void DoNetworkDestroy()
	{
		base.DoNetworkDestroy();
		if (isDeployed)
		{
			OnForceHolster();
		}
	}

	public override void PostNetworkUpdate()
	{
		base.PostNetworkUpdate();
		if (isDeployed && (GetParentEntity() == null || IsDisabled()))
		{
			OnForceHolster();
		}
		if ((bool)viewModel && (bool)viewModel.instance)
		{
			viewModel.instance.gameObject.BroadcastMessage("OnPostNetworkUpdate", this, SendMessageOptions.DontRequireReceiver);
		}
	}

	public virtual void EditViewAngles()
	{
	}

	public virtual void Frame()
	{
		if ((bool)viewModel)
		{
			viewModel.OnFrame();
		}
		SimPunches();
	}

	public virtual void OnTick(float delta)
	{
	}

	public virtual void OnDeploy()
	{
		if ((bool)viewModel)
		{
			viewModel.Deploy(this);
		}
		isDeployed = true;
		ownerPlayer.SendSignalBroadcast(Signal.Deploy);
	}

	public virtual void OnHolster()
	{
		if ((bool)viewModel)
		{
			viewModel.Holster();
		}
		OnHolstered();
	}

	public virtual void OnForceHolster()
	{
		if ((bool)viewModel)
		{
			viewModel.Clear();
		}
		OnHolstered();
	}

	public virtual void OnHolstered()
	{
		isDeployed = false;
	}

	public virtual void OnViewmodelEvent(string name)
	{
	}

	public virtual HoldType GetHoldType()
	{
		return holdType;
	}

	public virtual void ModifyCamera()
	{
	}

	public virtual void GetItemOptions(List<Option> options)
	{
	}

	protected Item GetOwnerItem()
	{
		BasePlayer ownerPlayer = this.ownerPlayer;
		if (ownerPlayer == null)
		{
			return null;
		}
		return ownerPlayer.inventory.FindItemUID(ownerItemUID);
	}

	public override Item GetItem()
	{
		return GetOwnerItem();
	}

	public ItemDefinition GetOwnerItemDefinition()
	{
		Item ownerItem = GetOwnerItem();
		if (ownerItem == null)
		{
			UnityEngine.Debug.LogWarning("GetOwnerItem - null!", this);
			return null;
		}
		return ownerItem.info;
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.heldEntity != null)
		{
			ownerItemUID = info.msg.heldEntity.itemUID;
		}
	}
}
