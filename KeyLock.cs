// DecompilerFi decompiler from Assembly-CSharp.dll class: KeyLock
using System.Collections.Generic;

[EntityMenuHost]
public class KeyLock : BaseLock
{
	[ItemSelector(ItemCategory.All)]
	public ItemDefinition keyItemType;

	private int keyCode;

	private bool firstKeyCreated;

	public override bool HasLockPermission(BasePlayer player)
	{
		if (player.IsDead())
		{
			return false;
		}
		List<Item> list = player.inventory.FindItemIDs(keyItemType.itemid);
		foreach (Item item in list)
		{
			if (CanKeyUnlockUs(item))
			{
				return true;
			}
		}
		return false;
	}

	private bool CanKeyUnlockUs(Item key)
	{
		if (key.instanceData == null)
		{
			return false;
		}
		if (key.instanceData.dataInt != keyCode)
		{
			return false;
		}
		return true;
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.keyLock != null)
		{
			keyCode = info.msg.keyLock.code;
		}
	}

	[Menu("unlock_with_key", "Unlock with Key", "")]
	[Menu.ShowIf("Menu_Unlock_ShowIf")]
	[Menu.Description("keylock_unlock_desc", "Unlock this door with a key you have in your inventory")]
	[Menu.Icon("unlock")]
	public void Menu_Unlock(BasePlayer player)
	{
		ServerRPC("RPC_Unlock");
	}

	public bool Menu_Unlock_ShowIf(BasePlayer player)
	{
		if (!HasLockPermission(player))
		{
			return false;
		}
		return IsLocked();
	}

	[Menu.ShowIf("Menu_Lock_ShowIf")]
	[Menu.Description("keylock_lock_desc", "Lock this door with a key you have in your inventory")]
	[Menu("lock_with_key", "Lock with Key", "")]
	[Menu.Icon("unlock")]
	public void Menu_Lock(BasePlayer player)
	{
		ServerRPC("RPC_Lock");
	}

	public bool Menu_Lock_ShowIf(BasePlayer player)
	{
		if (!HasLockPermission(player))
		{
			return false;
		}
		return !IsLocked();
	}

	[Menu.Icon("key")]
	[Menu.Description("keylock_create_key", "Craft a key for this lock")]
	[Menu("create_key", "Create a Key", "")]
	[Menu.ShowIf("Menu_CreateKey_ShowIf")]
	public void Menu_CreateKey(BasePlayer player)
	{
		ServerRPC("RPC_CreateKey");
	}

	public bool Menu_CreateKey_ShowIf(BasePlayer player)
	{
		return !IsLocked() || HasLockPermission(player);
	}
}
