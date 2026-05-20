// DecompilerFi decompiler from Assembly-CSharp.dll class: UIWounded
using UnityEngine;

public class UIWounded : MonoBehaviour
{
	public CanvasGroup group;

	private void Update()
	{
		group.alpha = (ShouldShow() ? 1 : 0);
	}

	private bool ShouldShow()
	{
		if (BasePlayer.LocalPlayer == null)
		{
			return false;
		}
		if (BasePlayer.LocalPlayer.IsDead())
		{
			return false;
		}
		return BasePlayer.LocalPlayer.IsWounded();
	}
}
