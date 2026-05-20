// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemBlueprint
using Rust;
using System.Collections.Generic;
using UnityEngine;

public class ItemBlueprint : MonoBehaviour
{
	[ItemSelector(ItemCategory.All)]
	public ItemDefinition targetItem;

	public List<ItemAmount> ingredients = new List<ItemAmount>();

	public float time;

	public int amountToCreate = 1;

	public bool userCraftable = true;

	public bool defaultBlueprint;

	public bool isResearchable = true;

	public Rarity rarity;

	private void OnValidate()
	{
		if (time <= 0f)
		{
			UnityEngine.Debug.LogWarning("Craft time is 0 on " + base.gameObject.name, base.gameObject);
		}
	}
}
