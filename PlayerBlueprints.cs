// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerBlueprints
using ProtoBuf;
using System.Linq;

public class PlayerBlueprints : EntityComponent<BasePlayer>
{
	public int[] craftableItems;

	public void ClientInit()
	{
		Assert.Test(base.baseEntity.IsLocalPlayer(), "PlayerBlueprints.ClientInit should only be called for the local player!");
		UIBlueprints.Refresh();
	}

	public void ClientUpdate(PersistantPlayer info)
	{
		if (craftableItems == null || craftableItems.Length != info.blueprints.complete.Count())
		{
			craftableItems = info.blueprints.complete.ToArray();
			UIBlueprints.Refresh();
		}
	}

	public bool CanCraft(int itemid)
	{
		if (craftableItems != null)
		{
			return craftableItems.Contains(itemid);
		}
		return false;
	}
}
