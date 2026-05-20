// DecompilerFi decompiler from Assembly-CSharp.dll class: LootSpawn
using System;
using UnityEngine;

public class LootSpawn : ScriptableObject
{
	[Serializable]
	public struct Entry
	{
		[Tooltip("If a subcategory exists we'll choose from there instead of any items specified")]
		public LootSpawn category;

		[Tooltip("The higher this number, the more likely this will be chosen")]
		public int weight;
	}

	public ItemAmount[] items;

	public ItemAmount[] blueprints;

	public Entry[] subSpawn;

	private void OnValidate()
	{
		Entry[] array = subSpawn;
		for (int i = 0; i < array.Length; i++)
		{
			Entry entry = array[i];
			if (entry.category == null)
			{
				UnityEngine.Debug.LogWarning("SubSpawn entry is missing in " + base.name, this);
			}
		}
		ItemAmount[] array2 = items;
		foreach (ItemAmount itemAmount in array2)
		{
			if (itemAmount.itemDef == null)
			{
				UnityEngine.Debug.LogWarning("Items.itemDef entry is missing in " + base.name, this);
			}
		}
		ItemAmount[] array3 = blueprints;
		foreach (ItemAmount itemAmount2 in array3)
		{
			if (itemAmount2.itemDef == null)
			{
				UnityEngine.Debug.LogWarning("blueprints.itemDef entry is missing in " + base.name, this);
			}
		}
	}
}
