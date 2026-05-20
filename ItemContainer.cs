// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemContainer
using ProtoBuf;
using Rust;
using System.Collections.Generic;
using System.Linq;

public sealed class ItemContainer
{
	public int capacity = 2;

	public uint uid;

	public bool dirty;

	public List<Item> itemList = new List<Item>();

	public float temperature = 15f;

	public Item parent;

	public BasePlayer playerOwner;

	public BaseEntity entityOwner;

	public bool isServer;

	public bool locked;

	public void ClientInitialize(Item parentItem, int iMaxCapacity)
	{
		parent = parentItem;
		capacity = iMaxCapacity;
		uid = 0u;
		isServer = false;
	}

	public Item FindItemByUID(uint iUID)
	{
		return itemList.Find((Item x) => x.uid == iUID && x.IsValid());
	}

	public bool CanTake(Item item)
	{
		if (itemList.Count >= capacity)
		{
			return false;
		}
		return true;
	}

	internal bool Insert(Item item)
	{
		if (itemList.Contains(item))
		{
			return false;
		}
		if (itemList.Count >= capacity)
		{
			return false;
		}
		itemList.Add(item);
		item.parent = this;
		if (!FindPosition(item))
		{
			return false;
		}
		return true;
	}

	public bool SlotTaken(int i)
	{
		return GetSlot(i) != null;
	}

	public Item GetSlot(int i)
	{
		return itemList.Find((Item x) => x.position == i);
	}

	internal bool FindPosition(Item item)
	{
		int position = item.position;
		item.position = -1;
		if (position >= 0 && !SlotTaken(position))
		{
			item.position = position;
			return true;
		}
		for (int i = 0; i < capacity; i++)
		{
			if (!SlotTaken(i))
			{
				item.position = i;
				return true;
			}
		}
		return false;
	}

	internal void Clear()
	{
		List<Item> list = itemList.ToList();
		foreach (Item item in list)
		{
			item.Remove(0f);
		}
	}

	public void Kill()
	{
		foreach (Item item in itemList.ToList())
		{
			item.Remove(0f);
		}
		itemList.Clear();
	}

	public int GetAmount(int itemid, bool onlyUsableAmounts)
	{
		List<Item> list = itemList.FindAll((Item x) => x.info.itemid == itemid && !x.isBlueprint);
		int num = 0;
		foreach (Item item in list)
		{
			if (!onlyUsableAmounts || !item.IsBusy())
			{
				num += item.amount;
			}
		}
		return num;
	}

	public Item FindItemByItemID(int itemid)
	{
		return itemList.FirstOrDefault((Item x) => x.info.itemid == itemid);
	}

	public Item FindItemsByItemName(string name)
	{
		ItemDefinition def = ItemManager.FindItemDefinition(name);
		if (def == null)
		{
			return null;
		}
		return itemList.FirstOrDefault((Item x) => x.info == def);
	}

	public List<Item> FindItemsByItemID(int itemid)
	{
		return itemList.FindAll((Item x) => x.info.itemid == itemid);
	}

	public ProtoBuf.ItemContainer Save()
	{
		ProtoBuf.ItemContainer itemContainer = new ProtoBuf.ItemContainer();
		itemContainer.contents = new List<ProtoBuf.Item>();
		itemContainer.UID = uid;
		itemContainer.slots = capacity;
		itemContainer.temperature = temperature;
		itemContainer.locked = locked;
		foreach (Item item in itemList)
		{
			itemContainer.contents.Add(item.Save(bIncludeContainer: true));
		}
		return itemContainer;
	}

	public void Load(ProtoBuf.ItemContainer container)
	{
		List<Item> list = itemList;
		itemList = new List<Item>();
		uid = container.UID;
		capacity = container.slots;
		if (container.contents != null)
		{
			temperature = container.temperature;
			locked = container.locked;
			using (List<ProtoBuf.Item>.Enumerator enumerator = container.contents.GetEnumerator())
			{
				ProtoBuf.Item itemdata;
				while (enumerator.MoveNext())
				{
					itemdata = enumerator.Current;
					Item created = list.Find((Item x) => x.uid == itemdata.UID);
					created = ItemManager.Load(itemdata, created, isServer);
					created.parent = this;
					created.position = itemdata.slot;
					Insert(created);
				}
			}
			foreach (Item item in list)
			{
				if (!itemList.Contains(item))
				{
					item.Remove(0f);
				}
			}
			dirty = true;
		}
	}

	public BasePlayer GetOwnerPlayer()
	{
		return playerOwner;
	}

	public void FindAmmo(List<Item> list, AmmoTypes ammoType)
	{
		for (int i = 0; i < itemList.Count; i++)
		{
			itemList[i].FindAmmo(list, ammoType);
		}
	}

	public bool HasAmmo(AmmoTypes ammoType)
	{
		for (int i = 0; i < itemList.Count; i++)
		{
			if (itemList[i].HasAmmo(ammoType))
			{
				return true;
			}
		}
		return false;
	}
}
