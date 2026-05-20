// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerInventoryVariables
using UnityEngine;

public class PlayerInventoryVariables : MonoBehaviour
{
	public ItemContainer belt => (!BasePlayer.LocalPlayer) ? null : BasePlayer.LocalPlayer.inventory.containerBelt;

	public ItemContainer main => (!BasePlayer.LocalPlayer) ? null : BasePlayer.LocalPlayer.inventory.containerMain;

	public ItemContainer wear => (!BasePlayer.LocalPlayer) ? null : BasePlayer.LocalPlayer.inventory.containerWear;
}
