// DecompilerFi decompiler from Assembly-CSharp.dll class: StorageContainer
using UnityEngine;

[EntityMenuHost]
public class StorageContainer : BaseCombatEntity
{
	public int inventorySlots = 6;

	public float dropChance = 0.75f;

	public bool isLootable = true;

	public bool isLockable = true;

	public string panelName = "generic";

	[Header("Item Dropping")]
	public Vector3 dropPosition;

	public Vector3 dropVelocity = Vector3.forward;

	private void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.yellow;
		Gizmos.DrawCube(dropPosition, Vector3.one * 0.1f);
		Gizmos.color = Color.white;
		Gizmos.DrawRay(dropPosition, dropVelocity);
	}

	[Menu.ShowIf("Menu_Open_ShowIf")]
	[Menu.Icon("open")]
	[Menu.Description("open_storage_desc", "Open the storage container")]
	[Menu("open_loot", "Open", "")]
	public void Menu_Open(BasePlayer player)
	{
		ServerRPC("RPC_OpenLoot");
	}

	public bool Menu_Open_ShowIf(BasePlayer player)
	{
		return !IsOpen() && isLootable;
	}

	[Menu("loot_occupied", "Occupied", "")]
	[Menu.Icon("occupied")]
	[Menu.ShowIf("Menu_Occupied_ShowIf")]
	public void Menu_Occupied(BasePlayer player)
	{
	}

	public bool Menu_Occupied_ShowIf(BasePlayer player)
	{
		return IsOpen() && isLootable;
	}
}
