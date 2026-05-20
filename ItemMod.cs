// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemMod
using GameMenu;
using System.Collections.Generic;
using UnityEngine;

public class ItemMod : MonoBehaviour
{
	public virtual void ModInit()
	{
	}

	public virtual void OnItemCreated(Item item)
	{
	}

	public virtual void OnRemove(Item item)
	{
	}

	public virtual void OnParentChanged(Item item)
	{
	}

	public virtual void GetMenuOptions(Item item, List<Option> list, BasePlayer player)
	{
	}

	public virtual bool BeltSelect(Item item, BasePlayer player)
	{
		return false;
	}

	public virtual void CL_DoAction(Item item, BasePlayer player)
	{
	}

	public virtual bool CanDoAction(Item item, BasePlayer player)
	{
		return true;
	}
}
