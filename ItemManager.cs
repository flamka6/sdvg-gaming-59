// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemManager
using ProtoBuf;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public class ItemManager : SingletonComponent<ItemManager>
{
	public List<ItemDefinition> itemList = new List<ItemDefinition>();

	public Dictionary<int, ItemDefinition> itemDictionary = new Dictionary<int, ItemDefinition>();

	public List<ItemBlueprint> bpList = new List<ItemBlueprint>();

	public int[] defaultBlueprints;

	private bool bStarted;

	protected override void Awake()
	{
		base.Awake();
		if (!bStarted)
		{
			bStarted = true;
			BuildItemObjects();
		}
	}

	private void OnEnable()
	{
	}

	private void BuildItemObjects()
	{
		itemList.Clear();
		bpList.Clear();
		itemDictionary.Clear();
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		itemList = Resources.LoadAll<ItemDefinition>("items/").ToList();
		bpList = Resources.LoadAll<ItemBlueprint>("items/").ToList();
		foreach (ItemDefinition item in itemList)
		{
			ItemMod[] componentsInChildren = item.GetComponentsInChildren<ItemMod>(includeInactive: true);
			foreach (ItemMod itemMod in componentsInChildren)
			{
				itemMod.ModInit();
			}
			if (itemDictionary.ContainsKey(item.itemid))
			{
				UnityEngine.Debug.LogWarning("Item ID duplicate - have you given your items unique shortnames?", item);
			}
			itemDictionary.Add(item.itemid, item);
		}
		defaultBlueprints = (from x in bpList
			where x.defaultBlueprint
			select x.targetItem.itemid).ToArray();
		stopwatch.Stop();
	}

	public static Item Load(ProtoBuf.Item load, Item created, bool isServer)
	{
		if (created == null)
		{
			created = new Item();
		}
		created.isServer = isServer;
		created.Load(load);
		return created;
	}

	public static ItemDefinition FindItemDefinition(int itemID)
	{
		ItemDefinition value = null;
		SingletonComponent<ItemManager>.Instance.itemDictionary.TryGetValue(itemID, out value);
		return value;
	}

	public static ItemDefinition FindItemDefinition(string shortName)
	{
		return SingletonComponent<ItemManager>.Instance.itemList.Find((ItemDefinition x) => x.shortname == shortName);
	}

	public static ItemBlueprint FindBlueprint(ItemDefinition item)
	{
		return item.GetComponent<ItemBlueprint>();
	}

	public static List<ItemDefinition> GetItemDefinitions()
	{
		return SingletonComponent<ItemManager>.Instance.itemList;
	}
}
