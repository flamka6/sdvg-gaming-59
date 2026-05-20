// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemModMenuOption
using GameMenu;
using System.Collections.Generic;
using UnityEngine;

public class ItemModMenuOption : ItemMod
{
	public string commandName;

	public ItemMod actionTarget;

	public BaseEntity.Menu.Option option;

	[Tooltip("If true, this is the command that will run when an item is 'selected' on the toolbar")]
	public bool isPrimaryOption = true;

	public override void GetMenuOptions(Item item, List<Option> list, BasePlayer player)
	{
		if (actionTarget.CanDoAction(item, player))
		{
			list.Add(new Option
			{
				iconSprite = option.icon,
				title = option.name.token,
				desc = option.description.token,
				command = commandName,
				order = option.order
			});
		}
	}

	public override bool BeltSelect(Item item, BasePlayer player)
	{
		if (!isPrimaryOption)
		{
			return false;
		}
		if (!actionTarget.CanDoAction(item, player))
		{
			return false;
		}
		actionTarget.CL_DoAction(item, player);
		LocalPlayer.ItemCommand(item.uid, commandName);
		return true;
	}

	private void OnValidate()
	{
		if (actionTarget == null)
		{
			UnityEngine.Debug.LogWarning("ItemModMenuOption: actionTarget is null!", base.gameObject);
		}
		if (string.IsNullOrEmpty(commandName))
		{
			UnityEngine.Debug.LogWarning("ItemModMenuOption: commandName can't be empty!", base.gameObject);
		}
	}
}
