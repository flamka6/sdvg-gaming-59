// DecompilerFi decompiler from Assembly-CSharp.dll class: ResourceContainer
[BaseEntity.EntityMenuHost]
public class ResourceContainer : EntityComponent<BaseEntity>
{
	public bool lootable = true;

	[BaseEntity.Menu.ShowIf("MenuLoot_Test")]
	[BaseEntity.Menu.Icon("loot")]
	[BaseEntity.Menu("resource_loot", "Loot", "")]
	[BaseEntity.Menu.Description("resource_loot_desc", "Open op and take a look to see if there's anything to steal")]
	public void MenuLoot(BasePlayer player)
	{
		if (lootable)
		{
			UIInventory.OpenLoot("generic");
			base.baseEntity.ServerRPC("StartLootingContainer");
		}
	}

	public bool MenuLoot_Test(BasePlayer player)
	{
		return lootable;
	}
}
