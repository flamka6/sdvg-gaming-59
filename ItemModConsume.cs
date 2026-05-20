// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemModConsume
using UnityEngine;

[RequireComponent(typeof(ItemModConsumable))]
public class ItemModConsume : ItemMod
{
	public GameObjectRef consumeEffect;

	public override void CL_DoAction(Item item, BasePlayer player)
	{
	}

	public override bool CanDoAction(Item item, BasePlayer player)
	{
		return player.metabolism.CanConsume();
	}
}
