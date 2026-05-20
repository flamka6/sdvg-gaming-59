// DecompilerFi decompiler from Assembly-CSharp.dll class: Crosshair
using UnityEngine;

public class Crosshair : MonoBehaviour
{
	internal Animator anim;

	private void Start()
	{
		anim = GetComponent<Animator>();
	}

	private void Update()
	{
		anim.SetBool("visible", ShouldShowCrosshair());
	}

	private bool ShouldShowCrosshair()
	{
		if (BasePlayer.LocalPlayer == null)
		{
			return false;
		}
		if (BasePlayer.LocalPlayer.lookingAtEntity == null)
		{
			return false;
		}
		if (!BasePlayer.LocalPlayer.lookingAtEntity.NeedsCrosshair())
		{
			return false;
		}
		return true;
	}
}
