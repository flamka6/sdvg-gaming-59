// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemDropCommand
using UnityEngine;

public class ItemDropCommand : MonoBehaviour
{
	public string command = "drop";

	private void OnDroppedValue(ItemIcon.DragInfo dropInfo)
	{
		if (dropInfo.item != null)
		{
			LocalPlayer.ItemCommand(dropInfo.item.uid, command);
		}
	}
}
