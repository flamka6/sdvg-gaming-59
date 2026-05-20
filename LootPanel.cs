// DecompilerFi decompiler from Assembly-CSharp.dll class: LootPanel
using UnityEngine;

public class LootPanel : MonoBehaviour
{
	public ItemContainer Container_00
	{
		get
		{
			if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.inventory.loot.IsLooting() && BasePlayer.LocalPlayer.inventory.loot.containers.Count > 0)
			{
				return BasePlayer.LocalPlayer.inventory.loot.containers[0];
			}
			return null;
		}
	}

	public ItemContainer Container_01
	{
		get
		{
			if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.inventory.loot.IsLooting() && BasePlayer.LocalPlayer.inventory.loot.containers.Count > 1)
			{
				return BasePlayer.LocalPlayer.inventory.loot.containers[1];
			}
			return null;
		}
	}

	public ItemContainer Container_02
	{
		get
		{
			if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.inventory.loot.IsLooting() && BasePlayer.LocalPlayer.inventory.loot.containers.Count > 2)
			{
				return BasePlayer.LocalPlayer.inventory.loot.containers[2];
			}
			return null;
		}
	}

	public string lootingEntityName
	{
		get
		{
			BaseEntity containerEntity = GetContainerEntity();
			if (containerEntity.IsValid())
			{
				BasePlayer basePlayer = containerEntity as BasePlayer;
				if (basePlayer != null)
				{
					return basePlayer.displayName;
				}
				LootableCorpse lootableCorpse = containerEntity as LootableCorpse;
				if (lootableCorpse != null)
				{
					return lootableCorpse.playerName;
				}
				LootContainer x = containerEntity as LootContainer;
				if (x != null)
				{
					return "Loot";
				}
			}
			return "Loot";
		}
	}

	public BaseEntity GetContainerEntity()
	{
		if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.inventory.loot.IsLooting())
		{
			return BasePlayer.LocalPlayer.inventory.loot.GetClientEntity();
		}
		return null;
	}
}
