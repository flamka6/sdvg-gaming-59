// DecompilerFi decompiler from Assembly-CSharp.dll class: Door
[EntityMenuHost]
public class Door : BuildingBlock
{
	public override bool HasSlot(Slot slot)
	{
		if (slot == Slot.Lock)
		{
			return true;
		}
		return base.HasSlot(slot);
	}

	[Menu.Icon("open_door")]
	[Menu.ShowIf("Menu_OpenDoor_ShowIf")]
	[Menu("open_door", "Open Door", "")]
	[Menu.Description("open_door_desc", "Turn from being a closed door to an open one")]
	public void Menu_OpenDoor(BasePlayer player)
	{
		ServerRPC("RPC_OpenDoor");
	}

	public bool Menu_OpenDoor_ShowIf(BasePlayer player)
	{
		return !IsOpen();
	}

	[Menu.Description("close_door_desc", "Turn from being an open door to a closed one")]
	[Menu.Icon("close_door")]
	[Menu.ShowIf("Menu_CloseDoor_ShowIf")]
	[Menu("close_door", "Close Door", "")]
	public void Menu_CloseDoor(BasePlayer player)
	{
		ServerRPC("RPC_CloseDoor");
	}

	public bool Menu_CloseDoor_ShowIf(BasePlayer player)
	{
		return IsOpen();
	}

	[Menu.Icon("knock_door")]
	[Menu("knock_door", "Knock", "")]
	[Menu.ShowIf("Menu_KnockDoor_ShowIf")]
	[Menu.Description("knock_door_desc", "Knock the door to see if anyone's home")]
	public void Menu_KnockDoor(BasePlayer player)
	{
		ServerRPC("RPC_KnockDoor");
	}

	public bool Menu_KnockDoor_ShowIf(BasePlayer player)
	{
		return !IsOpen();
	}

	public override bool NeedsCrosshair()
	{
		return true;
	}
}
