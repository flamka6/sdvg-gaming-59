// DecompilerFi decompiler from Assembly-CSharp.dll class: SelectedItem
using GameMenu;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SelectedItem : SingletonComponent<SelectedItem>
{
	public GameObject splitPanel;

	public GameObject menuOption;

	public GameObject optionsParent;

	public Item item;

	internal Animator animator;

	private List<Option> previousOptions;

	private Item lastItem;

	internal bool wasOpen;

	public static ItemIcon selectedItem;

	public static void UpdateItem(Item item)
	{
		if (!(SingletonComponent<SelectedItem>.Instance == null))
		{
			SingletonComponent<SelectedItem>.Instance.item = item;
			SingletonComponent<SelectedItem>.Instance.OnInventoryChanged();
		}
	}

	private void Start()
	{
		animator = GetComponent<Animator>();
	}

	private void OnEnable()
	{
		GlobalMessages.Message onInventoryChanged = GlobalMessages.onInventoryChanged;
		onInventoryChanged.action = (Action)Delegate.Combine(onInventoryChanged.action, new Action(OnInventoryChanged));
		OnInventoryChanged();
	}

	private void OnDisable()
	{
		GlobalMessages.Message onInventoryChanged = GlobalMessages.onInventoryChanged;
		onInventoryChanged.action = (Action)Delegate.Remove(onInventoryChanged.action, new Action(OnInventoryChanged));
	}

	public bool NeedsOptionsUpdate(List<Option> oldOpts, List<Option> newOpts, Item item)
	{
		if (item != lastItem)
		{
			return true;
		}
		if (oldOpts == null)
		{
			return true;
		}
		if (oldOpts.Count != newOpts.Count)
		{
			return true;
		}
		for (int i = 0; i < oldOpts.Count; i++)
		{
			Option option = oldOpts[i];
			string desc = option.desc;
			Option option2 = newOpts[i];
			if (desc != option2.desc)
			{
				return true;
			}
			Option option3 = oldOpts[i];
			string title = option3.title;
			Option option4 = newOpts[i];
			if (title != option4.title)
			{
				return true;
			}
			Option option5 = oldOpts[i];
			bool disabled = option5.disabled;
			Option option6 = newOpts[i];
			if (disabled != option6.disabled)
			{
				return true;
			}
			Option option7 = oldOpts[i];
			string command = option7.command;
			Option option8 = newOpts[i];
			if (command != option8.command)
			{
				return true;
			}
		}
		return false;
	}

	public void OnInventoryChanged()
	{
		if (item != null && !(item.info == null))
		{
			List<Option> list = ItemMenuOptions(item);
			if (NeedsOptionsUpdate(previousOptions, list, item))
			{
				optionsParent.transform.DestroyChildren();
				previousOptions = list;
				lastItem = item;
				foreach (Option item2 in list)
				{
					Option current = item2;
					GameObject gameObject = UnityEngine.Object.Instantiate(menuOption);
					gameObject.transform.SetParent(optionsParent.transform, worldPositionStays: false);
					gameObject.name = current.title;
					gameObject.GetComponent<ItemOptionButton>().Setup(item, current);
				}
			}
			splitPanel.SetActive(item.amount > 1);
			BroadcastMessage("RefreshValue");
		}
	}

	public static List<Option> ItemMenuOptions(Item item)
	{
		List<Option> list = new List<Option>();
		if (item.IsLocked())
		{
			return list;
		}
		if (item.isBlueprint)
		{
			if (!BasePlayer.LocalPlayer.blueprints.CanCraft(item.info.itemid))
			{
				list.Add(new Option
				{
					icon = "study",
					title = "study_blueprint",
					desc = "study_blueprint_desc",
					command = "study_blueprint",
					order = 10
				});
			}
		}
		else
		{
			ItemMod[] components = item.info.GetComponents<ItemMod>();
			foreach (ItemMod itemMod in components)
			{
				itemMod.GetMenuOptions(item, list, BasePlayer.LocalPlayer);
			}
		}
		HeldEntity heldEntity = item.GetHeldEntity() as HeldEntity;
		if ((bool)heldEntity)
		{
			heldEntity.GetItemOptions(list);
		}
		list.Add(new Option
		{
			icon = "drop",
			title = "drop",
			desc = "drop_desc",
			command = "drop",
			order = 255
		});
		return list;
	}

	public void Update()
	{
		bool flag = item != null && item.info != null;
		if (flag != wasOpen)
		{
			wasOpen = flag;
			animator.SetTrigger((!wasOpen) ? "close" : "open");
		}
	}

	public static void TrySelect(ItemIcon newSelect)
	{
		if (!(selectedItem == newSelect))
		{
			ClearSelection();
			selectedItem = newSelect;
			if (selectedItem != null)
			{
				selectedItem.Select();
				UpdateItem(selectedItem.item);
			}
		}
	}

	public static void ClearIfSelected(ItemIcon newSelect)
	{
		if (!(selectedItem != newSelect))
		{
			ClearSelection();
		}
	}

	public static void ClearSelection()
	{
		if (selectedItem != null)
		{
			selectedItem.Deselect();
			UpdateItem(null);
		}
		selectedItem = null;
	}
}
