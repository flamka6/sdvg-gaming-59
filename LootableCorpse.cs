// DecompilerFi decompiler from Assembly-CSharp.dll class: LootableCorpse
using System;

[EntityMenuHost]
public class LootableCorpse : BaseCorpse
{
	public string lootPanelName = "generic";

	[NonSerialized]
	public ulong playerSteamID;

	[NonSerialized]
	public string playerName;

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.lootableCorpse != null)
		{
			playerName = info.msg.lootableCorpse.playerName;
			playerSteamID = info.msg.lootableCorpse.playerID;
		}
	}

	[RPC_Client]
	private void RPC_ClientLootCorpse(RPCMessage rpc)
	{
		UIInventory.OpenLoot("player_corpse");
	}

	[Menu.Icon("open")]
	[Menu("loot_corpse", "Loot", "")]
	[Menu.ShowIf("Menu_OpenCorpse_ShowIf")]
	[Menu.Description("loot_corpse_desc", "Loot the corpse")]
	public void Menu_Open(BasePlayer player)
	{
		ServerRPC("RPC_LootCorpse");
	}

	public bool Menu_OpenCorpse_ShowIf(BasePlayer player)
	{
		return !IsOpen();
	}

	[Menu.ShowIf("Menu_CorpseOccupied_ShowIf")]
	[Menu("corpse_occupied", "Occupied", "")]
	[Menu.Icon("occupied")]
	public void Menu_Occupied(BasePlayer player)
	{
	}

	public bool Menu_CorpseOccupied_ShowIf(BasePlayer player)
	{
		return IsOpen();
	}
}
