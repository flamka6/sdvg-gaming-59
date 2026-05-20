// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemCraftTask
using ProtoBuf;
using System.Collections.Generic;

public class ItemCraftTask
{
	public List<Item> ingredients = new List<Item>();

	public ItemBlueprint blueprint;

	public float endTime;

	public int taskUID;

	public BasePlayer owner;

	public bool cancelled;

	public ProtoBuf.Item.InstanceData instanceData;
}
