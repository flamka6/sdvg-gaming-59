// DecompilerFi decompiler from Assembly-CSharp.dll class: NoticeArea
using UnityEngine;

public class NoticeArea : SingletonComponent<NoticeArea>
{
	public GameObject itemPickupPrefab;

	public GameObject itemDroppedPrefab;

	public static void ItemPickUp(ItemDefinition def, int amount, bool isBlueprint)
	{
		if (SingletonComponent<NoticeArea>.Instance == null)
		{
			return;
		}
		GameObject gameObject = Object.Instantiate((amount <= 0) ? SingletonComponent<NoticeArea>.Instance.itemDroppedPrefab : SingletonComponent<NoticeArea>.Instance.itemPickupPrefab);
		if (!(gameObject == null))
		{
			gameObject.transform.SetParent(SingletonComponent<NoticeArea>.Instance.transform, worldPositionStays: false);
			ItemPickupNotice component = gameObject.GetComponent<ItemPickupNotice>();
			if (!(component == null))
			{
				component.itemInfo = def;
				component.amount = amount;
				component.isBlueprint = isBlueprint;
				component.BroadcastMessage("RefreshValue");
			}
		}
	}
}
