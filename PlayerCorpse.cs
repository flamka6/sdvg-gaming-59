// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerCorpse
using ProtoBuf;
using System;

public class PlayerCorpse : LootableCorpse
{
	[NonSerialized]
	private ItemContainer clientClothing;

	public override void ClientInit(Entity info)
	{
		base.ClientInit(info);
		RebuildWorldModel();
	}

	private void RebuildWorldModel()
	{
		if (!(ragdollEntity == null) && clientClothing != null)
		{
			PlayerModel component = ragdollEntity.GetComponent<PlayerModel>();
			if ((bool)component)
			{
				component.Clear();
				component.skinColor = BasePlayer.GetRandomFloatBasedOnUserID(playerSteamID, 5977uL);
				component.skinNumber = BasePlayer.GetRandomFloatBasedOnUserID(playerSteamID, 3975uL);
				component.meshNumber = BasePlayer.GetRandomFloatBasedOnUserID(playerSteamID, 2647uL);
				foreach (Item item in clientClothing.itemList)
				{
					if (!item.isBlueprint)
					{
						ItemModWearable component2 = item.info.GetComponent<ItemModWearable>();
						if (!(component2 == null))
						{
							component2.OnDressModel(item, component);
						}
					}
				}
				component.Rebuild();
			}
		}
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (base.isClient && !info.fromDisk && info.msg.storageBox != null)
		{
			clientClothing = new ItemContainer();
			clientClothing.ClientInitialize(null, 6);
			clientClothing.Load(info.msg.storageBox.contents);
			RebuildWorldModel();
		}
	}
}
