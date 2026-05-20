// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemModContainer
using System.Collections.Generic;

public class ItemModContainer : ItemMod
{
	public int capacity = 6;

	public List<ItemAmount> defaultContents = new List<ItemAmount>();

	public bool openInDeployed = true;

	public bool openInInventory = true;

	public override void OnItemCreated(Item item)
	{
	}
}
