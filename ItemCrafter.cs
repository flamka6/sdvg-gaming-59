// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemCrafter
using System.Collections.Generic;

public class ItemCrafter : EntityComponent<BasePlayer>
{
	public List<ItemContainer> containers = new List<ItemContainer>();

	public Queue<ItemCraftTask> queue = new Queue<ItemCraftTask>();

	public bool freeCraftingCheat;

	public int taskUID;

	public void AddContainer(ItemContainer container)
	{
		containers.Add(container);
	}

	private bool DoesHaveUsableItem(int item, int iAmount)
	{
		int num = 0;
		foreach (ItemContainer container in containers)
		{
			num += container.GetAmount(item, onlyUsableAmounts: true);
		}
		return num >= iAmount;
	}

	public bool CanCraft(ItemBlueprint bp, int amount = 1)
	{
		if (freeCraftingCheat)
		{
			return true;
		}
		foreach (ItemAmount ingredient in bp.ingredients)
		{
			if (!DoesHaveUsableItem(ingredient.itemid, (int)ingredient.amount * amount))
			{
				return false;
			}
		}
		return true;
	}

	public bool CanCraft(ItemDefinition def, int amount = 1)
	{
		ItemBlueprint component = def.GetComponent<ItemBlueprint>();
		if (CanCraft(component, amount))
		{
			return true;
		}
		return false;
	}
}
