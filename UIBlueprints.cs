// DecompilerFi decompiler from Assembly-CSharp.dll class: UIBlueprints
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIBlueprints : SingletonComponent<UIBlueprints>
{
	public GameObject buttonPrefab;

	public GameObject headerPrefab;

	public GameObject buttonList;

	public CanvasGroup canvasGroup;

	internal ItemCategory category = ItemCategory.All;

	internal bool needsResort;

	public void ChangeCategory(string strCategory)
	{
		category = (ItemCategory)(int)Enum.Parse(typeof(ItemCategory), strCategory);
		UpdateBlueprintList();
	}

	private void OnEnable()
	{
		UpdateBlueprintList();
		GlobalMessages.Message onInventoryChanged = GlobalMessages.onInventoryChanged;
		onInventoryChanged.action = (Action)Delegate.Combine(onInventoryChanged.action, new Action(OnInventoryChanged));
	}

	private void OnDisable()
	{
		GlobalMessages.Message onInventoryChanged = GlobalMessages.onInventoryChanged;
		onInventoryChanged.action = (Action)Delegate.Remove(onInventoryChanged.action, new Action(OnInventoryChanged));
	}

	private void Update()
	{
		if (UIInventory.isOpen)
		{
			if (needsResort)
			{
				Sort();
			}
			canvasGroup.alpha = (ShouldShow() ? 1 : 0);
		}
	}

	private bool ShouldShow()
	{
		if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.inventory.loot.IsLooting())
		{
			return false;
		}
		return true;
	}

	public void UpdateBlueprintList()
	{
		buttonList.transform.DestroyChildren();
		if (!(BasePlayer.LocalPlayer == null) && !(BasePlayer.LocalPlayer.blueprints == null))
		{
			object obj;
			if (category != ItemCategory.All)
			{
				IEnumerable<ItemBlueprint> enumerable = from x in SingletonComponent<ItemManager>.Instance.bpList
					where x.targetItem.category == category
					select x;
				obj = enumerable;
			}
			else
			{
				obj = SingletonComponent<ItemManager>.Instance.bpList;
			}
			IEnumerable<ItemBlueprint> enumerable2 = (IEnumerable<ItemBlueprint>)obj;
			List<BlueprintButton> list = new List<BlueprintButton>();
			int num = 0;
			foreach (ItemBlueprint item in enumerable2)
			{
				if (BasePlayer.LocalPlayer.blueprints.CanCraft(item.targetItem.itemid))
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(buttonPrefab);
					gameObject.transform.SetParent(buttonList.transform, worldPositionStays: false);
					BlueprintButton component = gameObject.GetComponent<BlueprintButton>();
					component.Setup(item);
					list.Add(component);
					num++;
				}
			}
			GameObject gameObject2 = UnityEngine.Object.Instantiate(headerPrefab);
			gameObject2.transform.SetParent(buttonList.transform, worldPositionStays: false);
			gameObject2.transform.SetAsFirstSibling();
			gameObject2.GetComponent<BlueprintHeader>().Setup(category, num, enumerable2.Count());
			Sort();
		}
	}

	public static void Refresh()
	{
		if (!(BasePlayer.LocalPlayer == null) && !(SingletonComponent<UIBlueprints>.Instance == null))
		{
			SingletonComponent<UIBlueprints>.Instance.UpdateBlueprintList();
		}
	}

	private void Sort()
	{
		foreach (BlueprintButton item in from x in GetComponentsInChildren<BlueprintButton>()
			orderby x.craftableFraction descending, x.name.text
			select x)
		{
			item.transform.SetAsLastSibling();
		}
		needsResort = false;
	}

	private void OnInventoryChanged()
	{
		needsResort = true;
	}
}
