// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemButtonTools
using UnityEngine;

public class ItemButtonTools : MonoBehaviour
{
	public ItemDefinition itemDef;

	public void GiveSelf(int amount)
	{
		ConsoleSystem.Run.Client.Normal("inventory.giveid", itemDef.itemid, amount);
	}

	public void GiveArmed()
	{
		ConsoleSystem.Run.Client.Normal("inventory.givearm", itemDef.itemid);
	}

	public void GiveBlueprint()
	{
		ConsoleSystem.Run.Client.Normal("inventory.givebp", itemDef.itemid);
	}
}
