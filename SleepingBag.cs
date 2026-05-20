// DecompilerFi decompiler from Assembly-CSharp.dll class: SleepingBag
using GameMenu;
using System;
using UnityEngine;

[EntityMenuHost]
public class SleepingBag : BaseCombatEntity
{
	[NonSerialized]
	public ulong deployerUserID;

	public GameObject renameDialog;

	public GameObject assignDialog;

	public float secondsBetweenReuses = 300f;

	public string niceName = "Unnamed Bag";

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.sleepingBag != null)
		{
			niceName = info.msg.sleepingBag.name;
			deployerUserID = info.msg.sleepingBag.deployerID;
			if (info.msg.sleepingBag.privateData != null)
			{
				deployerUserID = info.msg.sleepingBag.privateData.deployerID;
			}
		}
	}

	public void ClientRename(string newName)
	{
		ServerRPC("Rename", newName);
	}

	[Menu.Description("rename_sleepingbag_desc", "Change the name of this sleeping bag so it's easily distinguishable")]
	[Menu.Icon("sleepingbag")]
	[Menu("rename_sleepingbag", "Rename Sleeping Bag", "")]
	public void Menu_CloseDoor(BasePlayer player)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(renameDialog);
		RenameSleepingBag component = gameObject.GetComponent<RenameSleepingBag>();
		component.bag = this;
		component.OpenDialog();
	}

	[Menu.ShowIf("Menu_AssignToFriend_Test")]
	[Menu("assign_sleepingbag", "Give To Friend", "")]
	[Menu.Icon("friends_servers")]
	[Menu.Description("assign_sleepingbag_desc", "Assign this sleeping bag to a friend. You won't own it anymore.")]
	public void Menu_AssignToFriend(BasePlayer player)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(assignDialog);
		PickAFriend component = gameObject.GetComponent<PickAFriend>();
		component.onSelected = delegate(ulong id)
		{
			ServerRPC("AssignToFriend", id);
		};
		component.OpenDialog();
	}

	public bool Menu_AssignToFriend_Test(BasePlayer player)
	{
		return player.userID == deployerUserID;
	}

	public override Info GetMenuInformation(GameObject primaryObject, BasePlayer player)
	{
		Info menuInformation = base.GetMenuInformation(primaryObject, player);
		menuInformation.entityName = niceName;
		return menuInformation;
	}
}
