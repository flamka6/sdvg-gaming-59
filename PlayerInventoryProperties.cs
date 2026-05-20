// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerInventoryProperties
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventoryProperties : ScriptableObject
{
	public string niceName;

	public int order = 100;

	public List<ItemAmount> belt;

	public List<ItemAmount> main;

	public List<ItemAmount> wear;
}
