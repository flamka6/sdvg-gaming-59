// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseLock
[EntityMenuHost]
public class BaseLock : BaseEntity
{
	[ItemSelector(ItemCategory.All)]
	public ItemDefinition itemType;

	public virtual bool OnTryToOpen(BasePlayer player)
	{
		return !IsLocked();
	}

	public virtual bool OnTryToClose(BasePlayer player)
	{
		return true;
	}

	public virtual bool HasLockPermission(BasePlayer player)
	{
		return true;
	}

	[Menu.ShowIf("Menu_RemoveLock_ShowIf")]
	[Menu("remove_lock", "Remove Lock", "")]
	[Menu.Description("remove_lock_desc", "Remove this lock and place it in your inventory")]
	[Menu.Icon("demolish")]
	public void Menu_RemoveLock(BasePlayer player)
	{
		ServerRPC("RPC_TakeLock");
	}

	public bool Menu_RemoveLock_ShowIf(BasePlayer player)
	{
		return !IsLocked();
	}
}
