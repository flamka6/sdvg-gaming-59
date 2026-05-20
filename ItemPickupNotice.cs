// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemPickupNotice
using UnityEngine;

public class ItemPickupNotice : MonoBehaviour
{
	public GameObject objectDeleteOnFinish;

	public ItemDefinition itemInfo;

	public int amount;

	public bool isBlueprint;

	public void PopupNoticeEnd()
	{
		UnityEngine.Object.Destroy(objectDeleteOnFinish);
	}
}
