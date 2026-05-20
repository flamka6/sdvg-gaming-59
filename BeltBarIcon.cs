// DecompilerFi decompiler from Assembly-CSharp.dll class: BeltBarIcon
using UnityEngine;

public class BeltBarIcon : MonoBehaviour
{
	internal Animator animator;

	internal ItemIcon itemIcon;

	private void Start()
	{
		animator = GetComponent<Animator>();
		itemIcon = GetComponent<ItemIcon>();
	}

	private void Update()
	{
		animator.SetBool("active", PlayerBelt.SelectedSlot == itemIcon.slot);
	}
}
