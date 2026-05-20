// DecompilerFi decompiler from Assembly-CSharp.dll class: LocalPlayer
using Rust;
using System.Collections.Generic;

public static class LocalPlayer
{
	public static bool isSleeping
	{
		get
		{
			if (!BasePlayer.LocalPlayer.IsValid())
			{
				return false;
			}
			return BasePlayer.LocalPlayer.IsSleeping();
		}
	}

	public static bool isAdmin
	{
		get
		{
			if (!BasePlayer.LocalPlayer.IsValid())
			{
				return false;
			}
			return BasePlayer.LocalPlayer.IsAdmin();
		}
	}

	public static void EndLooting()
	{
		if (BasePlayer.LocalPlayer.IsValid() && BasePlayer.LocalPlayer.inventory.loot.IsLooting())
		{
			ConsoleSystem.Run.Client.Normal("inventory.endloot");
			BasePlayer.LocalPlayer.inventory.loot.Clear();
		}
	}

	public static void OnInventoryChanged()
	{
		GlobalMessages.onInventoryChanged.Call();
	}

	public static void MoveItem(uint itemid, uint targetContainer, int targetSlot, int amount)
	{
		if (BasePlayer.LocalPlayer.IsValid())
		{
			BasePlayer.LocalPlayer.ServerRPC("MoveItem", itemid, targetContainer, (byte)targetSlot, (ushort)amount);
		}
	}

	public static void ItemCommand(uint itemid, string command)
	{
		if (BasePlayer.LocalPlayer.IsValid())
		{
			BasePlayer.LocalPlayer.ServerRPC("ItemCmd", itemid, command);
		}
	}

	public static HeldEntity GetHeldEntity()
	{
		if (!BasePlayer.LocalPlayer)
		{
			return null;
		}
		Item activeItem = BasePlayer.LocalPlayer.belt.GetActiveItem();
		if (activeItem == null)
		{
			return null;
		}
		return activeItem.GetHeldEntity() as HeldEntity;
	}

	public static void FindAmmo(List<Item> list, AmmoTypes ammo)
	{
		if ((bool)BasePlayer.LocalPlayer)
		{
			BasePlayer.LocalPlayer.inventory.FindAmmo(list, ammo);
		}
	}

	public static void ModifyCamera()
	{
		if ((bool)BasePlayer.LocalPlayer)
		{
			BasePlayer.LocalPlayer.ModifyCamera();
		}
	}
}
