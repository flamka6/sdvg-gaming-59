// DecompilerFi decompiler from Assembly-CSharp.dll class: Item
using ProtoBuf;
using Rust;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Item
{
	[Flags]
	public enum Flag
	{
		None = 0x0,
		Placeholder = 0x1,
		IsOn = 0x2,
		OnFire = 0x4,
		IsLocked = 0x8,
		Cooking = 0x10
	}

	public string amountTextOverride;

	private float _condition;

	private float _maxCondition = 100f;

	public ItemDefinition info;

	public uint uid;

	public bool dirty;

	public bool isBlueprint;

	public int amount = 1;

	public int position;

	public float busyTime;

	public float removeTime;

	public float fuel;

	public bool isServer;

	public ProtoBuf.Item.InstanceData instanceData;

	public Flag flags;

	public ItemContainer contents;

	public Item parentItem;

	public ItemContainer parent;

	private EntityRef worldEnt;

	private EntityRef heldEntity;

	public float condition
	{
		get
		{
			return _condition;
		}
		set
		{
			_condition = Mathf.Clamp(value, 0f, maxCondition);
		}
	}

	public float maxCondition
	{
		get
		{
			return _maxCondition;
		}
		set
		{
			_maxCondition = Mathf.Clamp(value, 0f, info.condition.max);
		}
	}

	public float conditionNormalized
	{
		get
		{
			if (!hasCondition)
			{
				return 1f;
			}
			return condition / maxCondition;
		}
	}

	public bool hasCondition
	{
		get
		{
			if (isBlueprint)
			{
				return false;
			}
			return info != null && info.condition.enabled && info.condition.max > 0f;
		}
	}

	public bool isBroken => hasCondition && condition <= 0f;

	public float temperature
	{
		get
		{
			if (parent != null)
			{
				return parent.temperature;
			}
			return 15f;
		}
	}

	public event Action<Item> OnDirty;

	public void UpdateAmountDisplay(Text text)
	{
		if (amountTextOverride != null)
		{
			text.enabled = true;
			text.text = amountTextOverride;
		}
		else if (amount > 1)
		{
			text.enabled = true;
			text.text = $"x{amount}";
		}
		else
		{
			text.enabled = false;
		}
	}

	public bool HasFlag(Flag f)
	{
		return (flags & f) == f;
	}

	public void SetFlag(Flag f, bool b)
	{
		if (b)
		{
			flags |= f;
		}
		else
		{
			flags &= ~f;
		}
	}

	public bool IsOn()
	{
		return HasFlag(Flag.IsOn);
	}

	public bool IsOnFire()
	{
		return HasFlag(Flag.OnFire);
	}

	public bool IsLocked()
	{
		return HasFlag(Flag.IsLocked) || (parent != null && parent.locked);
	}

	public void MarkDirty()
	{
		OnChanged();
		dirty = true;
		if (parentItem != null)
		{
			parentItem.MarkDirty();
		}
		if (this.OnDirty != null)
		{
			this.OnDirty(this);
		}
	}

	public void OnChanged()
	{
	}

	public bool IsChildContainer(ItemContainer c)
	{
		if (contents == null)
		{
			return false;
		}
		if (contents == c)
		{
			return true;
		}
		foreach (Item item in contents.itemList)
		{
			if (item.IsChildContainer(c))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsBusy()
	{
		if (busyTime > Time.time)
		{
			return true;
		}
		return false;
	}

	public void BusyFor(float fTime)
	{
		busyTime = Time.time + fTime;
	}

	public void Remove(float fTime)
	{
		if (!(removeTime > 0f))
		{
			removeTime = Time.time + fTime;
			this.OnDirty = null;
			position = -1;
		}
	}

	internal void DoRemove()
	{
		this.OnDirty = null;
		if (contents != null)
		{
			contents.Kill();
			contents = null;
		}
	}

	public void SwitchOnOff(bool bNewState, BasePlayer player)
	{
		if (HasFlag(Flag.IsOn) != bNewState)
		{
			SetFlag(Flag.IsOn, bNewState);
			MarkDirty();
		}
	}

	public void LockUnlock(bool bNewState, BasePlayer player)
	{
		if (HasFlag(Flag.IsLocked) != bNewState)
		{
			SetFlag(Flag.IsLocked, bNewState);
			MarkDirty();
		}
	}

	public BasePlayer GetOwnerPlayer()
	{
		if (parent == null)
		{
			return null;
		}
		return parent.GetOwnerPlayer();
	}

	public bool CanBeHeld()
	{
		if (isBroken)
		{
			return false;
		}
		return true;
	}

	public bool CanStack(Item item)
	{
		if (item == this)
		{
			return false;
		}
		if (item.isBlueprint)
		{
			return false;
		}
		if (isBlueprint)
		{
			return false;
		}
		if (info.stackable <= 1)
		{
			return false;
		}
		if (item.info.stackable <= 1)
		{
			return false;
		}
		if (item.info.itemid != info.itemid)
		{
			return false;
		}
		if (hasCondition || item.hasCondition)
		{
			return false;
		}
		return true;
	}

	public bool IsValid()
	{
		if (removeTime > 0f)
		{
			return false;
		}
		return true;
	}

	public void SetWorldEntity(BaseEntity ent)
	{
		if (!ent.IsValid())
		{
			worldEnt.Set(null);
			MarkDirty();
		}
		else if (worldEnt.uid != ent.net.ID)
		{
			worldEnt.Set(ent);
			MarkDirty();
		}
	}

	public BaseEntity GetWorldEntity()
	{
		return worldEnt.Get(isServer);
	}

	public BaseEntity GetHeldEntity()
	{
		return heldEntity.Get(isServer);
	}

	public bool BeltBarSelect(BasePlayer player)
	{
		if (isBlueprint)
		{
			return false;
		}
		ItemMod[] components = info.GetComponents<ItemMod>();
		foreach (ItemMod itemMod in components)
		{
			if (itemMod.BeltSelect(this, player))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAmmo(AmmoTypes ammoType)
	{
		if (isBlueprint)
		{
			return false;
		}
		ItemModProjectile component = info.GetComponent<ItemModProjectile>();
		if ((bool)component && component.IsAmmo(ammoType))
		{
			return true;
		}
		if (contents != null)
		{
			return contents.HasAmmo(ammoType);
		}
		return false;
	}

	public void FindAmmo(List<Item> list, AmmoTypes ammoType)
	{
		if (!isBlueprint)
		{
			ItemModProjectile component = info.GetComponent<ItemModProjectile>();
			if ((bool)component && component.IsAmmo(ammoType))
			{
				list.Add(this);
			}
			else if (contents != null)
			{
				contents.FindAmmo(list, ammoType);
			}
		}
	}

	public virtual ProtoBuf.Item Save(bool bIncludeContainer = false)
	{
		dirty = false;
		ProtoBuf.Item item = new ProtoBuf.Item();
		item.UID = uid;
		item.itemid = info.itemid;
		item.slot = position;
		item.amount = amount;
		item.flags = (int)flags;
		item.removetime = removeTime;
		item.locktime = busyTime;
		item.instanceData = instanceData;
		item.worldEntity = worldEnt.uid;
		item.heldEntity = heldEntity.uid;
		item.isBlueprint = isBlueprint;
		if (hasCondition)
		{
			item.conditionData = new ProtoBuf.Item.ConditionData
			{
				maxCondition = _maxCondition,
				condition = _condition
			};
		}
		if (contents != null && bIncludeContainer && !isBlueprint)
		{
			item.contents = contents.Save();
		}
		return item;
	}

	public virtual void Load(ProtoBuf.Item load)
	{
		if (info == null || info.itemid != load.itemid)
		{
			info = ItemManager.FindItemDefinition(load.itemid);
		}
		uid = load.UID;
		amount = load.amount;
		position = load.slot;
		busyTime = load.locktime;
		removeTime = load.removetime;
		flags = (Flag)load.flags;
		worldEnt.uid = load.worldEntity;
		heldEntity.uid = load.heldEntity;
		instanceData = load.instanceData;
		isBlueprint = load.isBlueprint;
		if (info == null || info.itemid != load.itemid)
		{
			info = ItemManager.FindItemDefinition(load.itemid);
		}
		_condition = 0f;
		_maxCondition = 0f;
		if (load.conditionData != null)
		{
			_condition = load.conditionData.condition;
			_maxCondition = load.conditionData.maxCondition;
		}
		if (load.contents == null)
		{
			return;
		}
		if (contents == null)
		{
			contents = new ItemContainer();
			if (!isServer)
			{
				contents.ClientInitialize(this, load.contents.slots);
			}
		}
		contents.Load(load.contents);
	}
}
